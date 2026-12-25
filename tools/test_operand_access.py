#!/usr/bin/env python3
"""Tests for tools/operand_access.py. Run: py -3.11 -X utf8 tools/test_operand_access.py

Registry folding/apply tests are pure. The x86 tests synthesize a tiny flat image (constructor,
handler and accessor stubs) and need capstone; without it they are reported as skipped.
"""
import os
import struct
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import operand_access as A

FAILS = []


def check(cond, msg):
    print(("  ok  " if cond else " FAIL ") + msg)
    if not cond:
        FAILS.append(msg)


# --------------------------------------------------------------------------- synthetic image
BASE = A.IMAGE_BASE
FETCH, WRITE = 0x401000, 0x401010
HANDLER, CONSTRUCTOR, DEFAULT = 0x401100, 0x401400, 0x401500
TABLE = 0x100


class Asm:
    def __init__(self, va):
        self.va, self.code = va, bytearray()

    def here(self):
        return self.va + len(self.code)

    def emit(self, *chunks):
        for chunk in chunks:
            self.code += chunk
        return self

    def call(self, target):
        return self.emit(b"\xE8", struct.pack("<i", target - (self.here() + 5)))


def synthetic_image() -> bytes:
    image = bytearray(0x2000)

    def place(asm):
        image[asm.va - BASE:asm.va - BASE + len(asm.code)] = asm.code

    place(Asm(FETCH).emit(b"\xC2\x04\x00"))           # ret 4
    place(Asm(WRITE).emit(b"\xC2\x08\x00"))           # ret 8
    place(Asm(DEFAULT).emit(b"\xC3"))
    h = Asm(HANDLER)
    h.emit(b"\x6A\x02", b"\x8B\xCE").call(FETCH)      # fetch(2)
    h.emit(b"\x83\xF8\x40", b"\x6A\x02", b"\x8B\xCE")  # cmp eax,0x40; push 2 hoisted above jle
    jle_at = len(h.code)
    h.emit(b"\x7E\x00").call(FETCH)                   # fall-through: fetch(2)
    jmp_at = len(h.code)
    h.emit(b"\xEB\x00")
    target_l1 = h.here()
    h.call(FETCH)                                     # branch target: fetch(2) via the jle source
    target_l2 = h.here()
    h.code[jle_at + 1] = target_l1 - (HANDLER + jle_at + 2)
    h.code[jmp_at + 1] = target_l2 - (HANDLER + jmp_at + 2)
    h.emit(b"\x50", b"\x6A\x01", b"\x8B\xCE").call(WRITE)            # write(1, eax)
    h.emit(b"\xBF\x03\x00\x00\x00", b"\x57", b"\x8B\xCE").call(FETCH)  # mov edi,3; fetch(edi)
    h.emit(b"\xC3")
    place(h)
    c = Asm(CONSTRUCTOR)
    c.emit(b"\xB8", struct.pack("<I", DEFAULT))                         # mov eax, default
    c.emit(b"\x8D\xBE", struct.pack("<I", TABLE))                       # lea edi,[esi+table]
    c.emit(b"\xB9\x00\x04\x00\x00", b"\xF3\xAB")                        # mov ecx,0x400; rep stosd
    c.emit(b"\xC7\x86", struct.pack("<II", TABLE + 0x55 * 4, HANDLER))  # table[0x55] = handler
    c.emit(b"\xC7\x86", struct.pack("<II", TABLE + 0x10 * 4, DEFAULT))  # default override ignored
    c.emit(b"\xC3")
    place(c)
    return bytes(image)


FACTS = A.EngineFacts(CONSTRUCTOR, TABLE, {
    FETCH: A.Accessor("read", 1, "fetch"),
    WRITE: A.Accessor("write", 1, "write"),
})


def test_synthetic_x86():
    try:
        import capstone  # noqa: F401
    except ImportError:
        print("  skip x86 extraction tests (capstone not installed)")
        return
    image = A.Image(synthetic_image())
    table = A.dispatch_table(image, FACTS)
    check(table == {0x55: HANDLER}, "dispatch table reads overrides and drops the stosd default")
    found = A.accesses(image, FACTS.accessors, HANDLER)
    reads = sorted(r["arg"] for r in found if r["access"] == "read")
    check(reads == [2, 2, 2, 3], "fetch indices: hoisted push, branch-target push, register index")
    check([r["arg"] for r in found if r["access"] == "write"] == [1], "write index is the first stack argument")
    by_arg, unresolved = A.contracts(found, 3)
    check(by_arg == {1: ["write"], 2: ["read"], 3: ["read"]}, "contracts fold by operand index")
    check(unresolved == [], "every synthetic call resolves")


PACKED_HANDLER, API_STUB = 0x401600, 0x2750000


def test_packer_stub_junk_byte():
    """A packed image calls an API through `call rel32` into a stub outside the module, then one junk byte."""
    try:
        import capstone  # noqa: F401
    except ImportError:
        print("  skip packer stub test (capstone not installed)")
        return
    image = bytearray(synthetic_image())
    h = Asm(PACKED_HANDLER)
    h.call(API_STUB).emit(b"\xBA")                     # junk 0xBA would decode as mov edx, imm32 over the pushes
    h.emit(b"\x50", b"\x6A\x01", b"\x8B\xCE").call(WRITE)   # write(1, eax)
    h.call(API_STUB).emit(b"\xFF")                     # junk 0xFF would not decode at all
    h.emit(b"\x6A\x02", b"\x8B\xCE").call(FETCH)        # fetch(2)
    h.emit(b"\xC3")
    image[PACKED_HANDLER - BASE:PACKED_HANDLER - BASE + len(h.code)] = h.code
    found = A.accesses(A.Image(bytes(image)), FACTS.accessors, PACKED_HANDLER)
    check([(r["access"], r["arg"]) for r in found] == [("write", 1), ("read", 2)],
          "decoding resumes past the junk byte after an API stub call")


LINKED_HANDLER, JUMPS, LINKED_CONSTRUCTOR = 0x401700, 0x401800, 0x401900


def test_incremental_link_jumps():
    """An incrementally linked image (4.72) calls and registers every function through a jump in a table: the tools
    read each jump as the function it goes to, so the accessors and handlers are the bodies' addresses."""
    try:
        import capstone  # noqa: F401
    except ImportError:
        print("  skip incremental link test (capstone not installed)")
        return
    image = bytearray(synthetic_image())
    jumps = Asm(JUMPS)
    for target in (FETCH, LINKED_HANDLER, DEFAULT):                        # jmp rel32 each, five bytes apart
        jumps.emit(b"\xE9", struct.pack("<i", target - (jumps.here() + 5)))
    jump_fetch, jump_handler, jump_default = JUMPS, JUMPS + 5, JUMPS + 10
    h = Asm(LINKED_HANDLER)
    h.emit(b"\x6A\x02", b"\x8B\xCE").call(jump_fetch).emit(b"\xC3")       # fetch(2), through its jump
    c = Asm(LINKED_CONSTRUCTOR)
    c.emit(b"\xB8", struct.pack("<I", jump_default))
    c.emit(b"\x8D\xBE", struct.pack("<I", TABLE), b"\xB9\x00\x04\x00\x00", b"\xF3\xAB")
    c.emit(b"\xC7\x86", struct.pack("<II", TABLE + 0x55 * 4, jump_handler), b"\xC3")
    for asm in (jumps, h, c):
        image[asm.va - BASE:asm.va - BASE + len(asm.code)] = asm.code
    facts = A.EngineFacts(LINKED_CONSTRUCTOR, TABLE, FACTS.accessors, jumps=(JUMPS, JUMPS + 15))
    linked = A.Image(bytes(image), facts.jumps)
    check(A.dispatch_table(linked, facts) == {0x55: LINKED_HANDLER}, "a handler's jump reads as the handler")
    found = A.accesses(linked, facts.accessors, LINKED_HANDLER)
    check([(r["access"], r["arg"]) for r in found] == [("read", 2)], "a call through a jump reaches the accessor")
    check(A.Image(bytes(image)).resolve(jump_fetch) == jump_fetch, "an image with no table keeps a jump's address")


MEMBER_CONSTRUCTOR, SWITCH_HANDLER, SWITCH_TABLE, THROW, INLINE_HANDLER = 0x401A00, 0x401B00, 0x401C00, 0x401D00, 0x401E00
FETCH_STATIC = 0x402100


def test_an_older_compilers_engine():
    """0.87D's shapes: a table of 12-byte member pointers stored through registers, handlers that throw, switch and
    hold a copy of an accessor instead of a call."""
    try:
        import capstone  # noqa: F401
    except ImportError:
        print("  skip older compiler test (capstone not installed)")
        return
    image = bytearray(synthetic_image())
    c = Asm(MEMBER_CONSTRUCTOR)
    c.emit(b"\x8D\x86", struct.pack("<I", TABLE + 0x55 * 12))            # lea eax,[esi+entry 0x55]
    c.emit(b"\xB9", struct.pack("<I", HANDLER), b"\x33\xD2")             # mov ecx,handler; xor edx,edx
    c.emit(b"\x89\x08", b"\x89\x50\x04")                                # mov [eax],ecx; mov [eax+4],edx
    c.emit(b"\xBF", struct.pack("<I", DEFAULT))                          # mov edi,default
    c.emit(b"\x89\xBE", struct.pack("<I", TABLE + 0x10 * 12))            # table[0x10] = default, ignored
    c.emit(b"\xC7\x86", struct.pack("<II", TABLE + 0x60 * 12, HANDLER))  # past the pinned slots, ignored
    c.emit(b"\xC3")
    h = Asm(SWITCH_HANDLER)
    h.emit(b"\x83\xF8\x01").emit(b"\x77\x07")                           # cmp eax,1; ja past the jump
    h.emit(b"\xFF\x24\x85", struct.pack("<I", SWITCH_TABLE))            # jmp [eax*4+table]
    h.call(THROW)                                                       # default: throws, and never returns
    h.emit(b"\x6A\x07", b"\x8B\xCE").call(FETCH).emit(b"\xC3")          # the next function's bytes: fetch(7)
    cases = []
    for operand in (1, 2):
        cases.append(h.here())
        h.emit(b"\x6A", bytes([operand]), b"\x8B\xCE").call(FETCH).emit(b"\xC3")
    n = Asm(INLINE_HANDLER)
    n.emit(b"\x8B\x46\x10", b"\x83\xC0\x18")                            # mov eax,[esi+0x10]; add eax,3*8
    n.emit(b"\xA3", struct.pack("<I", FETCH_STATIC), b"\xC3")           # the accessor's static = its operand
    for asm in (c, h, n, Asm(THROW).emit(b"\xC3"), Asm(SWITCH_TABLE).emit(struct.pack("<II", *cases))):
        image[asm.va - BASE:asm.va - BASE + len(asm.code)] = asm.code
    facts = A.EngineFacts(MEMBER_CONSTRUCTOR, TABLE, FACTS.accessors, table_stride=12, table_slots=0x60,
                          default_handler=DEFAULT, no_return=(THROW,), switches=True,
                          inline_statics={FETCH_STATIC: FETCH})
    older = A.Image(bytes(image), facts.jumps, facts.no_return, facts.switches)
    check(A.dispatch_table(older, facts) == {0x55: HANDLER}, "member pointers stored through registers are read, the default and a store past the table are not")
    found = A.accesses(older, facts.accessors, SWITCH_HANDLER, facts=facts)
    check(sorted(r["arg"] for r in found) == [1, 2], "a switch's cases are read, and nothing past a throw")
    found = A.accesses(A.Image(bytes(image)), facts.accessors, SWITCH_HANDLER)
    check(sorted(r["arg"] for r in found) == [7], "an engine without those pins reads as before")
    found = A.accesses(older, facts.accessors, INLINE_HANDLER, facts=facts)
    check([(r["access"], r["arg"]) for r in found] == [("read", 3)], "an accessor's inlined copy names its operand")


# --------------------------------------------------------------------------- registry folding/apply
def test_contracts_reject_out_of_range():
    by_arg, unresolved = A.contracts([{"arg": 4, "access": "read"}, {"arg": None, "access": "write"},
                                      {"arg": 1, "access": "write"}, {"arg": 1, "access": "read"}], 3)
    check(by_arg == {1: ["read", "write"]}, "kinds sort in vocabulary order")
    check(len(unresolved) == 2, "indices outside argc and unknown indices stay unresolved")


REGISTRY = """[[opcode]]
op = 0x55
label = "mov"
argc = 2

[opcode.semantics]
name = "mov"

[[opcode.semantics.args]]
i = 1
role = "dst"
observed_types = ["l-int"]
access = ["stale"]

[[opcode]]
op = 0x22e
label = "rot"
argc = 2

[opcode.semantics]
name = "rot"
"""

PLAN = {
    0x55: {1: {"SYS4422": ["write"], "SYS4433": ["write"]},
           2: {"SYS4422": ["read"], "SYS4433": ["read"]}},
    0x22e: {1: {"SYS4422": ["read"], "SYS4433": ["read"]},
            2: {"SYS4422": ["read"], "SYS4433": ["read-float"]}},
}


def test_apply_to_registry():
    out = A.apply_to_registry(REGISTRY, PLAN, {0x55: {2: {0x0, 0x9}}, 0x22e: {1: {0x0}, 2: {0x9}}})
    check('access = ["stale"]' not in out, "owned access lines are replaced")
    check('observed_types = ["l-int"]\naccess = ["write"]\n' in out, "existing entry gains its contract")
    check('i = 2\nrole = ""\nobserved_types = ["imm", "l-int"]\naccess = ["read"]' in out,
          "a missing operand entry is appended with census types")
    check('access_by_abi = { SYS4422 = ["read"], SYS4433 = ["read-float"] }' in out,
          "revision-specific contracts use access_by_abi")
    check(out.index("op = 0x55") < out.index('observed_types = ["imm", "l-int"]') < out.index("op = 0x22e"),
          "appended entries stay inside their opcode record")
    check(A.apply_to_registry(out, PLAN, {}) == out, "apply is idempotent")
    import tomllib
    data = tomllib.loads(out)
    check([len(o["semantics"]["args"]) for o in data["opcode"]] == [2, 2], "result is valid TOML")


def test_apply_keeps_the_lines_it_does_not_own_in_place():
    registry = REGISTRY.replace('access = ["stale"]\n',
                                'access = ["stale"]\nunchecked_index = { table = "surface", count = 1000 }\n')
    out = A.apply_to_registry(registry, PLAN, {})
    check('access = ["write"]\nunchecked_index = { table = "surface", count = 1000 }\n' in out,
          "a contract takes its old line's place, above a line after it")
    check(A.apply_to_registry(out, PLAN, {}) == out, "apply is idempotent there too")
    unobserved = registry.replace("op = 0x55\n", "op = 0x56\n")
    check(A.apply_to_registry(unobserved, PLAN, {}).startswith(unobserved.split("[[opcode]]\nop = 0x22e")[0]),
          "an opcode the plan does not cover keeps its access line")


def test_an_emptied_handler_ignores_its_operands_in_its_build_only():
    from types import SimpleNamespace as NS
    model = NS(opcodes={0x2F8: NS(observed_by={"older", "newer"}, argc=2)},
               observations={"older": NS(engine_abi_id="SYS4472"), "newer": NS(engine_abi_id="SYS4482")})
    read_both = {"args": {"1": ["read"], "2": ["read"]}, "calls": [{"arg": 1}], "unresolved_calls": []}
    empty = {"args": {}, "calls": [], "unresolved_calls": []}
    reports = {"older": {"opcodes": {"0x2f8": read_both}}, "newer": {"opcodes": {"0x2f8": empty}}}
    saved = dict(A.EMPTY_HANDLERS)
    try:
        A.EMPTY_HANDLERS.clear()
        A.EMPTY_HANDLERS[("newer", 0x2F8)] = "0x458980"
        plan = A.registry_contracts(model, reports)
        check(plan[0x2F8][1] == {"SYS4472": ["read"], "SYS4482": ["ignored"]},
              "an emptied handler's operands are ignored in its build's ABI and read in the other")
        reports["newer"]["opcodes"]["0x2f8"] = {"args": {}, "calls": [{"arg": 1}], "unresolved_calls": []}
        try:
            A.registry_contracts(model, reports)
            check(False, "a handler named empty that calls an accessor stops the report")
        except SystemExit:
            check(True, "a handler named empty that calls an accessor stops the report")
        A.EMPTY_HANDLERS.clear()
        reports["newer"]["opcodes"]["0x2f8"] = empty
        try:
            A.registry_contracts(model, reports)
            check(False, "without the entry the empty handler is a gap")
        except SystemExit:
            check(True, "without the entry the empty handler is a gap")
    finally:
        A.EMPTY_HANDLERS.clear()
        A.EMPTY_HANDLERS.update(saved)


def test_a_build_states_no_contract_for_an_empty_handler_its_scripts_never_reach():
    from types import SimpleNamespace as NS
    model = NS(opcodes={0x0B: NS(observed_by={"older"}, argc=1), 0x26: NS(observed_by={"older"}, argc=2)},
               observations={"older": NS(engine_abi_id="SYS3087"), "newer": NS(engine_abi_id="SYS4482")})
    empty = {"args": {}, "calls": [], "unresolved_calls": []}
    first = {"args": {"1": ["read"]}, "calls": [{"arg": 1}], "unresolved_calls": []}
    both = {"args": {"1": ["read"], "2": ["read"]}, "calls": [{"arg": 1}], "unresolved_calls": []}
    reports = {"older": {"opcodes": {"0xb": first, "0x26": both}},
               "newer": {"opcodes": {"0xb": empty, "0x26": both}}}
    check(A.registry_contracts(model, reports)[0x0B] == {1: {"SYS3087": ["read"]}},
          "an emptied handler no script of its build uses states no contract")
    reports["newer"]["opcodes"]["0xb"] = {"args": {}, "calls": [], "unresolved_calls": ["0x1"]}
    try:
        A.registry_contracts(model, reports)
        check(False, "a handler with a call the walk could not place is still a gap")
    except SystemExit:
        check(True, "a handler with a call the walk could not place is still a gap")
    reports["newer"]["opcodes"]["0xb"] = empty
    reports["newer"]["opcodes"]["0x26"] = first
    saved = dict(A.SHORTER_INSTRUCTIONS)
    try:
        A.SHORTER_INSTRUCTIONS.clear()
        A.SHORTER_INSTRUCTIONS[("newer", 0x26)] = (1, "0x409400")
        check(A.registry_contracts(model, reports)[0x26]
              == {1: {"SYS3087": ["read"], "SYS4482": ["read"]}, 2: {"SYS3087": ["read"]}},
              "a build whose instruction is shorter states only the operands it has")
        model.opcodes[0x26].observed_by.add("newer")
        try:
            A.registry_contracts(model, reports)
            check(False, "a shorter instruction the build's scripts use is refused")
        except SystemExit:
            check(True, "a shorter instruction the build's scripts use is refused")
    finally:
        A.SHORTER_INSTRUCTIONS.clear()
        A.SHORTER_INSTRUCTIONS.update(saved)


def main():
    test_synthetic_x86()
    test_packer_stub_junk_byte()
    test_incremental_link_jumps()
    test_an_older_compilers_engine()
    test_contracts_reject_out_of_range()
    test_apply_to_registry()
    test_apply_keeps_the_lines_it_does_not_own_in_place()
    test_an_emptied_handler_ignores_its_operands_in_its_build_only()
    test_a_build_states_no_contract_for_an_empty_handler_its_scripts_never_reach()
    print("FAILURES:", len(FAILS))
    return 1 if FAILS else 0


if __name__ == "__main__":
    sys.exit(main())
