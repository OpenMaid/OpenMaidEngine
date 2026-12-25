#!/usr/bin/env bash
# Run on Linux/WSL with the NDK r29 Linux package. Optional arguments select an ABI.
# OME_MOVIE_NATIVE_DIR, ANDROID_NDK_ROOT, OME_ANDROID_OUTPUT and JOBS can be overridden.
set -euo pipefail
export LC_ALL=C

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd -P)"
default_native="$script_dir/../../../native/ome_movie_ffmpeg"
native="$(cd -- "${OME_MOVIE_NATIVE_DIR:-$default_native}" && pwd -P)"
output="${OME_ANDROID_OUTPUT:-${TMPDIR:-/tmp}/ome_movie_ffmpeg-android}"
ndk="${ANDROID_NDK_ROOT:-$output/work/android-ndk-r29}"
if [[ "$output" == "$native" || "$output" == "$native/"* ]]; then
    echo 'Use an output directory outside the native source directory.' >&2
    exit 2
fi
mkdir -p -- "$output/work" "$output/logs"
output="$(cd -- "$output" && pwd -P)"
if [[ -z "${ANDROID_NDK_ROOT:-}" && ! -f "$ndk/source.properties" ]]; then
    ndk_archive="$output/work/android-ndk-r29-linux.zip"
    ndk_sha=87e2bb7e9be5d6a1c6cdf5ec40dd4e0c6d07c30b
    if [[ ! -f "$ndk_archive" ]]; then
        curl --fail --location --connect-timeout 20 --max-time 900 --retry 3 \
            --output "$ndk_archive.partial" \
            https://dl.google.com/android/repository/android-ndk-r29-linux.zip
        printf '%s  %s\n' "$ndk_sha" "$ndk_archive.partial" | sha1sum -c -
        mv -- "$ndk_archive.partial" "$ndk_archive"
    fi
    printf '%s  %s\n' "$ndk_sha" "$ndk_archive" | sha1sum -c -
    unzip -oq "$ndk_archive" -d "$output/work"
fi

tools="$ndk/toolchains/llvm/prebuilt/linux-x86_64/bin"
api=24
if [[ ! -x "$tools/llvm-readelf" ]] || ! grep -Eq '^Pkg.Revision = 29\.0\.14206865[[:space:]]*$' "$ndk/source.properties"; then
    echo "Set ANDROID_NDK_ROOT to Linux NDK r29 (29.0.14206865); tried $ndk" >&2
    exit 2
fi

for command in curl make nasm python3 sha256sum tar; do
    command -v "$command" >/dev/null || { echo "Missing command: $command" >&2; exit 2; }
done

case "${1:-all}" in
    all) abis=(x86_64 arm64-v8a) ;;
    x86_64 | arm64-v8a) abis=("$1") ;;
    *) echo "Usage: $0 [all|x86_64|arm64-v8a]" >&2; exit 2 ;;
esac

manifest="$native/ffmpeg-source.json"
manifest_value() {
    python3 -c 'import json, sys; print(json.load(open(sys.argv[1], encoding="utf-8"))[sys.argv[2]])' \
        "$manifest" "$1"
}
version="$(manifest_value version)"
source_name="$(manifest_value archive)"
source_sha="$(manifest_value sha256)"
source_size="$(manifest_value size)"
source_url="$(manifest_value url)"
archive="$output/work/$source_name"
if [[ ! -f "$archive" ]]; then
    curl --fail --location --connect-timeout 20 --max-time 180 --retry 3 --output "$archive.partial" "$source_url"
    printf '%s  %s\n' "$source_sha" "$archive.partial" | sha256sum -c -
    mv -- "$archive.partial" "$archive"
fi
if [[ "$(stat -c '%s' -- "$archive")" != "$source_size" ]]; then
    echo "Source archive size differs from $source_size bytes." >&2
    exit 1
fi
printf '%s  %s\n' "$source_sha" "$archive" | sha256sum -c -

# Preserve the desktop manifest feature set, then add Android's MPEG-2, PCM and WMA coverage.
common_flag_list="$(python3 - "$manifest" <<'PY'
import json
import sys

with open(sys.argv[1], encoding="utf-8") as manifest:
    for flag in json.load(manifest)["configure_flags"]:
        if flag not in {"--disable-static", "--enable-shared"}:
            print(flag)
PY
)"
mapfile -t common_flags <<< "$common_flag_list"
extra_decoders=(
    mpeg2video wmav1 wmapro wmalossless
    pcm_dvd pcm_u8 pcm_s8 pcm_s16le pcm_s16be pcm_s24le pcm_s24be
    pcm_s32le pcm_s32be pcm_f32le pcm_f64le pcm_alaw pcm_mulaw
)
decoder_list="$(IFS=,; printf '%s' "${extra_decoders[*]}")"
jobs="${JOBS:-$(nproc)}"

build_abi() (
    set -euo pipefail
    local abi="$1" arch triple output_name machine
    case "$abi" in
        x86_64) arch=x86_64; triple=x86_64-linux-android; output_name=android-x64; machine='Advanced Micro Devices X86-64' ;;
        arm64-v8a) arch=aarch64; triple=aarch64-linux-android; output_name=android-arm64; machine=AArch64 ;;
    esac

    local compiler="$tools/$triple$api-clang"
    local dest="$output/$output_name"
    local log="$output/logs/$output_name-build.log"
    local report="$output/logs/$output_name-elf.log"
    local work
    work="$(mktemp -d -- "$output/work/$output_name.XXXXXXXX")"
    # Check the canonical target before cleaning up this invocation's temporary tree.
    [[ "$(realpath -- "$work")" == "$output/work/$output_name."* ]]
    trap 'rm -rf -- "$work"' EXIT
    trap 'tail -n 90 "$log" >&2' ERR
    mkdir -p -- "$dest" "$work/build" "$work/src" "$work/tmp"
    export TMPDIR="$work/tmp"
    if [[ "$work" == /mnt/[a-z]/* ]] && command -v tar.exe >/dev/null && command -v wslpath >/dev/null; then
        tar.exe -xf "$(wslpath -w "$archive")" -C "$(wslpath -w "$work/src")" --strip-components=1
    else
        tar -xJf "$archive" -C "$work/src" --strip-components=1
    fi

    # Use a version script to export only the C ABI declared by the shim header.
    python3 - "$native/ome_movie.h" "$work" <<'PY'
import pathlib
import re
import sys

header, work = map(pathlib.Path, sys.argv[1:])
symbols = sorted(re.findall(r"\bOME_MOVIE_CALL\s+((?:ome_movie|ome_sound)_\w+)\s*\(",
                            header.read_text(encoding="utf-8")))
if not symbols or len(symbols) != len(set(symbols)):
    raise SystemExit("Expected unique native entry points in ome_movie.h")
(work / "expected-exports").write_text("\n".join(symbols) + "\n", encoding="ascii")
(work / "exports.map").write_text(
    "{\n  global:\n" + "".join(f"    {symbol};\n" for symbol in symbols) + "  local: *;\n};\n",
    encoding="ascii",
)
PY

    local configure=(
        "$work/src/configure" "${common_flags[@]}"
        --target-os=android "--arch=$arch" --enable-cross-compile
        "--cc=$compiler" "--ld=$compiler" "--ar=$tools/llvm-ar" "--nm=$tools/llvm-nm"
        "--ranlib=$tools/llvm-ranlib" "--strip=$tools/llvm-strip"
        --enable-pthreads --enable-static --disable-shared --enable-pic
        "--enable-decoder=$decoder_list"
    )
    local so="$work/libome_movie_ffmpeg.so"
    echo "Building FFmpeg $version for $abi at API $api with $jobs make jobs ($log)"
    (
        echo "FFmpeg version: $version"
        echo "FFmpeg archive: $source_url"
        echo "FFmpeg SHA-256: $source_sha"
        sha256sum -- "$native/ome_movie.c" "$native/ome_movie.h" "$manifest"
        "$compiler" --version
        cd -- "$work/build"
        printf 'Configure:'
        printf ' %q' "${configure[@]}"
        printf '\n'
        if ! "${configure[@]}"; then
            if [[ -f ffbuild/config.log ]]; then tail -n 160 ffbuild/config.log; fi
            exit 1
        fi
        make -j"$jobs"
        "$compiler" -std=c11 -O2 -Wall -Wextra -fPIC -fvisibility=hidden \
            -I "$work/src" -I "$work/build" \
            -shared -Wl,-z,defs -Wl,-z,max-page-size=16384 \
            -Wl,-soname,libome_movie_ffmpeg.so \
            -Wl,--exclude-libs,ALL "-Wl,--version-script=$work/exports.map" \
            -o "$so" "$native/ome_movie.c" \
            -Wl,--start-group libavformat/libavformat.a libavcodec/libavcodec.a \
            libswscale/libswscale.a libswresample/libswresample.a libavutil/libavutil.a \
            -Wl,--end-group -lm
        "$tools/llvm-strip" --strip-unneeded "$so"
    ) > "$log" 2>&1

    {
        "$tools/llvm-readelf" --file-header --program-headers --dynamic-table \
            --version-info --notes --hex-dump=.note.android.ident -W "$so"
        printf '\nDynamic exports\n'
        "$tools/llvm-nm" --dynamic --defined-only --extern-only --format=posix "$so" \
            | awk '{print $1}' | sort | tee "$work/actual-exports"
        printf '\n'
    } > "$report"

    python3 - "$report" "$machine" "$api" "$tools/../sysroot/usr/lib/$triple/$api" <<'PY' | tee -a "$report"
import pathlib
import re
import struct
import sys

report, machine, api, syslib = sys.argv[1:]
elf = pathlib.Path(report).read_text(encoding="utf-8")
assert re.search(r"^\s*Class:\s+ELF64\s*$", elf, re.M), "ELF class"
assert re.search(r"^\s*Type:\s+DYN\b", elf, re.M), "ELF type"
assert re.search(r"^\s*Machine:\s+" + re.escape(machine) + r"\s*$", elf, re.M), "ELF machine"
assert re.findall(r"\(SONAME\).*\[(.*?)\]", elf) == ["libome_movie_ffmpeg.so"], "SONAME"
needed = re.findall(r"\(NEEDED\).*\[(.*?)\]", elf)
allowed = {"libc.so", "libm.so", "libdl.so", "libz.so", "liblog.so", "libandroid.so"}
assert needed and set(needed) <= allowed, f"Unexpected DT_NEEDED entries: {needed}"
for lib in needed:
    assert (pathlib.Path(syslib) / lib).is_file(), f"No API {api} stub for {lib}"
assert not re.search(r"GLIBC_|libc\.so\.6|\((?:RPATH|RUNPATH)\)", elf), "Host linkage or runtime search path"
loads = re.findall(r"^\s*LOAD\s+(.+)$", elf, re.M)
assert loads, "Missing PT_LOAD"
for load in loads:
    offset, address, *_, alignment = load.split()
    assert int(alignment, 16) == 0x4000, f"Invalid PT_LOAD alignment: {load}"
    assert (int(offset, 16) - int(address, 16)) % 0x4000 == 0, f"Invalid PT_LOAD congruency: {load}"

note = elf.split("Hex dump of section '.note.android.ident':", 1)[1]
row = re.search(r"^\s*0x[0-9a-f]+\s+([0-9a-f]{8})\s+([0-9a-f]{8})\s+([0-9a-f]{8})\s+([0-9a-f]{8})", note, re.M)
assert row, "Missing Android ELF note data"
namesz, _, note_type = struct.unpack("<III", bytes.fromhex("".join(row.groups()[:3])))
assert (namesz, note_type, row[4]) == (8, 1, "416e6472"), "Android ELF note header"
api_row = re.search(r"^\s*0x[0-9a-f]+\s+6f696400\s+([0-9a-f]{8})", note, re.M)
assert api_row and int.from_bytes(bytes.fromhex(api_row[1]), "little") == int(api), "Android ABI API level"
print(f"PASS ELF64 {machine}, API {api}, SONAME, {len(loads)} aligned PT_LOAD, NDK DT_NEEDED: {', '.join(needed)}")
PY
    diff -u "$work/expected-exports" "$work/actual-exports" | tee -a "$report"
    printf 'PASS Dynamic exports match ome_movie.h (%s symbols)\n' "$(wc -l < "$work/actual-exports")" | tee -a "$report"
    cp -- "$work/src/COPYING.LGPLv2.1" "$output/logs/FFmpeg-LGPLv2.1.txt"
    mv -f -- "$so" "$dest/libome_movie_ffmpeg.so"
    stat -c '%s bytes  %n' -- "$dest/libome_movie_ffmpeg.so" | tee -a "$report"
    sha256sum -- "$dest/libome_movie_ffmpeg.so" | tee -a "$report"
)

for abi in "${abis[@]}"; do
    build_abi "$abi"
done
