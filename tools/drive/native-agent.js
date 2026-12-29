'use strict';
// Frida agent that tools/drive_native.py loads into native AGE. The driver spawns AGE suspended, calls
// init(config) and only then resumes it, so every hook below is in place before AGE's first instruction.
// The modules are hooked as they load (the packed AGE.EXE resolves its imports itself).
//
// Inside AGE only:
//   user32  GetAsyncKeyState  reports exactly the keys and buttons the driver holds
//           GetCursorPos      reports the driver's client point, converted to the screen at call time
//           SetCursorPos      moves the driver's point, never the desktop cursor, and posts the WM_MOUSEMOVE
//                             Windows would send for it
//           MessageBoxA       answers boxes the profile's dialog policy names; shows and reports the rest
//           window activation in a background session AGE never takes the foreground (keepInBackground)
//   winmm   joy*              no joystick is connected
//   shell32 SHGetFolderPathA  the folders in config.folders (keyed by CSIDL & 0xff) point into the sandbox
//   combase CoCreateInstance  answers REGDB_E_CLASSNOTREG for the classes in config.refuse_classes (the profile's
//                             [[native.refuse_class]]), as if they were not installed; hooked only when it names some
//   kernel32 CreateFileA      a file the game writes beside its executable, and every save of its own there, lands in
//                             config.local_files' folder (an engine that keeps its saves beside itself)
//   gdi32   CreateFontIndirectA  config.unsmoothed_text: every font the game makes is one Windows does not smooth
//   advapi32 Reg*             the key in config.registry is answered from the sandbox's settings, and what the game
//                             writes to it is reported for the driver to keep; the real key is never opened
//   engine   window procedure config.keep_active: the window never hears that another program became active, which an
//                             engine without a polling gate stops on
//   engine   DirectInput      config.direct_input: the engine's four reads of its devices give the driver's keys and no
//                             joystick
//   AGE.EXE input polling     keeppolling() stops WM_ACTIVATE from closing the polling gate: windowed AGE ignores
//                             polled buttons and the cursor while inactive, and a driven AGE always is. It is
//                             installed once the window exists, because AGE.EXE is unpacked at run time.
//   AGE.EXE op 0x60           randseed(seed) replaces the draw op 0x60 takes from the CRT's rand() with the seeded
//                             per-site stream the port computes (VirtualMachine.DeterministicRandom.cs); null
//                             gives the game its own draws back. Installed at the first seed, for the same reason.
//   AGE.EXE model clock       modeltime(seconds) poses every 3D model at that time: at mesh_slot_advance_time (the
//                             profile's [native.models] advance) it sets the slot's controller's track 0 to the time
//                             and the delta to 0; null removes the hook, and each clock runs on from there.
//
// SYS5's engine calls the W functions, with text in UTF-16: config.wide hooks those in place of MessageBoxA,
// DefWindowProcA, joyGetDevCapsA and SHGetFolderPathA, and gives and takes a box's text as UTF-16LE bytes.
//
// Facts behind each hook: docs/engine-re.md, "Where native input comes from" and "Driving native AGE".

const held = new Set();
let hwnd = ptr(0);
let cursor = null;               // the driver's client point [x, y]; null parks the cursor off-screen
let config = null;
const hooked = new Set();       // modules whose hooks are in place (hooked() reports these)
const attempted = new Set();    // modules tried once: a hook that failed is reported as hook-error, not retried
let warps = { count: 0, last: null };   // SetCursorPos calls since the driver last asked
const OFFSCREEN = -32000;

// The name of a function the engine calls in its A or its W form.
function textual(name) {
    return name + (config.wide ? 'W' : 'A');
}

function report(kind, fields) {
    send(Object.assign({ kind }, fields || {}));
}

function cstring(pointer, limit) {
    const bytes = [];
    if (pointer.isNull()) return bytes;
    for (let i = 0; i < limit; i++) {
        const value = pointer.add(i).readU8();
        if (value === 0) break;
        bytes.push(value);
    }
    return bytes;
}

// The bytes of a text the engine passes, of at most `limit` characters.
function engineText(pointer, limit) {
    if (!config.wide) return cstring(pointer, limit);
    const bytes = [];
    if (pointer.isNull()) return bytes;
    for (let i = 0; i < limit; i++) {
        const value = pointer.add(i * 2).readU16();
        if (value === 0) break;
        bytes.push(value & 0xff, value >> 8);
    }
    return bytes;
}

function hex(bytes) {
    return bytes.map(value => ('0' + value.toString(16)).slice(-2)).join('');
}

function startsWith(bytes, prefix) {
    if (bytes.length < prefix.length) return false;
    for (let i = 0; i < prefix.length; i++) if (bytes[i] !== prefix[i]) return false;
    return true;
}

// Two CModule rules for the hooks below. A CModule exports a 32-bit stdcall function under its decorated name
// (`replacement` as `_replacement@16`). Its own globals are read-only once linked, so a pointer JS fills in lives in
// Memory.alloc storage that the C code declares extern.
function cPointers(...names) {
    const symbols = {};
    for (const name of names) symbols[name] = Memory.alloc(Process.pointerSize);
    return symbols;
}

function cFunction(module, name) {
    const symbol = Object.keys(module).find(key => key === name || key === `_${name}` || key.startsWith(`_${name}@`));
    if (symbol === undefined) throw new Error(`CModule has no ${name}`);
    return module[symbol];
}

function hookUser32(module) {
    const clientToScreen = new NativeFunction(module.getExportByName('ClientToScreen'), 'int',
        ['pointer', 'pointer'], 'stdcall');
    const screenToClient = new NativeFunction(module.getExportByName('ScreenToClient'), 'int',
        ['pointer', 'pointer'], 'stdcall');
    const getClientRect = new NativeFunction(module.getExportByName('GetClientRect'), 'int',
        ['pointer', 'pointer'], 'stdcall');
    const postMessage = new NativeFunction(module.getExportByName('PostMessageA'), 'int',
        ['pointer', 'uint', 'uint', 'uint'], 'stdcall');
    const WM_MOUSEMOVE = 0x200;
    const insideClient = point => {
        const rect = Memory.alloc(16);
        if (!getClientRect(hwnd, rect)) return false;
        return point[0] >= rect.readS32() && point[0] < rect.add(8).readS32()
            && point[1] >= rect.add(4).readS32() && point[1] < rect.add(12).readS32();
    };
    // MK_LBUTTON, MK_RBUTTON, MK_SHIFT, MK_CONTROL from the keys the driver holds
    const mouseKeyFlags = () => (held.has(0x01) ? 0x1 : 0) | (held.has(0x02) ? 0x2 : 0)
        | (held.has(0x10) ? 0x4 : 0) | (held.has(0x11) ? 0x8 : 0);
    const lparam = point => ((point[1] & 0xffff) << 16 | (point[0] & 0xffff)) >>> 0;

    Interceptor.replace(module.getExportByName('GetAsyncKeyState'), new NativeCallback(
        vk => held.has(vk & 0xff) ? 0x8000 : 0, 'int', ['int'], 'stdcall'));

    Interceptor.replace(module.getExportByName('GetCursorPos'), new NativeCallback(point => {
        if (point.isNull()) return 0;
        if (cursor === null || hwnd.isNull()) {
            point.writeS32(OFFSCREEN);
            point.add(4).writeS32(OFFSCREEN);
            return 1;
        }
        point.writeS32(cursor[0]);
        point.add(4).writeS32(cursor[1]);
        clientToScreen(hwnd, point);
        return 1;
    }, 'int', ['pointer'], 'stdcall'));

    // AGE glides the cursor onto a dialog's default button with a run of SetCursorPos calls; the driver collects
    // them through warps() instead of one message each. Windows also sends a WM_MOUSEMOVE to the window under a
    // moved cursor. AGE's hotspots are hit-tested only on WM_MOUSEMOVE, and its ADV callbacks nudge the cursor by
    // a pixel to re-hit-test, so a moved point inside the client area posts one too.
    Interceptor.replace(module.getExportByName('SetCursorPos'), new NativeCallback((x, y) => {
        if (!hwnd.isNull()) {
            const point = Memory.alloc(8);
            point.writeS32(x);
            point.add(4).writeS32(y);
            screenToClient(hwnd, point);
            const moved = [point.readS32(), point.add(4).readS32()];
            const changed = cursor === null || cursor[0] !== moved[0] || cursor[1] !== moved[1];
            cursor = moved;
            if (changed && insideClient(moved)) postMessage(hwnd, WM_MOUSEMOVE, mouseKeyFlags(), lparam(moved));
        }
        warps.count += 1;
        warps.last = cursor;
        return 1;
    }, 'int', ['int', 'int'], 'stdcall'));

    mapVirtualKey = new NativeFunction(module.getExportByName('MapVirtualKeyA'), 'uint', ['uint', 'uint'], 'stdcall');
    hookMessageBox(module.getExportByName(textual('MessageBox')));
    countButtonClicks(module);
    if (config.background) keepInBackground(module);
}

// The driver presses a dialog's button by posting BM_CLICK, which AGE's thread takes only when it next dispatches a
// posted message, as it would a user's click: the 設定 dialog's first VRAM query holds it for about 2 s. This counts
// the BM_CLICKs AGE's thread takes, so the driver can wait for its press. A modal dialog's loop hands them to
// IsDialogMessage, which dispatches them without the exported DispatchMessage; other loops call DispatchMessage. C,
// since both carry every message.
let clickCounter = null;      // keeps the CModule alive

function countButtonClicks(module) {
    const pointers = cPointers('click_count', 'click_window');
    pointers.click_count.writeU32(0);
    pointers.click_window.writePointer(NULL);
    const counter = new CModule(`
#include <gum/guminterceptor.h>

typedef struct { void *window; unsigned int message; } message_head;
extern volatile unsigned int click_count;
extern void * volatile click_window;

static void count(message_head *message)
{
    if (message != 0 && message->message == 0xf5) {                                  /* BM_CLICK */
        click_window = message->window;
        click_count++;
    }
}

void on_dispatch(GumInvocationContext *context)                                        /* DispatchMessage(msg) */
{
    count(gum_invocation_context_get_nth_argument(context, 0));
}

void on_dialog_message(GumInvocationContext *context)                                  /* IsDialogMessage(dlg, msg) */
{
    count(gum_invocation_context_get_nth_argument(context, 1));
}
`, pointers);
    for (const name of ['DispatchMessageA', 'DispatchMessageW'])
        Interceptor.attach(module.getExportByName(name), { onEnter: cFunction(counter, 'on_dispatch') });
    for (const name of ['IsDialogMessageA', 'IsDialogMessageW'])
        Interceptor.attach(module.getExportByName(name), { onEnter: cFunction(counter, 'on_dialog_message') });
    clickCounter = { counter, pointers };
}

function buttonClicks() {
    if (clickCounter === null) return null;
    return { count: clickCounter.pointers.click_count.readU32(),
             window: clickCounter.pointers.click_window.readPointer().toUInt32() };
}

// A driven AGE must not take the user's foreground. AGE never asks for it: it creates its main window with WS_VISIBLE
// and shows it, and Windows makes an activated window the foreground one when its process may set the foreground. A
// process started by one that may set it gets that permission too, and keeps it until it activates a window or the
// user clicks or types. Measured 2026-11-06 with LockSetForegroundWindow(LSFW_LOCK), which succeeds only with the
// permission: a driven AGE kept it through 90 s of user idle time, took the foreground at start in three of three
// sessions, and once that was stopped, its first dialog took it instead in four of four. In a background session:
//   CreateWindowExA/W   a visible top-level window is created under LSFW_LOCK, which keeps its activation inside AGE's
//                       thread and spends the permission; LSFW_UNLOCK follows. If the permission survives, the lock is
//                       kept and retried every second until it is gone.
//   ShowWindow          the same, for an engine that creates its window hidden and then shows it (ARCGameEngine 0.87D).
//   DefWindowProcA/W    SC_MINIMIZE leaves the minimized window inactive in its thread, as a user's minimize of the
//                       foreground window does: a hidden helper window on AGE's thread takes the activation. Windows
//                       makes a restored window that is still active in its thread the foreground one even without the
//                       permission. SC_RESTORE then restores with SW_SHOWNOACTIVATE.
//   SetWindowPos        an engine that makes its window topmost (config.topmost) gets the bottom of the z-order instead,
//                       and its window is created without that style.
// AGE's main window is then active in its thread without being the foreground one, as for a native AGE the user has
// switched away from, so Windows' keyboard menu works and nothing AGE does takes the foreground.
const WS_EX_TOPMOST = 0x8;
const HWND_BOTTOM = 1;
const HWND_TOPMOST = -1;
const SWP_NOACTIVATE = 0x10;
const WS_CHILD = 0x40000000;
const WS_VISIBLE = 0x10000000;
const GWL_STYLE = -16;
const ACTIVATING_SHOWS = new Set([1, 2, 3, 5, 9, 10]);  // SW_SHOWNORMAL, _SHOWMINIMIZED, _MAXIMIZE, _SHOW, _RESTORE, _SHOWDEFAULT
const LSFW_LOCK = 1;
const LSFW_UNLOCK = 2;
let lockForeground = null;  // LockSetForegroundWindow
let permission = 'unknown';  // 'none' if AGE never had it; 'held' while the lock outlives an activation; 'spent'
let systemCommandHook = null;  // keeps the CModule alive

// LSFW_LOCK succeeds only while AGE may set the foreground, so a fresh lock means the permission survives.
function permissionSpent() {
    lockForeground(LSFW_UNLOCK);
    if (lockForeground(LSFW_LOCK)) return false;
    permission = 'spent';
    report('foreground', { permission });
    return true;
}

function keepInBackground(module) {
    lockForeground = new NativeFunction(module.getExportByName('LockSetForegroundWindow'), 'int', ['uint'], 'stdcall');

    // Whether the first window's activation now runs under the lock.
    const lockFirst = () => {
        if (lockForeground(LSFW_LOCK) !== 0) return true;
        permission = 'none';
        report('foreground', { permission });
        return false;
    };
    const spendPermission = () => {
        if (permissionSpent()) return;
        permission = 'held';
        report('foreground', { permission });
        const timer = setInterval(() => { if (permissionSpent()) clearInterval(timer); }, 1000);
    };
    for (const name of ['CreateWindowExA', 'CreateWindowExW']) {
        Interceptor.attach(module.getExportByName(name), {
            onEnter(args) {
                const style = args[3].toUInt32();
                this.locked = false;
                if (config.topmost && (style & WS_CHILD) === 0) args[0] = args[0].and(ptr(WS_EX_TOPMOST).not());
                if (permission !== 'unknown' || (style & WS_CHILD) !== 0 || (style & WS_VISIBLE) === 0) return;
                this.locked = lockFirst();
            },
            onLeave() {
                if (this.locked) spendPermission();
            },
        });
    }
    const getWindowLong = new NativeFunction(module.getExportByName('GetWindowLongA'), 'uint', ['pointer', 'int'],
        'stdcall');
    Interceptor.attach(module.getExportByName('ShowWindow'), {
        onEnter(args) {
            this.locked = permission === 'unknown' && ACTIVATING_SHOWS.has(args[1].toInt32())
                && (getWindowLong(args[0], GWL_STYLE) & WS_CHILD) === 0 && lockFirst();
        },
        onLeave() {
            if (this.locked) spendPermission();
        },
    });

    if (config.topmost) {
        Interceptor.attach(module.getExportByName('SetWindowPos'), {
            onEnter(args) {
                if (args[1].toInt32() !== HWND_TOPMOST) return;
                args[1] = ptr(HWND_BOTTOM);
                args[6] = args[6].or(SWP_NOACTIVATE);
            },
        });
    }

    // Windows' own minimize and restore run inside DefWindowProc, in the kernel, so DefWindowProcA is wrapped before
    // they get there. AGE's window procedure has already seen the command (it clears run-state 0x1000000 on SC_RESTORE). C, not
    // JS, since DefWindowProc carries every message and runs Windows' modal loops.
    const pointers = cPointers('original', 'is_iconic', 'show_window', 'create_window', 'get_active', 'set_active',
        'helper');
    const commands = new CModule(`
typedef long (__attribute__((stdcall)) *defproc_fn)(void *, unsigned int, unsigned int, long);
typedef int (__attribute__((stdcall)) *iconic_fn)(void *);
typedef int (__attribute__((stdcall)) *show_fn)(void *, int);
typedef void *(__attribute__((stdcall)) *create_fn)(unsigned long, const char *, const char *, unsigned long, int, int,
                                                    int, int, void *, void *, void *, void *);
typedef void *(__attribute__((stdcall)) *active_fn)(void);
typedef void *(__attribute__((stdcall)) *set_active_fn)(void *);
extern defproc_fn original;
extern iconic_fn is_iconic;
extern show_fn show_window;
extern create_fn create_window;
extern active_fn get_active;
extern set_active_fn set_active;
extern void *helper;

long __attribute__((stdcall)) replacement(void *window, unsigned int message, unsigned int wparam, long lparam)
{
    unsigned int command = wparam & 0xfff0;
    if (message == 0x112 && command == 0xf020) {                                      /* WM_SYSCOMMAND SC_MINIMIZE */
        long result = original(window, message, wparam, lparam);
        if (is_iconic(window) && get_active() == window) {
            if (helper == 0)                                   /* hidden WS_POPUP, WS_EX_TOOLWINDOW, on AGE's thread */
                helper = create_window(0x80, "STATIC", "", 0x80000000, 0, 0, 0, 0, 0, 0, 0, 0);
            if (helper != 0)
                set_active(helper);
        }
        return result;
    }
    if (message == 0x112 && command == 0xf120 && is_iconic(window)) {                /* WM_SYSCOMMAND SC_RESTORE */
        show_window(window, 4);                                                     /* SW_SHOWNOACTIVATE */
        return 0;
    }
    return original(window, message, wparam, lparam);
}
`, pointers);
    pointers.is_iconic.writePointer(module.getExportByName('IsIconic'));
    pointers.show_window.writePointer(module.getExportByName('ShowWindow'));
    pointers.create_window.writePointer(module.getExportByName('CreateWindowExA'));
    pointers.get_active.writePointer(module.getExportByName('GetActiveWindow'));
    pointers.set_active.writePointer(module.getExportByName('SetActiveWindow'));
    pointers.helper.writePointer(NULL);
    pointers.original.writePointer(Interceptor.replaceFast(module.getExportByName(textual('DefWindowProc')),
        cFunction(commands, 'replacement')));
    systemCommandHook = { commands, pointers };
}

// MessageBox's replacement is C, not a JS NativeCallback: a shown box runs its modal loop inside the call, and
// with a JS frame around that loop AGE died (0xC000041D) as soon as the box painted. JS runs only for the policy
// lookup before the call and the report after it.
let messageBoxHook = null;    // keeps the CModule and its callbacks alive

function hookMessageBox(messageBox) {
    const lookup = new NativeCallback((text, caption, style) => {
        const body = engineText(text, 4096);
        const title = hex(engineText(caption, 512));
        const policy = config.dialogs.find(dialog => startsWith(body, dialog.match));
        if (policy !== undefined) {
            report('dialog', { text: hex(body), caption: title, style, answered: policy.answer });
            return policy.answer;
        }
        report('dialog', { text: hex(body), caption: title, style, shown: true });
        return 0;
    }, 'int', ['pointer', 'pointer', 'uint']);
    const closed = new NativeCallback((text, result) => {
        report('dialog-closed', { text: hex(engineText(text, 4096)), result });
    }, 'void', ['pointer', 'int']);
    const pointers = cPointers('original');
    const module = new CModule(`
typedef int (__attribute__((stdcall)) *box_fn)(void *, const char *, const char *, unsigned int);
extern int dialog_lookup(const char *text, const char *caption, unsigned int style);
extern void dialog_closed(const char *text, int result);
extern box_fn original;

int __attribute__((stdcall)) replacement(void *owner, const char *text, const char *caption, unsigned int style)
{
    int answer = dialog_lookup(text, caption, style);
    if (answer != 0)
        return answer;
    int result = original(owner, text, caption, style);
    dialog_closed(text, result);
    return result;
}
`, Object.assign({ dialog_lookup: lookup, dialog_closed: closed }, pointers));
    pointers.original.writePointer(Interceptor.replaceFast(messageBox, cFunction(module, 'replacement')));
    messageBoxHook = { module, lookup, closed, pointers };
}

function hookWinmm(module) {
    // joyGetNumDevs is not hooked: on Windows 10 it is the 4-byte constant `push 0x10; pop eax; ret`, too short to
    // patch, and it reports slots rather than devices. A slot with no device answers JOYERR_UNPLUGGED.
    const failed = [];
    const replace = (name, value, argumentTypes) => {
        const target = module.findExportByName(name);
        if (target === null) return;
        try {
            Interceptor.replace(target, new NativeCallback(() => value, 'uint', argumentTypes, 'stdcall'));
        } catch (error) {
            failed.push(`${name}: ${error}`);
        }
    };
    replace('joyGetPosEx', 167, ['uint', 'pointer']);              // JOYERR_UNPLUGGED
    replace('joyGetPos', 167, ['uint', 'pointer']);
    replace(textual('joyGetDevCaps'), 167, ['uint', 'pointer', 'uint']);
    if (failed.length) throw new Error(failed.join('; '));
}

function hookShell32(module) {
    const name = textual('SHGetFolderPath');
    const target = module.findExportByName(name);
    if (target === null) {
        // Unhooked, AGE would keep its saves in the real folders: say so now, not as a leak found at shutdown.
        if (config.folders !== null) throw new Error(`${name} is not exported; the save sandbox cannot redirect AGE`);
        return;
    }
    Interceptor.attach(target, {
        onEnter(args) {
            this.csidl = args[1].toInt32();
            this.out = args[4];
        },
        onLeave(result) {
            const folder = config.folders === null ? undefined : config.folders[String(this.csidl & 0xff)];
            if (folder === undefined || this.out.isNull()) {
                report('folder', { csidl: this.csidl, redirected: false });
                return;
            }
            if (config.wide) this.out.writeUtf16String(folder);
            else this.out.writeUtf8String(folder);       // the driver only passes ASCII paths
            result.replace(ptr(0));                     // S_OK
            report('folder', { csidl: this.csidl, redirected: true, path: folder });
        },
    });
}

const REGDB_E_CLASSNOTREG = 0x80040154;
const refusedCreations = new Map();    // clsid -> times refused

function guidText(pointer) {
    const data4 = pointer.add(8).readByteArray(8);
    const tail = Array.from(new Uint8Array(data4), byte => byte.toString(16).padStart(2, '0'));
    const pad = (value, width) => value.toString(16).padStart(width, '0');
    return [pad(pointer.readU32(), 8), pad(pointer.add(4).readU16(), 4), pad(pointer.add(6).readU16(), 4),
            tail.slice(0, 2).join(''), tail.slice(2).join('')].join('-').toUpperCase();
}

function hookCombase(module) {
    const refused = new Set(config.refuse_classes || []);
    if (refused.size === 0) return;
    const target = module.findExportByName('CoCreateInstance');
    if (target === null) throw new Error('CoCreateInstance is not exported; the profile\'s refused classes would load');
    // Calling the target through a NativeFunction inside its replacement reaches the original implementation.
    const original = new NativeFunction(target, 'uint', ['pointer', 'pointer', 'uint', 'pointer', 'pointer'], 'stdcall');
    Interceptor.replace(target, new NativeCallback((clsid, outer, context, iid, out) => {
        const text = clsid.isNull() ? '' : guidText(clsid);
        if (!refused.has(text)) return original(clsid, outer, context, iid, out);
        if (!out.isNull()) out.writePointer(ptr(0));
        const times = (refusedCreations.get(text) || 0) + 1;
        refusedCreations.set(text, times);
        if (times === 1) report('refused-class', { clsid: text });
        return REGDB_E_CLASSNOTREG;
    }, 'uint', ['pointer', 'pointer', 'uint', 'pointer', 'pointer'], 'stdcall'));
}

// An engine that keeps its saves beside its executable opens them by their bare names, as it does its scripts and
// archives. A bare name goes to the sandbox when the game writes it or it is a save (config.local_files.saves, a
// suffix), whether or not the sandbox has it; any other is read from there only when an earlier write put it there.
// With a folder for its saves (config.local_files.saves_folder), every path below that folder goes to the sandbox's folder
// of the same name, in each call that takes a path.
const GENERIC_WRITE = 0x40000000;
const INVALID_FILE_ATTRIBUTES = 0xffffffff;

function isBareName(bytes) {
    for (let i = 0; i < bytes.length; i++) {
        const value = bytes[i];
        if ((value >= 0x81 && value <= 0x9f) || (value >= 0xe0 && value <= 0xfc)) {
            i++;                                    // a cp932 lead byte: its trail byte may be a backslash
            continue;
        }
        if (value === 0x5c || value === 0x2f || value === 0x3a) return false;       // \ / :
    }
    return bytes.length > 0;
}

function calledByGame(address) {
    const game = Process.mainModule;
    return address.compare(game.base) >= 0 && address.compare(game.base.add(game.size)) < 0;
}

function hookKernel32(module) {
    const files = config.local_files;
    if (files === null || files === undefined) return;
    const attributes = new NativeFunction(module.getExportByName('GetFileAttributesA'), 'uint', ['pointer'], 'stdcall');
    const upper = bytes => bytes.map(value => value >= 0x61 && value <= 0x7a ? value - 0x20 : value);
    const ascii = text => Array.from(text, character => character.charCodeAt(0));
    const suffix = files.saves === null ? null : upper(ascii(files.saves));
    const below = files.saves_folder === null ? null : upper(ascii(files.saves_folder));
    const folder = ascii(files.folder + '\\');
    // SAVE, SAVE\x and .\SAVE\x; an absolute path is another file's.
    const inSaves = name => {
        const at = name.length > 1 && name[0] === 0x2e && name[1] === 0x5c ? 2 : 0;
        if (below === null || !upper(name.slice(at, at + below.length)).every((value, index) => value === below[index])
            || name.length < at + below.length) return null;
        const rest = name.slice(at + below.length);
        return rest.length === 0 || rest[0] === 0x5c ? name.slice(at) : null;
    };
    const sandboxed = name => {
        const path = Memory.alloc(folder.length + name.length + 1);
        path.writeByteArray(folder.concat(name, [0]));
        return path;
    };
    Interceptor.attach(module.getExportByName('CreateFileA'), {
        onEnter(args) {
            let name = cstring(args[0], 260);
            const inFolder = inSaves(name);
            if (inFolder !== null) name = inFolder;
            else if (!calledByGame(this.returnAddress) || !isBareName(name)) return;
            const tail = suffix === null ? [] : upper(name.slice(-suffix.length));
            const save = inFolder !== null || suffix !== null && tail.length === suffix.length
                && tail.every((value, index) => value === suffix[index]);
            const write = (args[1].toUInt32() & GENERIC_WRITE) !== 0;
            const path = sandboxed(name);
            if (!save && !write && attributes(path) === INVALID_FILE_ATTRIBUTES) return;
            this.path = path;                       // keeps it alive for the call
            args[0] = path;
            if (write) report('file-written', { name: hex(name) });
        },
    });
    // A file it wrote by its bare name is deleted by that name too (3.37C's $$AGE.TMP, which says the program runs).
    Interceptor.attach(module.getExportByName('DeleteFileA'), {
        onEnter(args) {
            const name = cstring(args[0], 260);
            if (!isBareName(name)) return;
            const path = sandboxed(name);
            if (attributes(path) === INVALID_FILE_ATTRIBUTES) return;
            this.path = path;                       // keeps it alive for the call
            args[0] = path;
        },
    });
    if (below === null) return;
    // The engine makes the folder, writes a save under another name, and moves the old one aside.
    const paths = { CreateDirectoryA: 1, DeleteFileA: 1, FindFirstFileA: 1, GetFileAttributesA: 1, SetFileAttributesA: 1,
                    MoveFileA: 2, CopyFileA: 2 };
    for (const [call, count] of Object.entries(paths)) {
        Interceptor.attach(module.getExportByName(call), {
            onEnter(args) {
                this.paths = [];                    // keeps the allocations alive for the call: args[k] reads as a plain pointer
                for (let k = 0; k < count; k++) {
                    const name = inSaves(cstring(args[k], 260));
                    if (name === null) continue;
                    const path = sandboxed(name);
                    this.paths.push(path);
                    args[k] = path;
                }
            },
        });
    }
}

const HKEY_CURRENT_USER = 0x80000001;
const REGISTRY_KEY = 0x0ace0001;                    // the handle the game gets for its key; no real one is odd
const ERROR_FILE_NOT_FOUND = 2;
const ERROR_MORE_DATA = 234;

function hookAdvapi32(module) {
    const registry = config.registry;
    if (registry === null || registry === undefined) return;
    const lower = bytes => hex(bytes.map(value => value >= 0x41 && value <= 0x5a ? value + 0x20 : value));
    const key = lower(registry.key);
    const values = new Map(registry.values.map(value => [lower(value.name), { type: value.type, data: value.data }]));
    const isKey = (root, path) => root.toUInt32() === HKEY_CURRENT_USER && !path.isNull()
        && lower(cstring(path, 512)) === key;
    const isOurs = handle => handle.toUInt32() === REGISTRY_KEY;
    // Calling the target through a NativeFunction inside its replacement reaches the original implementation.
    const replace = (name, argumentTypes, answer) => {
        const target = module.getExportByName(name);
        const original = new NativeFunction(target, 'uint', argumentTypes, 'stdcall');
        Interceptor.replace(target, new NativeCallback((...args) => {
            const result = answer(...args);
            return result === undefined ? original(...args) : result;
        }, 'uint', argumentTypes, 'stdcall'));
    };
    replace('RegCreateKeyExA', ['pointer', 'pointer', 'uint', 'pointer', 'uint', 'uint', 'pointer', 'pointer', 'pointer'],
        (root, path, reserved, kind, options, access, security, handle, disposition) => {
            if (!isKey(root, path)) return undefined;
            handle.writeU32(REGISTRY_KEY);
            if (!disposition.isNull()) disposition.writeU32(2);                     // REG_OPENED_EXISTING_KEY
            return 0;
        });
    replace('RegOpenKeyExA', ['pointer', 'pointer', 'uint', 'uint', 'pointer'], (root, path, options, access, handle) => {
        if (!isKey(root, path)) return undefined;
        handle.writeU32(REGISTRY_KEY);
        return 0;
    });
    replace('RegQueryValueExA', ['pointer', 'pointer', 'pointer', 'pointer', 'pointer', 'pointer'],
        (handle, name, reserved, type, data, size) => {
            if (!isOurs(handle)) return undefined;
            const value = values.get(lower(cstring(name, 256)));
            if (value === undefined) return ERROR_FILE_NOT_FOUND;
            if (!type.isNull()) type.writeU32(value.type);
            if (size.isNull()) return 0;
            const room = size.readU32();
            size.writeU32(value.data.length);
            if (data.isNull()) return 0;
            if (room < value.data.length) return ERROR_MORE_DATA;
            data.writeByteArray(value.data);
            return 0;
        });
    replace('RegSetValueExA', ['pointer', 'pointer', 'uint', 'uint', 'pointer', 'uint'],
        (handle, name, reserved, type, data, size) => {
            if (!isOurs(handle)) return undefined;
            const bytes = Array.from(new Uint8Array(data.readByteArray(size)));
            const nameBytes = cstring(name, 256);
            values.set(lower(nameBytes), { type, data: bytes });
            report('registry-set', { name: hex(nameBytes), type, data: hex(bytes) });
            return 0;
        });
    replace('RegCloseKey', ['pointer'], handle => isOurs(handle) ? 0 : undefined);
}

// An engine that draws its text with TextOutA over a key colour gets that colour into every smoothed glyph's edge, which
// the copy to the screen then shows as a rim: めいどいんばに～'s letters have green ones on any Windows that smooths fonts.
// The game's look, and the port's, is the unsmoothed one.
const LOGFONT_QUALITY = 26, NONANTIALIASED_QUALITY = 3;

function hookGdi32(module) {
    if (!config.unsmoothed_text) return;
    Interceptor.attach(module.getExportByName('CreateFontIndirectA'), {
        onEnter(args) {
            if (calledByGame(this.returnAddress)) args[0].add(LOGFONT_QUALITY).writeU8(NONANTIALIASED_QUALITY);
        },
    });
}

const HOOKS = { 'gdi32.dll': hookGdi32, 'user32.dll': hookUser32, 'winmm.dll': hookWinmm, 'shell32.dll': hookShell32,
                'combase.dll': hookCombase, 'kernel32.dll': hookKernel32, 'advapi32.dll': hookAdvapi32 };

function hookModule(module) {
    const name = module.name.toLowerCase();
    const hook = HOOKS[name];
    if (hook === undefined || attempted.has(name) || config === null) return;
    attempted.add(name);
    try {
        hook(module);
        hooked.add(name);
        report('hooked', { module: module.name });
    } catch (error) {
        report('hook-error', { module: module.name, error: String(error) });
    }
}

// The [native.*] facts are addresses of the image at its preferred base, 0x400000, as the dumps and the Ghidra images
// read it. The packed builds always load there; 天秤のLa DEA。's unpacked 4.45D keeps its relocations, and Windows may
// load it elsewhere. imageDelta is the module's load base less 0x400000, set by init().
const IMAGE_BASE = 0x400000;
let imageDelta = 0;

function image(address) {
    return ptr(address).add(imageDelta);
}

let pollingKept = null;    // { count } once keeppolling() has run

function keepPolling() {
    const facts = config.keep_polling;
    if (facts === null || facts === undefined) return null;
    if (pollingKept === null) {
        const activateReturn = image(facts.activate_return);
        pollingKept = { count: 0 };
        // input_set_polling_enabled(this = input manager, disable): thiscall, so args[0] is the stack argument.
        Interceptor.attach(image(facts.setter), {
            onEnter(args) {
                if (this.returnAddress.equals(activateReturn) && !args[0].isNull()) {
                    args[0] = ptr(0);
                    pollingKept.count += 1;
                }
            },
        });
    }
    const ctx = image(config.engine.ctx_global).readPointer();
    if (!ctx.isNull()) ctx.add(facts.gate).writeU32(1);   // undo a deactivation that came before the hook
    return pollingKept.count;
}

// An engine without a polling gate stops its main loop while another program is active: its window procedure sets a
// run-state bit on WM_ACTIVATEAPP(FALSE) and the loop waits for a message while it is set. The probe turns that message
// into WM_NULL. A deactivation that came before it is undone by a WM_ACTIVATEAPP(TRUE), which the procedure ignores
// while the bit is clear. C, since the procedure runs the game's modal dialogs.
let activeKept = null;       // { module, pointers } once keepActive() has run
const WM_ACTIVATEAPP = 0x1c;

function keepActive() {
    const facts = config.keep_active;
    if (facts === null || facts === undefined) return null;
    if (activeKept === null) {
        const pointers = cPointers('ignored');
        pointers.ignored.writeU32(0);
        const module = new CModule(`
#include <gum/guminterceptor.h>

extern volatile unsigned int ignored;

void on_message(GumInvocationContext *context)                       /* procedure(window, message, wparam, lparam) */
{
    if ((unsigned int) gum_invocation_context_get_nth_argument(context, 1) != 0x1c
        || gum_invocation_context_get_nth_argument(context, 2) != 0)
        return;
    gum_invocation_context_replace_nth_argument(context, 1, 0);
    ignored++;
}
`, pointers);
        Interceptor.attach(image(facts.window_proc), { onEnter: cFunction(module, 'on_message') });
        activeKept = { module, pointers };
        const postMessage = new NativeFunction(Process.getModuleByName('user32.dll').getExportByName('PostMessageA'),
            'int', ['pointer', 'uint', 'uint', 'uint'], 'stdcall');
        postMessage(hwnd, WM_ACTIVATEAPP, 1, 0);
    }
    return activeKept.pointers.ignored.readU32();
}

// An engine that reads DirectInput devices itself: four functions, each a thiscall on the input object. The keyboard's
// two OR a bit into the caller's mask for each key of the object's table (key_count entries of DirectInput scan codes at
// key_table) that is down, or that went down since the last read. Their replacements read the driver's keys. The
// joystick's two, which also take the device's index, leave the mask as it is. C, since the main loop calls them
// without a pause while a page waits; each keyboard thunk turns the thiscall into the stdcall TinyCC can write.
let directInput = null;      // { module, pointers, held, pressed } once replaceDirectInput() has run
let mapVirtualKey = null;
// Keys whose DirectInput scan code is the extended one, 0x80 above MapVirtualKey's: the arrows and the block above
// them, right Ctrl and Alt, and the numeric keypad's divide.
const EXTENDED_KEYS = new Set([0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x28, 0x2d, 0x2e, 0x5b, 0x5c, 0x5d, 0x6f,
                               0xa3, 0xa5]);

function scanCode(vk) {
    const code = mapVirtualKey === null ? 0 : mapVirtualKey(vk, 0) & 0x7f;
    return code === 0 ? 0 : code | (EXTENDED_KEYS.has(vk) ? 0x80 : 0);
}

function replaceDirectInput() {
    const facts = config.direct_input;
    if (facts === null || facts === undefined || directInput !== null) return directInput !== null;
    const symbols = { held: Memory.alloc(256), pressed: Memory.alloc(256) };
    const module = new CModule(`
extern volatile unsigned char held[256];
extern volatile unsigned char pressed[256];
#define KEY_COUNT ${facts.key_count}
#define KEY_TABLE ${facts.key_table}

void __attribute__((stdcall)) keyboard_state(unsigned char *input, unsigned int *mask)
{
    int count = *(int *) (input + KEY_COUNT);
    int *table = (int *) (input + KEY_TABLE);
    for (int i = 0; i < count; i++)
        if (held[table[i] & 0xff])
            *mask |= 1u << i;
}

void __attribute__((stdcall)) keyboard_presses(unsigned char *input, unsigned int *mask)
{
    int count = *(int *) (input + KEY_COUNT);
    int *table = (int *) (input + KEY_TABLE);
    for (int i = 0; i < count; i++) {
        if (pressed[table[i] & 0xff]) {
            pressed[table[i] & 0xff] = 0;
            *mask |= 1u << i;
        }
    }
}
`, symbols);
    const thunks = Memory.alloc(Process.pageSize);
    const thunk = (index, write) => {
        const address = thunks.add(index * 16);
        Memory.patchCode(address, 16, code => write(code, address));
        return address;
    };
    const keyboard = name => (code, address) => {
        // pop eax; push ecx; push eax; jmp name       the object becomes the first stack argument
        const target = cFunction(module, name);
        code.writeByteArray([0x58, 0x51, 0x50, 0xe9]);
        code.add(4).writeS32(target.sub(address.add(8)).toInt32());
    };
    const nothing = code => code.writeByteArray([0xc2, 0x08, 0x00]);                              // ret 8
    Interceptor.replace(image(facts.keyboard_state), thunk(0, keyboard('keyboard_state')));
    Interceptor.replace(image(facts.keyboard_presses), thunk(1, keyboard('keyboard_presses')));
    Interceptor.replace(image(facts.joystick_state), thunk(2, nothing));
    Interceptor.replace(image(facts.joystick_presses), thunk(3, nothing));
    directInput = { module, thunks, held: symbols.held, pressed: symbols.pressed };
    return true;
}

function setKey(vk, down) {
    if (down) held.add(vk); else held.delete(vk);
    const code = directInput === null ? 0 : scanCode(vk);
    if (code !== 0) {
        directInput.held.add(code).writeU8(down ? 1 : 0);
        if (down) directInput.pressed.add(code).writeU8(1);
    }
}

// Op 0x60's deterministic mode (docs/engine-re.md, "Op 0x60 randomness"). Each call site, the running frame's script
// resource id P and the op's dword offset O, draws MSVC rand() from its own state, first
// seed ^ (P * 0x9E3779B1 + O * 0x85EBCA77) mod 2^32. The handler calls rand() before it fetches an operand, so the
// frame's pc still holds the op's own offset; the probe sits on the instruction after that call and replaces EAX.
let rand = null;          // { seed, draws, sites: Map("P:O" -> { resid, offset, state, draws }) } while seeded
let randProbe = null;
const OP60_RETURN_CODE = [            // null: any byte
    // SYS4: push 2; mov ecx, esi; mov [draw], eax
    [0x6a, 0x02, 0x8b, 0xce, 0xa3],
    // ARCGameEngine 0.87D: mov [draw], eax; mov eax, [esi + 0xae4]
    [0xa3, null, null, null, null, 0x8b, 0x86, 0xe4, 0x0a, 0x00, 0x00],
    // AGE 3.09H and 3.21F: the same with ctx+0x2cda4 and ctx+0x2d25c
    [0xa3, null, null, null, null, 0x8b, 0x86, 0xa4, 0xcd, 0x02, 0x00],
    [0xa3, null, null, null, null, 0x8b, 0x86, 0x5c, 0xd2, 0x02, 0x00],
];

function randDraw() {
    const engine = config.engine;
    const ctx = image(engine.ctx_global).readPointer();
    const frame = ctx.add(ctx.add(engine.cur_ctx_index).readU32() * engine.frame_stride);
    const resid = frame.add(engine.frame_script_resource_id).readU32();
    const offset = ((frame.add(engine.frame_pc).readU32() - frame.add(engine.frame_codebase).readU32()) >>> 2) >>> 0;
    const key = `${resid}:${offset}`;
    let site = rand.sites.get(key);
    if (site === undefined) {
        const mixed = (Math.imul(resid, 0x9e3779b1) + Math.imul(offset, 0x85ebca77)) >>> 0;
        site = { resid, offset, state: (rand.seed ^ mixed) >>> 0, draws: 0 };
        rand.sites.set(key, site);
    }
    site.state = (Math.imul(site.state, 0x343fd) + 0x269ec3) >>> 0;
    site.draws += 1;
    rand.draws += 1;
    return (site.state >>> 16) & 0x7fff;
}

function randSeed(seed) {
    const facts = config.rand;
    if (facts === null || facts === undefined || config.engine === null)
        throw new Error('the profile has no [native.rand] and [native.engine] facts');
    const drawn = rand === null ? { seed: null, draws: 0, sites: [] }
        : { seed: rand.seed, draws: rand.draws,
            sites: Array.from(rand.sites.values(), site => [site.resid, site.offset, site.draws]) };
    if (seed !== null && randProbe === null) {
        const site = image(facts.op60_rand_return);
        const longest = Math.max(...OP60_RETURN_CODE.map(code => code.length));
        const found = Array.from(new Uint8Array(site.readByteArray(longest)));
        if (!OP60_RETURN_CODE.some(code => code.every((byte, index) => byte === null || byte === found[index])))
            throw new Error(`op 0x60's rand() call does not return to the expected code at ${site}: ${hex(found)}`);
        // A probe (a bare function), not an onEnter object: Frida would take the site for a function entry and swap
        // [esp], which here is the handler's saved ESI, for its leave trampoline.
        randProbe = Interceptor.attach(site, function () {
            if (rand !== null) this.context.eax = ptr(randDraw());
        });
    }
    rand = seed === null ? null : { seed: seed >>> 0, draws: 0, sites: new Map() };
    return drawn;
}

let modelPin = null;      // { seconds, poses } while model-time holds the clocks
let modelHook = null;
const setTrackPositions = new Map();   // the controller's SetTrackPosition by address: the hook runs at every model draw
const ADVANCE_ENTRY_BYTES = [0x55, 0x8b, 0xec, 0x83, 0x79, 0x04, 0x00];   // push ebp; mov ebp, esp; cmp [ecx+4], 0
const CONTROLLER_SET_TRACK_POSITION = 0x54;    // ID3DXAnimationController::SetTrackPosition(track, position)

// mesh_slot_advance_time(this = slot, uint ms) is thiscall: ECX is the slot, args[0] the delta. The slot's +4 is its
// ID3DXAnimationController, null for a model without animation.
function modelTime(seconds) {
    const facts = config.models;
    if (facts === null || facts === undefined) throw new Error('the profile has no [native.models] facts');
    const previous = modelPin === null ? { seconds: null, poses: 0 } : modelPin;
    if (seconds === null) {
        if (modelHook !== null) modelHook.detach();
        modelHook = null;
        modelPin = null;
        return previous;
    }
    if (modelHook === null) {
        const entry = image(facts.advance);
        const found = Array.from(new Uint8Array(entry.readByteArray(ADVANCE_ENTRY_BYTES.length)));
        if (found.some((byte, index) => byte !== ADVANCE_ENTRY_BYTES[index]))
            throw new Error(`mesh_slot_advance_time does not start with the expected code at ${entry}: ${hex(found)}`);
        modelHook = Interceptor.attach(entry, {
            onEnter(args) {
                // Read once: the driver's RPC runs on another thread and may clear the pin meanwhile.
                const pin = modelPin;
                if (pin === null) return;
                const controller = this.context.ecx.add(4).readPointer();
                if (controller.isNull()) return;
                const address = controller.readPointer().add(CONTROLLER_SET_TRACK_POSITION).readPointer();
                let setTrackPosition = setTrackPositions.get(address.toString());
                if (setTrackPosition === undefined) {
                    setTrackPosition = new NativeFunction(address, 'int', ['pointer', 'uint', 'double'], 'stdcall');
                    setTrackPositions.set(address.toString(), setTrackPosition);
                }
                setTrackPosition(controller, 0, pin.seconds);
                args[0] = ptr(0);
                pin.poses += 1;
            },
        });
    }
    modelPin = { seconds, poses: 0 };
    return previous;
}

// Windows' keyboard menu starts only in the active window of AGE's thread. This joins that thread's input queue from
// inside AGE's process and activates the window there. In a background session it runs under LSFW_LOCK, so the
// activation stays inside AGE's thread even if AGE could still set the foreground.
function activateInThread(window) {
    const user32 = Process.getModuleByName('user32.dll');
    const call = (name, ret, args) => new NativeFunction(user32.getExportByName(name), ret, args, 'stdcall');
    const thread = call('GetWindowThreadProcessId', 'uint', ['pointer', 'pointer'])(window, NULL);
    const own = new NativeFunction(Process.getModuleByName('kernel32.dll').getExportByName('GetCurrentThreadId'),
        'uint', [], 'stdcall')();
    const attach = call('AttachThreadInput', 'int', ['uint', 'uint', 'int']);
    const locked = lockForeground !== null && lockForeground(LSFW_LOCK) !== 0;
    try {
        if (!thread || !attach(own, thread, 1)) return false;
        try {
            call('SetActiveWindow', 'pointer', ['pointer'])(window);
        } finally {
            attach(own, thread, 0);
        }
        return true;
    } finally {
        if (locked && permission !== 'held') lockForeground(LSFW_UNLOCK);
    }
}

function frameState() {
    const engine = config.engine;
    const ctx = image(engine.ctx_global).readPointer();
    if (ctx.isNull()) return { ctx: '0x0', current: null, frames: [] };
    const current = ctx.add(engine.cur_ctx_index).readU32();
    const frames = [];
    for (let index = 0; index <= Math.min(current, engine.frame_count - 1); index++) {
        const frame = ctx.add(index * engine.frame_stride);
        frames.push({
            index,
            codebase: frame.add(engine.frame_codebase).readU32(),
            pc: frame.add(engine.frame_pc).readU32(),
            resid: frame.add(engine.frame_script_resource_id).readU32(),
        });
    }
    return { ctx: ctx.toString(), current, frames };
}

rpc.exports = {
    init(value) {
        config = value;
        imageDelta = Process.mainModule.base.sub(ptr(IMAGE_BASE)).toInt32();
        Process.enumerateModules().forEach(hookModule);
        Process.attachModuleObserver({ onAdded: hookModule });
        return Array.from(hooked);
    },
    hooked() {
        return Array.from(hooked);
    },
    setwindow(value) {
        hwnd = ptr(value);
    },
    activate(value) {
        return activateInThread(ptr(value));
    },
    clicks() {
        return buttonClicks();
    },
    keeppolling() {
        return keepPolling();
    },
    keepactive() {
        return keepActive();
    },
    replacedirectinput() {
        return replaceDirectInput();
    },
    randseed(seed) {
        return randSeed(seed);
    },
    modeltime(seconds) {
        return modelTime(seconds);
    },
    setcursor(x, y) {
        cursor = [x, y];
    },
    setkey(vk, down) {
        setKey(vk, down);
        return Array.from(held);
    },
    release() {
        Array.from(held).forEach(vk => setKey(vk, false));
    },
    warps() {
        const taken = warps;
        warps = { count: 0, last: null };
        return taken;
    },
    state() {
        if (config === null || config.engine === null) return null;
        try {
            return frameState();
        } catch (error) {
            return { error: String(error) };
        }
    },
};
