package org.openmaid.saf;

import android.app.Activity;
import android.content.ContentResolver;
import android.content.Context;
import android.content.Intent;
import android.content.UriPermission;
import android.content.res.AssetFileDescriptor;
import android.database.Cursor;
import android.net.Uri;
import android.os.CancellationSignal;
import android.os.OperationCanceledException;
import android.os.StatFs;
import android.os.SystemClock;
import android.provider.DocumentsContract;
import android.system.ErrnoException;
import android.system.OsConstants;

import org.godotengine.godot.Godot;
import org.godotengine.godot.plugin.GodotPlugin;
import org.godotengine.godot.plugin.SignalInfo;
import org.godotengine.godot.plugin.UsedByGodot;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import android.system.Os;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Locale;
import java.util.Set;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

import static android.provider.DocumentsContract.Document.*;

public final class OmeSafPlugin extends GodotPlugin {
    private static final int TREE_PICKER = 0x5341;
    private static final int EXPORT_PICKER = 0x5342;
    private static final int IMPORT_PICKER = 0x5343;
    private static final int BUFFER_BYTES = 256 * 1024;
    private static final long RESERVE_BYTES = 16L * 1024 * 1024;
    private static final int MAX_DOCUMENTS = 50_000;
    private static final int MAX_DEPTH = 64;
    private static final long MAX_ARCHIVE_BYTES = 1024L * 1024 * 1024;
    private static final String[] COLUMNS = {
        COLUMN_DOCUMENT_ID, COLUMN_DISPLAY_NAME, COLUMN_MIME_TYPE, COLUMN_SIZE, COLUMN_FLAGS
    };

    private final ExecutorService worker = Executors.newSingleThreadExecutor();
    private final Object gate = new Object();
    private Operation active;
    private boolean destroyed;
    private static volatile boolean chineseUi;

    public OmeSafPlugin(Godot godot) { super(godot); }

    @Override public String getPluginName() { return "OmeSaf"; }

    @Override public Set<SignalInfo> getPluginSignals() {
        Set<SignalInfo> signals = new HashSet<>();
        signals.add(new SignalInfo("saf_tree_selected", String.class, String.class));
        signals.add(new SignalInfo("saf_progress", String.class, String.class, String.class, String.class));
        signals.add(new SignalInfo("saf_completed", String.class, String.class));
        signals.add(new SignalInfo("saf_failed", String.class, String.class, String.class));
        signals.add(new SignalInfo("saf_cancelled", String.class));
        return signals;
    }

    @UsedByGodot public void setChineseUi(boolean chinese) { chineseUi = chinese; }

    private static String text(String english, String chinese) { return chineseUi ? chinese : english; }

    @UsedByGodot public String getExternalFilesDirectory() {
        Context context = getContext();
        File external = context == null ? null : context.getExternalFilesDir(null);
        return external == null ? "" : external.getAbsolutePath();
    }

    @UsedByGodot public String getAvailableStorageBytes(String path) {
        try {
            File external = externalRoot();
            File ancestor = new File(path).getCanonicalFile();
            if (!ancestor.equals(external) && !inside(ancestor, external)) return "-1";
            while (!ancestor.exists()) ancestor = ancestor.getParentFile();
            return Long.toString(available(ancestor));
        } catch (IOException | RuntimeException error) {
            return "-1";
        }
    }

    @UsedByGodot public boolean openGameDirectoryPicker() {
        Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT_TREE)
            .addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION
                    | Intent.FLAG_GRANT_PERSISTABLE_URI_PERMISSION
                    | Intent.FLAG_GRANT_PREFIX_URI_PERMISSION);
        return launchPicker(TREE_PICKER, "tree", null, intent);
    }

    @UsedByGodot public boolean startCopyTreeToDir(String treeUri, String destStagingDir) {
        Operation op = begin(0, "copy", destStagingDir);
        if (op == null) return false;
        enqueue(op, () -> copyTree(op, Uri.parse(treeUri)));
        return true;
    }

    @UsedByGodot public boolean exportArchiveFile(String sourceArchivePath, String suggestedName) {
        Intent intent = new Intent(Intent.ACTION_CREATE_DOCUMENT)
            .addCategory(Intent.CATEGORY_OPENABLE)
            .setType("application/zip")
            .putExtra(Intent.EXTRA_TITLE, suggestedName)
            .addFlags(Intent.FLAG_GRANT_WRITE_URI_PERMISSION);
        return launchPicker(EXPORT_PICKER, "export", sourceArchivePath, intent);
    }

    @UsedByGodot public boolean importArchiveFile(String destinationArchivePath) {
        Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT)
            .addCategory(Intent.CATEGORY_OPENABLE)
            .setType("*/*")
            .addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        return launchPicker(IMPORT_PICKER, "import", destinationArchivePath, intent);
    }

    @UsedByGodot public boolean releaseGameDirectoryPermission(String treeUri) {
        synchronized (gate) {
            if (active != null || destroyed) return false;
            try {
                resolver().releasePersistableUriPermission(Uri.parse(treeUri), Intent.FLAG_GRANT_READ_URI_PERMISSION);
                return true;
            } catch (IOException | RuntimeException error) {
                return false;
            }
        }
    }

    @UsedByGodot public boolean cancelOperation() {
        Operation op;
        synchronized (gate) {
            op = active;
            if (op == null || op.committed || op.cancelled) return false;
            op.cancelled = true;
        }
        // A provider can take time to respond to cancellation. Keep the render thread free.
        new Thread(op.signal::cancel, "ome-saf-cancel").start();
        return true;
    }

    private boolean launchPicker(int code, String kind, String path, Intent intent) {
        Operation op = begin(code, kind, path);
        if (op == null) return false;
        Activity activity = getActivity();
        if (activity == null) {
            fail(op, new IOException(text("Android activity unavailable.", "Android 界面不可用。")));
            return true;
        }
        activity.runOnUiThread(() -> {
            try {
                checkCancelled(op);
                activity.startActivityForResult(intent, code);
            } catch (RuntimeException error) {
                fail(op, error);
            }
        });
        return true;
    }

    @Override public void onMainActivityResult(int requestCode, int resultCode, Intent data) {
        Operation op;
        synchronized (gate) {
            op = active;
            if (op == null || op.requestCode != requestCode || op.pickerReturned) return;
            op.pickerReturned = true;
        }
        if (resultCode != Activity.RESULT_OK || data == null || data.getData() == null) {
            finish(op, "saf_cancelled", op.kind);
            return;
        }
        Uri uri = data.getData();
        enqueue(op, () -> {
            if (!ContentResolver.SCHEME_CONTENT.equals(uri.getScheme()))
                throw new SecurityException(text("The picker returned an invalid content URI.", "系统文件选择器返回了无效地址。"));
            if (requestCode == TREE_PICKER) {
                checkCancelled(op);
                ContentResolver resolver = resolver();
                if (!DocumentsContract.isTreeUri(uri)
                    || (data.getFlags() & Intent.FLAG_GRANT_READ_URI_PERMISSION) == 0)
                    throw new SecurityException(text("No readable tree grant.", "没有目录读取授权。"));
                boolean alreadyPersisted = hasReadGrant(resolver, uri);
                resolver.takePersistableUriPermission(uri, Intent.FLAG_GRANT_READ_URI_PERMISSION);
                try {
                    markCommitted(op);
                } catch (OperationCanceledException error) {
                    if (!alreadyPersisted) releaseGrant(resolver, uri);
                    throw error;
                }
                finish(op, "saf_tree_selected", uri.toString(), DocumentsContract.getTreeDocumentId(uri));
            } else if (requestCode == IMPORT_PICKER) {
                receiveArchive(op, uri);
            } else {
                sendArchive(op, uri);
            }
        });
    }

    @Override public void onMainDestroy() {
        synchronized (gate) { destroyed = true; }
        cancelOperation();
        worker.shutdown();
    }

    private Operation begin(int requestCode, String kind, String path) {
        synchronized (gate) {
            if (destroyed || active != null) return null;
            active = new Operation(requestCode, kind, path);
            return active;
        }
    }

    private void enqueue(Operation op, Work work) {
        try {
            worker.execute(() -> {
                try { work.run(); }
                catch (IOException | RuntimeException error) { fail(op, error); }
            });
        } catch (RuntimeException error) {
            fail(op, error);
        }
    }

    private void fail(Operation op, Exception error) {
        if ((op.cancelled || error instanceof OperationCanceledException) && error.getSuppressed().length == 0) {
            finish(op, "saf_cancelled", op.kind);
            return;
        }
        String code = error instanceof SecurityException ? "permission_revoked"
            : error instanceof NoSpace || isNoSpace(error) ? "no_space"
            : error instanceof OperationCanceledException ? "cleanup_failed" : "io_error";
        String detail = error.getMessage() == null ? error.toString() : error.getMessage();
        for (Throwable cleanup : error.getSuppressed()) detail += " " + cleanup.getMessage();
        finish(op, "saf_failed", op.kind, code, detail);
    }

    private void finish(Operation op, String signal, Object... args) {
        synchronized (gate) {
            if (active != op) return;
            active = null;
            if (destroyed) return;
        }
        emitSignal(signal, args);
    }

    private void markCommitted(Operation op) {
        synchronized (gate) {
            checkCancelled(op);
            op.committed = true;
        }
    }

    private static void checkCancelled(Operation op) {
        if (op.cancelled) throw new OperationCanceledException();
    }

    private void progress(Operation op, String phase, long bytes, long total, boolean force) {
        long now = SystemClock.elapsedRealtime();
        if (!force && now - op.lastProgress < 120) return;
        op.lastProgress = now;
        emitSignal("saf_progress", op.kind, phase, Long.toString(bytes), Long.toString(total));
    }

    private void copyTree(Operation op, Uri uri) throws IOException {
        ContentResolver resolver = resolver();
        if (!ContentResolver.SCHEME_CONTENT.equals(uri.getScheme())
            || !DocumentsContract.isTreeUri(uri) || !hasReadGrant(resolver, uri))
            throw new SecurityException(text("The directory grant was revoked. Select the directory again.", "目录授权已失效，请重新选择。"));
        File target = checkedStagingPath(op.path, "games/.incoming", "[a-f0-9]{32}");
        progress(op, "checking", 0, -1, true);
        Tree tree = new Tree();
        String rootId = DocumentsContract.getTreeDocumentId(uri);
        tree.ids.add(rootId);
        listTree(op, resolver, uri, rootId, "", 1, tree);
        long total = tree.unknownSize ? -1 : tree.knownBytes;
        requireSpace(target.getParentFile(), tree.knownBytes);

        checkCancelled(op);
        if (!target.mkdir()) throw new IOException(text("Cannot create staging directory.", "无法创建暂存目录。"));
        try {
            File external = target.getParentFile();
            byte[] buffer = new byte[BUFFER_BYTES];
            long done = 0;
            progress(op, "copying", done, total, true);
            for (Entry entry : tree.entries) {
                checkCancelled(op);
                File output = new File(target, entry.relativePath);
                if (entry.directory) {
                    if (!output.mkdir()) throw new IOException(text("Cannot create ", "无法创建 ") + entry.relativePath);
                    continue;
                }
                Uri document = DocumentsContract.buildDocumentUriUsingTree(uri, entry.documentId);
                try (AssetFileDescriptor fd = openRead(resolver, document, op);
                     InputStream input = fd.createInputStream();
                     FileOutputStream out = new FileOutputStream(output)) {
                    long fileBytes = transfer(op, input, out, buffer, external, done, total, Long.MAX_VALUE);
                    if (entry.size >= 0 && fileBytes != entry.size)
                        throw new IOException(text("Source size changed while reading ", "读取期间源文件大小发生变化：") + entry.relativePath);
                    out.getFD().sync();
                    done = Math.addExact(done, fileBytes);
                }
            }
            progress(op, "copying", done, total, true);
            markCommitted(op);
        } catch (IOException | RuntimeException error) {
            cleanLocal(target, error);
            throw error;
        }
        finish(op, "saf_completed", op.kind, target.getAbsolutePath());
    }

    private static void listTree(Operation op, ContentResolver resolver, Uri treeUri, String parentId,
                                 String prefix, int depth, Tree tree) throws IOException {
        if (depth > MAX_DEPTH) throw new IOException(text("The selected directory is too deeply nested.", "所选目录层级过深。"));
        Uri children = DocumentsContract.buildChildDocumentsUriUsingTree(treeUri, parentId);
        List<Entry> directories = new ArrayList<>();
        Set<String> names = new HashSet<>();
        checkCancelled(op);
        try (Cursor rows = resolver.query(children, COLUMNS, null, null, null, op.signal)) {
            if (rows == null) throw new IOException(text("The document provider did not list the selected directory.", "文件提供方未能列出所选目录。"));
            while (rows.moveToNext()) {
                checkCancelled(op);
                String id = rows.getString(0);
                String name = rows.getString(1);
                if (!validName(name) || !names.add(name.toLowerCase(Locale.ROOT)))
                    throw new IOException(text("Invalid or ambiguous document name: ", "文件名无效或重复：") + name);
                if (id == null || !tree.ids.add(id) || tree.ids.size() > MAX_DOCUMENTS + 1)
                    throw new IOException(text("Duplicate document ID or too many documents.", "文件 ID 重复或文件过多。"));
                boolean directory = MIME_TYPE_DIR.equals(rows.getString(2));
                if (!directory && (rows.getInt(4) & FLAG_VIRTUAL_DOCUMENT) != 0)
                    throw new IOException(text("Virtual document cannot be copied: ", "无法复制虚拟文件：") + name);
                long size = directory || rows.isNull(3) ? -1 : rows.getLong(3);
                String relative = prefix + name;
                Entry entry = new Entry(id, relative, directory, size);
                tree.entries.add(entry);
                if (directory) directories.add(entry);
                else if (size < 0) tree.unknownSize = true;
                else tree.knownBytes = Math.addExact(tree.knownBytes, size);
            }
        }
        for (Entry entry : directories)
            listTree(op, resolver, treeUri, entry.documentId, entry.relativePath + "/", depth + 1, tree);
    }

    private void receiveArchive(Operation op, Uri uri) throws IOException {
        checkCancelled(op);
        ContentResolver resolver = resolver();
        File target = checkedStagingPath(op.path, ".saf-archives", "[a-f0-9]{32}\\.zip");
        File parent = target.getParentFile();
        File partial = new File(parent, target.getName() + ".part");
        progress(op, "checking", 0, -1, true);
        boolean created = false;
        try {
            long total;
            long bytes;
            try (AssetFileDescriptor fd = openRead(resolver, uri, op)) {
                total = fd.getLength();
                if (total > MAX_ARCHIVE_BYTES) throw new IOException(text("The backup archive exceeds 1 GiB.", "存档 ZIP 超过 1 GiB。"));
                requireSpace(parent, Math.max(total, 0));
                if (!partial.createNewFile()) throw new IOException(text("Archive staging file already exists.", "存档暂存文件已存在。"));
                created = true;
                try (InputStream input = fd.createInputStream();
                     FileOutputStream output = new FileOutputStream(partial)) {
                    bytes = transfer(op, input, output, new byte[BUFFER_BYTES], parent, 0, total, MAX_ARCHIVE_BYTES);
                    if (total >= 0 && bytes != total) throw new IOException(text("Backup size changed while reading.", "读取期间存档 ZIP 大小发生变化。"));
                    output.getFD().sync();
                }
            }
            synchronized (gate) {
                checkCancelled(op);
                if (target.exists() || !partial.renameTo(target)) throw new IOException(text("Cannot publish staged archive.", "无法完成存档 ZIP 的暂存。"));
                op.committed = true;
            }
            progress(op, "copying", bytes, total, true);
        } catch (IOException | RuntimeException error) {
            if (created) cleanLocal(partial, error);
            throw error;
        }
        finish(op, "saf_completed", op.kind, target.getAbsolutePath());
    }

    private void sendArchive(Operation op, Uri uri) throws IOException {
        ContentResolver resolver = resolver();
        try {
            checkCancelled(op);
            File source = archiveSource(op.path);
            long total = source.length();
            if (total > MAX_ARCHIVE_BYTES) throw new IOException(text("The backup archive exceeds 1 GiB.", "存档 ZIP 超过 1 GiB。"));
            long bytes;
            try (InputStream input = new FileInputStream(source);
                 AssetFileDescriptor fd = resolver.openAssetFileDescriptor(uri, "wt", op.signal)) {
                if (fd == null) throw new IOException(text("The provider refused the destination.", "文件提供方拒绝写入目标位置。"));
                try (OutputStream output = fd.createOutputStream()) {
                    bytes = transfer(op, input, output, new byte[BUFFER_BYTES], null, 0, total, MAX_ARCHIVE_BYTES);
                    if (bytes != total) throw new IOException(text("Backup size changed while writing.", "写入期间存档 ZIP 大小发生变化。"));
                    output.flush();
                }
            }
            progress(op, "copying", bytes, total, true);
            markCommitted(op);
        } catch (IOException | RuntimeException error) {
            try {
                if (!DocumentsContract.deleteDocument(resolver, uri))
                    throw new IOException(text("The provider refused to remove the unfinished export.", "文件提供方拒绝删除未完成的导出文件。"));
            } catch (IOException | RuntimeException cleanup) {
                error.addSuppressed(new IOException(text("Check the destination for an unfinished export.", "请检查目标位置是否留有未完成的导出文件。"), cleanup));
            }
            throw error;
        }
        finish(op, "saf_completed", op.kind, uri.toString());
    }

    private long transfer(Operation op, InputStream in, OutputStream out, byte[] buffer,
                          File localVolume, long done, long total, long limit) throws IOException {
        long copied = 0;
        progress(op, "copying", done, total, false);
        for (;;) {
            checkCancelled(op);
            int count = in.read(buffer);
            checkCancelled(op);
            if (count < 0) break;
            if (count > limit - copied) throw new IOException(text("The backup archive exceeds 1 GiB.", "存档 ZIP 超过 1 GiB。"));
            if (localVolume != null) requireSpace(localVolume, count);
            out.write(buffer, 0, count);
            copied = Math.addExact(copied, count);
            progress(op, "copying", Math.addExact(done, copied), total, false);
        }
        return copied;
    }

    private static AssetFileDescriptor openRead(ContentResolver resolver, Uri uri, Operation op) throws IOException {
        AssetFileDescriptor fd = resolver.openAssetFileDescriptor(uri, "r", op.signal);
        if (fd == null) throw new IOException(text("The provider refused to open the document.", "文件提供方拒绝打开文件。"));
        return fd;
    }

    private ContentResolver resolver() throws IOException {
        Context context = getContext();
        if (context == null) throw new IOException(text("Android context unavailable.", "Android 上下文不可用。"));
        return context.getContentResolver();
    }

    private File externalRoot() throws IOException {
        String path = getExternalFilesDirectory();
        if (path.isEmpty()) throw new IOException(text("App-specific external storage unavailable.", "应用专属外部存储不可用。"));
        return new File(path).getCanonicalFile();
    }

    private File checkedStagingPath(String path, String scope, String namePattern) throws IOException {
        File external = externalRoot();
        File parent = new File(external, scope).getCanonicalFile();
        File target = validateChildPath(path, parent, external, namePattern);
        if (target.exists()) throw new IOException(text("Staging path already exists.", "暂存路径已存在。"));
        if (!parent.isDirectory() && !parent.mkdirs()) throw new IOException(text("Cannot create staging parent.", "无法创建暂存上级目录。"));
        return target;
    }

    private File archiveSource(String path) throws IOException {
        File external = externalRoot();
        File parent = new File(external, ".saf-archives").getCanonicalFile();
        File source = validateChildPath(path, parent, external, "[a-f0-9]{32}\\.zip");
        if (!source.isFile()) throw new IOException(text("The staged ZIP does not exist.", "暂存的 ZIP 不存在。"));
        return source;
    }

    private static File validateChildPath(String path, File parent, File external, String namePattern)
        throws IOException {
        File raw = new File(path);
        File canonical = raw.getCanonicalFile();
        if (!raw.isAbsolute() || !inside(parent, external) || !parent.equals(canonical.getParentFile())
            || !raw.getName().matches(namePattern) || !raw.getName().equals(canonical.getName()))
            throw new IOException(text("Path outside the app staging area.", "路径不在应用暂存区内。"));
        return canonical;
    }

    private static boolean inside(File child, File parent) {
        return child.getPath().startsWith(parent.getPath() + File.separator);
    }

    private static boolean validName(String name) {
        return name != null && !name.isEmpty() && !name.equals(".") && !name.equals("..")
            && name.indexOf('/') < 0 && name.indexOf('\\') < 0 && name.indexOf(0) < 0;
    }

    private static boolean hasReadGrant(ContentResolver resolver, Uri uri) {
        for (UriPermission grant : resolver.getPersistedUriPermissions())
            if (grant.isReadPermission() && grant.getUri().equals(uri)) return true;
        return false;
    }

    private static void releaseGrant(ContentResolver resolver, Uri uri) {
        try { resolver.releasePersistableUriPermission(uri, Intent.FLAG_GRANT_READ_URI_PERMISSION); }
        catch (RuntimeException ignored) { }
    }

    private static long available(File path) { return new StatFs(path.getPath()).getAvailableBytes(); }

    private static void requireSpace(File path, long needed) throws NoSpace {
        if (available(path) - RESERVE_BYTES < needed) throw new NoSpace();
    }

    private static boolean isNoSpace(Throwable error) {
        for (Throwable cause = error; cause != null; cause = cause.getCause()) {
            if (cause instanceof ErrnoException && ((ErrnoException) cause).errno == OsConstants.ENOSPC)
                return true;
            if (cause.getMessage() != null && cause.getMessage().contains("ENOSPC")) return true;
        }
        return false;
    }

    private static void cleanLocal(File target, Exception original) {
        try { deleteTree(target); }
        catch (IOException | RuntimeException cleanup) {
            original.addSuppressed(new IOException(text("Staging cleanup failed: ", "暂存清理失败：") + target.getName(), cleanup));
        }
    }

    private static void deleteTree(File file) throws IOException {
        int mode;
        try { mode = Os.lstat(file.getPath()).st_mode; }
        catch (ErrnoException error) {
            if (error.errno == OsConstants.ENOENT) return;
            throw new IOException(error);
        }
        if (OsConstants.S_ISDIR(mode)) {
            File[] children = file.listFiles();
            if (children == null) throw new IOException(text("Cannot list staging path.", "无法列出暂存目录。"));
            for (File child : children) deleteTree(child);
        }
        if (!file.delete() && file.exists()) throw new IOException(text("Cannot delete ", "无法删除 ") + file.getName());
    }

    private interface Work { void run() throws IOException; }

    private static final class NoSpace extends IOException {
        NoSpace() { super(text("Not enough free space (16 MiB reserved).", "可用空间不足（需预留 16 MiB）。")); }
    }

    private static final class Operation {
        final int requestCode;
        final String kind;
        final String path;
        final CancellationSignal signal = new CancellationSignal();
        boolean pickerReturned;
        volatile boolean cancelled;
        boolean committed;
        long lastProgress;

        Operation(int requestCode, String kind, String path) {
            this.requestCode = requestCode;
            this.kind = kind;
            this.path = path;
        }
    }

    private static final class Tree {
        final List<Entry> entries = new ArrayList<>();
        final Set<String> ids = new HashSet<>();
        long knownBytes;
        boolean unknownSize;
    }

    private static final class Entry {
        final String documentId;
        final String relativePath;
        final boolean directory;
        final long size;

        Entry(String documentId, String relativePath, boolean directory, long size) {
            this.documentId = documentId;
            this.relativePath = relativePath;
            this.directory = directory;
            this.size = size;
        }
    }
}
