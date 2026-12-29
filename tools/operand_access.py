#!/usr/bin/env python3
"""Derive every opcode's operand access contract statically from a profile's unpacked engine dump.

AGE handlers never touch operand dwords directly. Each one asks a small family of VM accessors for
"operand N" -- read its value, read it as a string, write it, bind a reference to it, or take its
storage address. This tool:

1. reads the dispatch-table registration routine (``mov [ctx + table + op*4], handler``) to map
   every opcode to its real handler (no Kelebek VA drift);
2. walks each handler's control flow, plus two levels of callees, and records every accessor call
   with its constant operand index (``push imm`` or a register loaded from an immediate);
3. optionally cross-checks the result against the corpus operand-type census written by
   ``Ome.Cli catalog-scan`` (``operand_type_occurrences``).

Accessor identities for the reference profile (Himegari SYS4422) are proven facts recorded below;
another revision's accessors are pinned in ``ENGINES`` after ``--align-accessors`` maps them by
aligning same-opcode handlers against the reference image. No Ghidra session is required.

``ENGINES`` is keyed by engine id: a profile id, or a dump with no port profile (``--engine ID``): the
translation's 4.33F build of Kamidori, or a reference-only install from ``paths.REFERENCE_INSTALLS``.

Usage:
  py -3.11 -X utf8 tools/operand_access.py [--game ID] [--check-corpus]
  py -3.11 -X utf8 tools/operand_access.py --game kamidori --align-accessors
  py -3.11 -X utf8 tools/operand_access.py --engine arterial --align-accessors --align-to kamidori
  py -3.11 -X utf8 tools/operand_access.py --apply | --check

Output: build/games/<game>/operand-access.json
See docs/tools-reference.md ("Native operand access") and docs/engine-re.md.
"""
from __future__ import annotations

import argparse
import collections
import difflib
import hashlib
import json
import struct
from dataclasses import dataclass, field
from pathlib import Path

import opcodes_model as M
import paths

IMAGE_BASE = 0x400000
TABLE_SLOTS = 0x400
CALL_WINDOW = 16          # instructions searched backwards for one call's argument pushes
WALK_LIMIT = 6000         # instructions per walked function
TABLE_LIMIT = 512          # jump-table entries read without a bound check
MAX_DEPTH = 2             # callee levels followed below a handler

# Access kinds are the registry vocabulary (opcodes_model.ACCESS_KINDS); "ignored" is never derived.
ACCESS_KINDS = tuple(kind for kind in M.ACCESS_KINDS if kind != "ignored")

# Operands proven untouched by their handler (no accessor call, handler fully read). The registry
# records them as "ignored"; any other operand without native access is an extraction gap.
VERIFIED_IGNORED = {
    (0x1A7, 1),   # comment: handler only sets the instruction length (SYS4422 0x416630, SYS4433 4.33G 0x416dd0)
}

# Operands a handler reaches only in the cases of a switch, through a jump table the walk does not follow. Each
# handler is read by hand in every build that has it; an operand the walk does find keeps the walk's kinds.
# {(op, operand): kinds}.
SWITCH_CASES = {
    # op_0x2c9_handler (4.24J /v2 0x42c650, 4.46E 0x432170, 4.48I 0x433210; the same code in every build from 4.24J,
    # ported at similarity 1.00): switches on operand 2's type, an int array (0x8003, 0x8009) or a string array
    # (0x8005, 0x800b), resolves it with vm_operand_resolve_address(2) and grows it to operand 3 + 1 elements, then
    # binds operand 1 to that element with vm_pointer_operand_bind_element(1, ...).
    (0x2C9, 1): ["bind"],
    (0x2C9, 2): ["address"],
}

# Operands a handler reaches through a loop's computed index, which the backward argument scan cannot resolve. Each
# handler is read by hand, and build() checks the entry against the walk: the call sites it leaves unresolved, each run
# once per iteration, must make the entry's accesses exactly, as many of each kind, or the report stops.
# {(engine id, op): (iterations, {operand: kinds})}.
LOOP_INDEXED = {
    # 4.43B op_0x2ef_handler@0x42f530 loops twice over five operands, from index 2 and 7: the addresses of an x and a
    # y array, then the point count and the x and y offsets (docs/engine-re.md, "Arterial against 魔導巧殻, triaged").
    ("koukaku", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                             7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    # 4.43B op_0x2f1_handler@0x42f9a0 loops twice over three operands, from index 2 and 5: the address of four cells,
    # then the x and y offsets.
    ("koukaku", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
    # 4.45D's op_0x2ef_handler@0x42fcd0 and op_0x2f1_handler@0x430140 are 4.43B's: the revision diff calls both
    # "same" (build/revision-diff/koukaku-ladea.json).
    ("ladea", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                           7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    ("ladea", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
    # 4.46E's op_0x2ef_handler@0x42f580 and op_0x2f1_handler@0x42f9f0 are 4.45D's: the revision diff calls both
    # "same" (build/revision-diff/ladea-rhapsody.json).
    ("rhapsody", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                              7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    ("rhapsody", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
    # 4.48I's op_0x2ef_handler@0x430140 and op_0x2f1_handler@0x4305b0 are 4.46E's: the revision diff calls both
    # "same" (build/revision-diff/rhapsody-sankai.json).
    ("sankai", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                            7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    ("sankai", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
    # 4.60B's op_0x2ef_handler@0x431270 and op_0x2f1_handler@0x4316e0 are 4.48I's: the revision diff calls both
    # "same" (build/revision-diff/sankai-amayui.json).
    ("amayui", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                            7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    ("amayui", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
    # 4.72's op_0x2ef_handler and op_0x2f1_handler loop as 4.60B's do: each leaves the same call sites unresolved, the
    # same number of times, and build() holds the entries to them.
    ("fuukan", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                            7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    ("fuukan", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
    # 4.82J's op_0x2ef_handler@0x450cd0 and op_0x2f1_handler@0x445f30 are 4.72's: the revision diff calls both "same"
    # (build/revision-diff/fuukan-tenmei.json).
    ("tenmei", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                            7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    ("tenmei", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
    # 4.85Q's op_0x2ef_handler@0x45aba0 and op_0x2f1_handler@0x44f600 loop as 4.82J's do: the walk leaves the same
    # unresolved calls (two addresses and three reads; one address and two reads), read 2026-12-01.
    ("labyrinth", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                               7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    ("labyrinth", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
    # 5.02's op_0x2ef_handler@0x458970 and op_0x2f1_handler@0x44d2a0 are 4.85Q's instruction for instruction past both
    # loops; they part where 5.02 picks the error's text by its language. Compared 2026-12-28.
    ("hyakusen", 0x2EF): (2, {2: ["address"], 3: ["address"], 4: ["read"], 5: ["read"], 6: ["read"],
                              7: ["address"], 8: ["address"], 9: ["read"], 10: ["read"], 11: ["read"]}),
    ("hyakusen", 0x2F1): (2, {2: ["address"], 3: ["read"], 4: ["read"], 5: ["address"], 6: ["read"], 7: ["read"]}),
}

# Handlers a build empties: the handler only sets the instruction's length (frame record +0x74) and returns, so every
# operand is untouched in that build and recorded as "ignored" for its ABI. build() checks the walk found no call.
# {(engine id, op): where it was read}.
EMPTY_HANDLERS = {
    # 4.82J's draw-adv-string (0x459ea0, length 9) and set-voice-pan (0x458980, length 5), read by hand 2026-11-30;
    # 4.72's read their operands and draw or pan (docs/engine-re.md, "封緘のグラセスタ against 天冥のコンキスタ").
    ("tenmei", 0x89): "0x459ea0",
    ("tenmei", 0x2F8): "0x458980",
    # 4.85Q's draw-adv-string (0x464760, length 9) is empty too, read by hand 2026-12-01; its set-voice-pan (0x463230)
    # reads both operands again.
    ("labyrinth", 0x89): "0x464760",
    # 5.02's draw-adv-string (0x462490, length 9), read by hand 2026-12-28.
    ("hyakusen", 0x89): "0x462490",
}
# Opcodes whose instruction is shorter in one build than the registry's, which is the length every game that uses the
# opcode has. {(profile, op): (that build's operand count, its handler)}. Only for a build whose scripts do not use the
# opcode: a used one would need the build's own entry in the opcode table.
SHORTER_INSTRUCTIONS = {
    # 0.87D's reveal-surface-wiped adds 0x1c to the instruction pointer, three operands, and passes the wipe's type as
    # a constant 5; SYS4 reads the type from a fourth. Read by hand 2026-12-25.
    ("maidinbunny", 0x26): (3, "0x409400"),
}
# A copy of an accessor inside a handler that the walk cannot see, for it calls nothing and keeps no static:
# {(engine id, op): {operand: the accesses read by hand}}.
HAND_READ = {
    # 3.09H's edit-fullwidth-string-dialog (0x41ece0) switches over operand 1's kind and reads it as a string itself
    # (0x41ed56), as the string buffer reader does it calls for operand 2. Read by hand 2026-12-26.
    ("pg2", 0x144): {1: ("read-string",)},
    # 3.21F's (0x421ff0) is the same code. Read by hand 2026-12-27.
    ("kuutei", 0x144): {1: ("read-string",)},
    # 3.30D's write-numbered-save-thumbnail (0x416900) makes the SAVE folder first. The packer's stub for that call at 0x41694e
    # also stands for the short jump after it (0x416954), so the walk goes astray until 0x416959, where operand 2 is read as
    # 3.37C reads it. Read by hand 2026-12-27.
    ("reiki", 0x1AE): {2: ("read",)},
}
TYPE_NAMES = {0x0: "imm", 0x1: "float", 0x2: "string", 0x3: "g-int", 0x4: "g-float",
              0x5: "g-str", 0x6: "g-ptr", 0x8: "g-str-ptr", 0x9: "l-int", 0xa: "l-float",
              0xb: "l-str", 0xc: "l-ptr", 0xd: "l-float-ptr", 0xe: "l-str-ptr"}


@dataclass(frozen=True)
class Accessor:
    access: str
    index_arg: int    # 1-based stack argument that carries the operand index
    name: str


@dataclass(frozen=True)
class EngineFacts:
    constructor: int
    table_offset: int
    accessors: dict[int, Accessor]
    # First function of the statically linked C runtime (operator new, then type_info, _memset and the EH
    # helpers, as Ghidra's Function ID names them). revision_diff.py treats calls at or above it as leaves.
    runtime_start: int = 0
    version: str = ""            # the AGE.EXE file version
    dump: str | None = None      # dump directory below build/ when it is not games/<id>/ or engines/<id>/
    # An incrementally linked build (4.72) calls every function through a `jmp rel32` in a table, [start, end). The
    # tools read each such jump as the function it goes to, so the build reads like the others; its accessors,
    # handlers and runtime_start are the functions' own addresses.
    jumps: tuple[int, int] | None = None
    # What 0.87D, built with an older compiler, needs read differently. A table entry is a pointer to a member function,
    # 12 bytes with the handler first, there are 512, and its constructor stores handlers through registers, so the
    # handler every unused opcode gets is named here.
    table_stride: int = 4
    table_slots: int = TABLE_SLOTS
    default_handler: int | None = None
    # Functions that never return (its _CxxThrowException): the bytes after a call to one are another function's.
    no_return: tuple[int, ...] = ()
    # Whether the walk follows a switch's jump table to its cases.
    switches: bool = False
    # An accessor compiled into a handler leaves no call. Each accessor keeps the address of the operand it reads in a
    # static of its own, and so does its copy: {the static: the accessor's address}.
    inline_statics: dict[int, int] = field(default_factory=dict)
    # The older compiler puts string literals beside the initialized variables, and not in the read-only section.
    literals_in_data: bool = False


# Himegari SYS4422 (/v2 image). Each accessor reads frame_pc (ctx+0x53d2c) and indexes the current
# instruction's (type, value) pairs by its operand-index argument; see docs/engine-re.md.
_HIMEGARI_ACCESSORS = {
    0x41B940: Accessor("read", 1, "vm_operand_fetch"),
    0x418860: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x41B480: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x41AF90: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x425FB0: Accessor("write", 1, "vm_operand_write"),
    0x42B5B0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x416180: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x416090: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x425A50: Accessor("address", 1, "vm_operand_resolve_address"),
    0x415FE0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x415EB0: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x415F30: Accessor("cell", 1, "vm_operand_lvalue"),
}

# The English fan translation's AGE 4.33F (games/kamidori-translated/), pinned 2026-10-06 before Kamidori moved to 4.33G.
_KAMIDORI_433F_ACCESSORS = {
    0x4198D0: Accessor("read", 1, "vm_operand_fetch"),
    0x419C30: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x418FF0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x425750: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x419360: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x426750: Accessor("write", 1, "vm_operand_write"),
    0x42C600: Accessor("write-string", 1, "vm_operand_write_string"),
    0x426CA0: Accessor("write-float", 1, "vm_operand_write_float"),
    0x416900: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x416810: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x4261A0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x416760: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x416630: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x4166B0: Accessor("cell", 1, "vm_operand_lvalue"),
}

_KAMIDORI_ACCESSORS = {
    0x419900: Accessor("read", 1, "vm_operand_fetch"),
    0x419C60: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x419020: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x425640: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x419390: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x4266B0: Accessor("write", 1, "vm_operand_write"),
    0x42C570: Accessor("write-string", 1, "vm_operand_write_string"),
    0x426C00: Accessor("write-float", 1, "vm_operand_write_float"),
    0x416920: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x416830: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x426100: Accessor("address", 1, "vm_operand_resolve_address"),
    0x416780: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x416650: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x4166D0: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 創刻のアテリアル AGE 4.38D, from --align-accessors against kamidori (every alignment unanimous, 2026-11-09; against
# himegari too, where 0x41b2c0 aligns as the integer fetch that SYS4422 uses for the operands SYS4433 reads as floats).
_ARTERIAL_ACCESSORS = {
    0x41AF60: Accessor("read", 1, "vm_operand_fetch"),
    0x41B2C0: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x41A650: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x4275A0: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x41A9C0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x4286F0: Accessor("write", 1, "vm_operand_write"),
    0x42F160: Accessor("write-string", 1, "vm_operand_write_string"),
    0x428C40: Accessor("write-float", 1, "vm_operand_write_float"),
    0x417F40: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x417E10: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x4280E0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x417D60: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x417C30: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x417CB0: Accessor("cell", 1, "vm_operand_lvalue"),
    # New in 4.38D, read in Ghidra (2026-11-19), not aligned from another build: it resolves an operand to its cell
    # as vm_operand_resolve_address does, over the same operand types, and only op 0x320's handler (0x42e4a0) calls
    # it, for the operands its scripts pass as float cells (2 to 4, 7 and 8).
    0x4291A0: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# 戦女神VERITA AGE 4.24N, from --align-accessors against himegari (every alignment unanimous, 2026-11-24) and kamidori
# (the same twelve; 4.33G's float fetch aligns with this build's integer fetch, so 4.24N has no float accessor).
_VERITA_ACCESSORS = {
    0x41C4A0: Accessor("read", 1, "vm_operand_fetch"),
    0x4192B0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x41BF50: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x41BA10: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x426B30: Accessor("write", 1, "vm_operand_write"),
    0x42C140: Accessor("write-string", 1, "vm_operand_write_string"),
    0x416AE0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x4169E0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x4265D0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x416930: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x416800: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x416880: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 戦女神ZERO AGE 4.15D, from --align-accessors against himegari and verita (every alignment unanimous, the same
# twelve at the same addresses, 2026-11-25): 4.15D has no float accessor either.
_BG0_ACCESSORS = {
    0x417B80: Accessor("read", 1, "vm_operand_fetch"),
    0x417570: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x424E30: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x417870: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x4145A0: Accessor("write", 1, "vm_operand_write"),
    0x425190: Accessor("write-string", 1, "vm_operand_write_string"),
    0x414860: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x414780: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x414290: Accessor("address", 1, "vm_operand_resolve_address"),
    0x414500: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x4143F0: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x414460: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 蒼海の皇女たち AGE 4.14A, from --align-accessors against bg0, himegari and verita (every alignment unanimous, the same
# twelve at the same addresses, 2026-12-28): 4.14A has no float accessor, like 4.15D.
_SOUKAI_ACCESSORS = {
    0x417B90: Accessor("read", 1, "vm_operand_fetch"),
    0x417580: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x424E50: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x417880: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x414640: Accessor("write", 1, "vm_operand_write"),
    0x4251B0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x414900: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x414820: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x414330: Accessor("address", 1, "vm_operand_resolve_address"),
    0x4145A0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x414490: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x414500: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 魔導巧殻 AGE 4.43B, from --align-accessors against arterial and kamidori (2026-11-26): the same fifteen against both,
# 4.38D's float pair and its float-cell resolver included. Every alignment is unanimous but two, and both dissents are one
# handler: op 0x191 (absolute-value) reads operand 2 through the float fetch and writes operand 1 through the float
# write, where 4.38D reads and writes integers. That is the handler's change, not an accessor's.
_KOUKAKU_ACCESSORS = {
    0x41B2A0: Accessor("read", 1, "vm_operand_fetch"),
    0x41B640: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x41A990: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x4286D0: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x41AD00: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x429730: Accessor("write", 1, "vm_operand_write"),
    0x430990: Accessor("write-string", 1, "vm_operand_write_string"),
    0x429C80: Accessor("write-float", 1, "vm_operand_write_float"),
    0x4182C0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x418190: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x429120: Accessor("address", 1, "vm_operand_resolve_address"),
    0x4180E0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x417FB0: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x418030: Accessor("cell", 1, "vm_operand_lvalue"),
    0x42A1E0: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# 天秤のLa DEA。 AGE 4.45D, from --align-accessors against koukaku (every alignment unanimous, 2026-11-26) and arterial
# (the same fifteen; the two dissents are op 0x191's float pair, as for 4.43B). The dump is the module Windows loaded at
# 0x5a0000, taken back to its preferred base by dump_engine.py (this build is not packed and keeps its relocations).
_LADEA_ACCESSORS = {
    0x41B730: Accessor("read", 1, "vm_operand_fetch"),
    0x41BAE0: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x41ADE0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x428D50: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x41B170: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x429EE0: Accessor("write", 1, "vm_operand_write"),
    0x4312C0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x42A430: Accessor("write-float", 1, "vm_operand_write_float"),
    0x4186A0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x418570: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x4298D0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x4184C0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x418390: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x418410: Accessor("cell", 1, "vm_operand_lvalue"),
    0x42A990: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# 神のラプソディ AGE 4.46E, from --align-accessors against ladea and koukaku (the same fifteen, every alignment
# unanimous, 2026-11-28).
_RHAPSODY_ACCESSORS = {
    0x41AFD0: Accessor("read", 1, "vm_operand_fetch"),
    0x41B380: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x41A6C0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x428710: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x41AA30: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x4297A0: Accessor("write", 1, "vm_operand_write"),
    0x430F90: Accessor("write-string", 1, "vm_operand_write_string"),
    0x429CF0: Accessor("write-float", 1, "vm_operand_write_float"),
    0x417F20: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x417DF0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x429190: Accessor("address", 1, "vm_operand_resolve_address"),
    0x417D40: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x417C10: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x417C90: Accessor("cell", 1, "vm_operand_lvalue"),
    0x42A250: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# 珊海王の円環 AGE 4.48I, from --align-accessors against rhapsody and ladea (the same fifteen, every alignment
# unanimous, 2026-11-29).
_SANKAI_ACCESSORS = {
    0x41B8C0: Accessor("read", 1, "vm_operand_fetch"),
    0x41BC60: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x41AFB0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x429210: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x41B320: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x42A360: Accessor("write", 1, "vm_operand_write"),
    0x432090: Accessor("write-string", 1, "vm_operand_write_string"),
    0x42A8B0: Accessor("write-float", 1, "vm_operand_write_float"),
    0x4185D0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x4184A0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x429D50: Accessor("address", 1, "vm_operand_resolve_address"),
    0x4183F0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x4182C0: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x418340: Accessor("cell", 1, "vm_operand_lvalue"),
    0x42AE10: Accessor("address", 1, "vm_operand_resolve_float_address"),
}
# 天結いキャッスルマイスター's 4.60B: 珊海王の円環's 15 accessors, aligned against 珊海王の円環 and against 神のラプソディ,
# every alignment unanimous (2026-11-29).
_AMAYUI_ACCESSORS = {
    0x41BF50: Accessor("read", 1, "vm_operand_fetch"),
    0x41C300: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x41B640: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x42A420: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x41B9B0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x42B4B0: Accessor("write", 1, "vm_operand_write"),
    0x433310: Accessor("write-string", 1, "vm_operand_write_string"),
    0x42BA00: Accessor("write-float", 1, "vm_operand_write_float"),
    0x418CC0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x418B90: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x42AEA0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x418AE0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x4189B0: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x418A30: Accessor("cell", 1, "vm_operand_lvalue"),
    0x42BF60: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# 封緘のグラセスタ's 4.72, from --align-accessors against amayui (every alignment unanimous, 2026-11-30). 4.72 is linked
# incrementally: every call goes through a jump in the table at 0x401005 to 0x40eb15 (EngineFacts.jumps), and no call
# reaches a body directly; each address here is the body the jump goes to. vm_operand_format_as_string (4.60B's switch
# on the operand's type) is op 0x1b2's only call of it, not aligned because the handler makes three calls where
# 4.60B's makes two. vm_pointer_operand_slot is gone: op 0x65, its one caller, does its work inline.
_FUUKAN_ACCESSORS = {
    0x46DE30: Accessor("read", 1, "vm_operand_fetch"),
    0x46D140: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x46EBC0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x46F110: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x46F7E0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x46BF60: Accessor("write", 1, "vm_operand_write"),
    0x46C6E0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x46B940: Accessor("write-float", 1, "vm_operand_write_float"),
    0x46B3D0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x46C550: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x46E3A0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x46F030: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x46E2C0: Accessor("cell", 1, "vm_operand_lvalue"),
    0x46D610: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# 天冥のコンキスタ's 4.82J, from --align-accessors against fuukan (every alignment unanimous, 2026-11-30). Like 4.72 it is
# linked incrementally (the jumps at 0x401005 to 0x40bcad), and each address is the body a jump goes to.
# vm_operand_format_as_string is op 0x1b2's first call, read by hand: 4.72's switch on the operand's type, the frame
# records at ctx+0x5e14c and +0x5e164 where 4.72's are at +0x6a3bc and +0x6a3d4.
_TENMEI_ACCESSORS = {
    0x45EF10: Accessor("read", 1, "vm_operand_fetch"),
    0x45E200: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x45FCC0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x460210: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x4608E0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x45CCF0: Accessor("write", 1, "vm_operand_write"),
    0x45D470: Accessor("write-string", 1, "vm_operand_write_string"),
    0x45C6D0: Accessor("write-float", 1, "vm_operand_write_float"),
    0x45C1D0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x45D2E0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x45F480: Accessor("address", 1, "vm_operand_resolve_address"),
    0x460130: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x45F3A0: Accessor("cell", 1, "vm_operand_lvalue"),
    0x45E6D0: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# 天結いラビリンスマイスター's 4.85Q, from --align-accessors against tenmei (every alignment unanimous, 2026-12-01),
# vm_operand_format_as_string among them (op 0x1b2's one call). Each address is the body a jump goes to, as in 4.82J.
_LABYRINTH_ACCESSORS = {
    0x469830: Accessor("read", 1, "vm_operand_fetch"),
    0x468B00: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x46A5F0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x46AB40: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x46B210: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x4675F0: Accessor("write", 1, "vm_operand_write"),
    0x467D70: Accessor("write-string", 1, "vm_operand_write_string"),
    0x466FD0: Accessor("write-float", 1, "vm_operand_write_float"),
    0x466AD0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x467BE0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x469DB0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x46AA60: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x469CD0: Accessor("cell", 1, "vm_operand_lvalue"),
    0x468FF0: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# 百千の定にかわたれし剋's 5.02 (SYS5), from --align-accessors against labyrinth, every alignment unanimous (2026-12-28). Each
# address is the body a jump goes to, as in 4.85Q.
_HYAKUSEN_ACCESSORS = {
    0x467900: Accessor("read", 1, "vm_operand_fetch"),
    0x466BF0: Accessor("read-float", 1, "vm_operand_fetch_float"),
    0x4686B0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x468C00: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x4692D0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x465850: Accessor("write", 1, "vm_operand_write"),
    0x465FD0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x465230: Accessor("write-float", 1, "vm_operand_write_float"),
    0x464B40: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x465E40: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x467E70: Accessor("address", 1, "vm_operand_resolve_address"),
    0x468B20: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x467D90: Accessor("cell", 1, "vm_operand_lvalue"),
    0x4670C0: Accessor("address", 1, "vm_operand_resolve_float_address"),
}

# めいどいんばに～'s ARCGameEngine 0.87D, read from the bodies in Ghidra (/maidinbunny/0.87D/MAIN.EXE). Each switches on the
# operand's type and throws on one it does not take: there are no float or string pointers (types 8, 0xd and 0xe), the
# integer read and write convert a float cell, and the string form of a number is in full-width digits.
_MAIDINBUNNY_ACCESSORS = {
    0x407A50: Accessor("read", 1, "vm_operand_fetch"),
    0x4089E0: Accessor("write", 1, "vm_operand_write"),
    0x40B2A0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x40B3F0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x40B610: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x40B9F0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x40C810: Accessor("read", 1, "vm_pointer_operand_format_address"),
}

# 戦女神2's 3.37C (SYS3), from --align-accessors against bg0, and the same against himegari, every alignment unanimous
# (2026-12-26). vm_operand_lvalue, which only ops 0x1a2 and 0x1a3 call, is not aligned: 0x411020 stands between its
# neighbours as in 4.15D and is 4.15D's 0x414460 but for two instructions.
_BG2_ACCESSORS = {
    0x412B30: Accessor("read", 1, "vm_operand_fetch"),
    0x412550: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x41CEF0: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x4127F0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x411180: Accessor("write", 1, "vm_operand_write"),
    0x41D220: Accessor("write-string", 1, "vm_operand_write_string"),
    0x411430: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x411350: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x410E80: Accessor("address", 1, "vm_operand_resolve_address"),
    0x4110C0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x410FB0: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x411020: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 幻燐の姫将軍2's 3.09H (SYS3), from --align-accessors against bg2, every alignment unanimous (2026-12-26), but for the last
# five, which few handlers call and which were read beside 3.37C's: they switch over the same operand kinds.
_PG2_ACCESSORS = {
    0x40D680: Accessor("read", 1, "vm_operand_fetch"),
    0x412EF0: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x40EC90: Accessor("write", 1, "vm_operand_write"),
    0x411D40: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x411F50: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x411B50: Accessor("address", 1, "vm_operand_resolve_address"),
    0x412150: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x40BF70: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x4155F0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x4162B0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x4187E0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x4181F0: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 空帝戦騎's 3.21F (SYS3), from --align-accessors against pg2, every alignment unanimous (2026-12-27); bg2 agrees on the
# seven it has.
_KUUTEI_ACCESSORS = {
    0x40ED90: Accessor("read", 1, "vm_operand_fetch"),
    0x414B70: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x410560: Accessor("write", 1, "vm_operand_write"),
    0x4138E0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x413AF0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x4136F0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x413D10: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x40D500: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x417620: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x4183D0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x41B1F0: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x41AC00: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 冥色の隷姫's 3.30D (SYS3), from --align-accessors against bg2, every alignment unanimous (2026-12-27); pg2 and kuutei agree
# on the seven they have.
_REIKI_ACCESSORS = {
    0x4115F0: Accessor("read", 1, "vm_operand_fetch"),
    0x411010: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x41B260: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x4112B0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x40FCD0: Accessor("write", 1, "vm_operand_write"),
    0x41B590: Accessor("write-string", 1, "vm_operand_write_string"),
    0x40FF80: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x40FEA0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x40F9D0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x40FC10: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x40FB00: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x40FB70: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 峰深き瀬にたゆたう唄's 3.32I (SYS3), from --align-accessors against reiki, every alignment unanimous (2026-12-27); bg2 agrees
# on all twelve, pg2 and kuutei on the seven they have.
_TAYUUTA_ACCESSORS = {
    0x411910: Accessor("read", 1, "vm_operand_fetch"),
    0x411330: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x41B5A0: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x4115D0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x40FFF0: Accessor("write", 1, "vm_operand_write"),
    0x41B8D0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x4102A0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x4101C0: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x40FCF0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x40FF30: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x40FE20: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x40FE90: Accessor("cell", 1, "vm_operand_lvalue"),
}

# 魔法が世界を救います！'s 3.32A (SYS3), from --align-accessors against tayuuta, every alignment unanimous (2026-12-27); reiki and
# bg2 agree on all twelve, pg2 and kuutei on the seven they have.
_MAHOSUKU_ACCESSORS = {
    0x411D90: Accessor("read", 1, "vm_operand_fetch"),
    0x411830: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x41B3A0: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x411AD0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x40EFC0: Accessor("write", 1, "vm_operand_write"),
    0x41B6D0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x40F270: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x40F190: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x40ECC0: Accessor("address", 1, "vm_operand_resolve_address"),
    0x40EF00: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x40EDF0: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x40EE60: Accessor("cell", 1, "vm_operand_lvalue"),
}

# みんな大好き子づくりばんちょう's 3.35E (SYS3), from --align-accessors against bg2, tayuuta and mahosuku, every alignment
# unanimous (2026-12-28).
_KOZUKURI_ACCESSORS = {
    0x4125F0: Accessor("read", 1, "vm_operand_fetch"),
    0x412010: Accessor("read-string", 1, "vm_operand_read_string_buffer"),
    0x41C8A0: Accessor("read-string", 2, "vm_operand_read_std_string"),
    0x4122B0: Accessor("read-string", 1, "vm_operand_format_as_string"),
    0x410C40: Accessor("write", 1, "vm_operand_write"),
    0x41CBD0: Accessor("write-string", 1, "vm_operand_write_string"),
    0x410EF0: Accessor("bind", 1, "vm_pointer_operand_bind_element"),
    0x410E10: Accessor("bind", 1, "vm_pointer_operand_write"),
    0x410940: Accessor("address", 1, "vm_operand_resolve_address"),
    0x410B80: Accessor("string-cell", 1, "vm_operand_global_string_cell"),
    0x410A70: Accessor("ref-slot", 1, "vm_pointer_operand_slot"),
    0x410AE0: Accessor("cell", 1, "vm_operand_lvalue"),
}

REFERENCE_PROFILE = "himegari"
ENGINES: dict[str, EngineFacts] = {
    "himegari": EngineFacts(0x413860, 0x9B24C, _HIMEGARI_ACCESSORS, runtime_start=0x54F3DE, version="4.24J"),
    # 蒼海のヴァルキュリア, dumped 2026-12-28 (a profile since the same day): AGE 4.24J too, and the same code at the same
    # addresses as Himegari's but for the packer's call sites (docs/engine-re.md, "Comparing engine builds").
    "soukaiv": EngineFacts(0x413860, 0x9B24C, _HIMEGARI_ACCESSORS, runtime_start=0x54F3DE, version="4.24J"),
    # SYS4433, AGE 4.33G (the clean install's AGE.EXE; docs/engine-re.md, "Kamidori engine builds"): the ctx
    # constructor at 0x413e70 fills ctx+0x9f704; accessors read frame_pc at ctx+0x57fb8. First pinned on the
    # translation's 4.33F (constructor 0x413e50, table ctx+0x9f700) from --align-accessors (every alignment
    # unanimous, 2026-10-06), except the SYS4433-only float accessors, identified from their bodies (fild/float
    # store). Moved to 4.33G on 2026-11-08 by aligning same-opcode handlers of the two builds (unanimous), and the
    # derived contracts are the same for both builds.
    "kamidori": EngineFacts(0x413E70, 0x9F704, _KAMIDORI_ACCESSORS, runtime_start=0x556878, version="4.33G"),
    "kamidori-433f": EngineFacts(0x413E50, 0x9F700, _KAMIDORI_433F_ACCESSORS, runtime_start=0x556878,
                                 version="4.33F", dump="games/kamidori/engine-dump-translated"),
    # 創刻のアテリアル, AGE 4.38D, dumped 2026-11-09 (a profile since 2026-11-19). The ctx constructor
    # at 0x414e10 fills the opcode table at ctx+0xa4b9c. The C runtime starts at the operator new[] thunk 0x583dd8
    # (much of this build's engine code is not 16-aligned, so alignment does not mark the runtime).
    "arterial": EngineFacts(0x414E10, 0xA4B9C, _ARTERIAL_ACCESSORS, runtime_start=0x583DD8, version="4.38D"),
    # 戦女神VERITA, AGE 4.24N, dumped 2026-11-24 (a profile since the same day). The ctx constructor at
    # 0x414180 fills the opcode table at ctx+0x9b2b8, the same code as Himegari's 0x413860. The C runtime starts at the
    # operator new thunk 0x550cce, whose bytes and neighbours match Himegari's 0x54f3de.
    "verita": EngineFacts(0x414180, 0x9B2B8, _VERITA_ACCESSORS, runtime_start=0x550CCE, version="4.24N"),
    # 戦女神ZERO, AGE 4.15D, dumped 2026-11-25 (a profile since the same day). The ctx constructor at 0x412070
    # fills the opcode table at ctx+0x99758 (default handler 0x414990), with Himegari's 0x413860's prologue. The C
    # runtime starts at the operator new thunk 0x52b0ee, whose neighbours match Himegari's 0x54f3de.
    "bg0": EngineFacts(0x412070, 0x99758, _BG0_ACCESSORS, runtime_start=0x52B0EE, version="4.15D"),
    # 蒼海の皇女たち, AGE 4.14A, dumped 2026-12-28 (a profile since the same day). The ctx constructor at 0x4121b0, with
    # 戦女神ZERO's 0x412070's prologue, fills the opcode table at ctx+0xa7214 (default handler 0x414a30; 399 handlers).
    # The C runtime starts at the operator new thunk 0x5471be, whose bytes match 戦女神ZERO's 0x52b0ee.
    "soukai": EngineFacts(0x4121B0, 0xA7214, _SOUKAI_ACCESSORS, runtime_start=0x5471BE, version="4.14A"),
    # 魔導巧殻, AGE 4.43B, dumped 2026-11-26 (a profile since the same day). The ctx constructor at 0x414f70, with
    # Arterial's 0x414e10's prologue, fills the opcode table at ctx+0xa4bd4 (default handler 0x418430; 501
    # handlers). The C runtime starts at the operator new thunk 0x5f2338, whose bytes and neighbours match
    # Arterial's 0x583dd8.
    "koukaku": EngineFacts(0x414F70, 0xA4BD4, _KOUKAKU_ACCESSORS, runtime_start=0x5F2338, version="4.43B"),
    # 天秤のLa DEA。, AGE 4.45D, dumped 2026-11-26. The ctx constructor at 0x415320, with 魔導巧殻's 0x414f70's
    # prologue, fills the opcode table at ctx+0xa4f1c (default handler 0x418810; 510 handlers, 4.43B's and 0x2f3 to
    # 0x2fb). The C runtime starts at the operator new thunk 0x5f3058, whose bytes match 魔導巧殻's 0x5f2338.
    "ladea": EngineFacts(0x415320, 0xA4F1C, _LADEA_ACCESSORS, runtime_start=0x5F3058, version="4.45D"),
    # 神のラプソディ, AGE 4.46E, dumped 2026-11-28 (a profile since the same day). The ctx constructor at 0x414b60, with
    # La DEA's 0x415320's prologue and its table fill 0x791 bytes in as there, fills the opcode table at ctx+0xa4f24
    # (default handler 0x418090). The C runtime starts at the operator new thunk 0x5f2d18, whose bytes match La DEA's
    # 0x5f3058.
    "rhapsody": EngineFacts(0x414B60, 0xA4F24, _RHAPSODY_ACCESSORS, runtime_start=0x5F2D18, version="4.46E"),
    # 珊海王の円環, AGE 4.48I, dumped 2026-11-29 (a profile since the same day). The ctx constructor at 0x415150, with
    # 神のラプソディ's 0x414b60's prologue and its table fill 0x79d bytes in, fills the opcode table at ctx+0xa5004
    # (default handler 0x418740; 523 handlers, 4.46E's and 0x2fe to 0x307 and 0x340). The C runtime starts at the
    # operator new thunk 0x5f4aa8, whose bytes and the 32 before them match 神のラプソディ's 0x5f2d18.
    "sankai": EngineFacts(0x415150, 0xA5004, _SANKAI_ACCESSORS, runtime_start=0x5F4AA8, version="4.48I"),
    # 天結いキャッスルマイスター, AGE 4.60B, dumped 2026-11-29 (a profile since the same day). The ctx constructor at
    # 0x415640, with 珊海王の円環's 0x415150's prologue and its table fill 0x7b6 bytes in, fills the opcode table at
    # ctx+0xa509c (default handler 0x418e30; 544 handlers). The C runtime starts at the operator new thunk 0x4e6db8,
    # whose 16 bytes before match 珊海王の円環's 0x5f4aa8's; the module is smaller (2,551,808 bytes, code to 0x51d000).
    "amayui": EngineFacts(0x415640, 0xA509C, _AMAYUI_ACCESSORS, runtime_start=0x4E6DB8, version="4.60B"),
    # 封緘のグラセスタ, AGE 4.72, dumped 2026-11-30 (a profile since the same day). Its AGE.exe is not packed: the dump's
    # code and data are the file's. The ctx constructor at 0x431af0 (4.60B's prologue; the table fill 0xa79 bytes in)
    # fills the opcode table at ctx+0xb1d1c (default handler 0x453290; 559 handlers, to 0x361). The C runtime, the
    # Universal CRT's, starts at operator new 0x5c5e6a (its loop over malloc and _callnewh); memset is 0x5c8af0.
    "fuukan": EngineFacts(0x431AF0, 0xB1D1C, _FUUKAN_ACCESSORS, runtime_start=0x5C5E6A, version="4.72",
                          jumps=(0x401005, 0x40EB15)),
    # 天冥のコンキスタ, AGE 4.82J, dumped 2026-11-30 (a profile since the same day). Like 4.72 its AGE.EXE is not packed and
    # is linked incrementally. The ctx constructor at 0x427fa0 (4.72's prologue; the table fill 0xa98 bytes in) fills the
    # opcode table at ctx+0xa5abc (default handler 0x403c42's body; 568 handlers, to 0x39c). The C runtime starts at
    # operator new 0x520cef, 4.72's 0x5c5e6a instruction for instruction.
    "tenmei": EngineFacts(0x427FA0, 0xA5ABC, _TENMEI_ACCESSORS, runtime_start=0x520CEF, version="4.82J",
                          jumps=(0x401005, 0x40BCAD)),
    # 天結いラビリンスマイスター, AGE 4.85Q, dumped 2026-12-01 (a profile since the same day). Its AGE.EXE is packed, as
    # 4.60B's is, and the unpacked module is linked incrementally, as 4.72's and 4.82J's are (11,902 jumps). The ctx
    # constructor at 0x4315a0 fills the opcode table at ctx+0xa6bdc (lea edi, [esi+0xa6bdc]; mov ecx, 0x400; mov eax,
    # 0x403f1c, the default handler's jump; rep stosd at 0x432039). The C runtime starts at operator new 0x58cbcf, 4.82J's
    # 0x520cef with its calls' targets masked.
    "labyrinth": EngineFacts(0x4315A0, 0xA6BDC, _LABYRINTH_ACCESSORS, runtime_start=0x58CBCF, version="4.85Q",
                             jumps=(0x401005, 0x40F876)),
    # めいどいんばに～, ARCGameEngine 0.87D (SYS3), laid out from its MAIN.EXE 2026-12-25, which is not packed. The ctx
    # constructor at 0x401e10 fills 512 entries of 12 bytes at ctx+0x77520 with the default handler 0x406ee0, then stores
    # 145 handlers. The C runtime starts at operator delete 0x4242b0, before operator new; _CxxThrowException is
    # 0x424a3f.
    "maidinbunny": EngineFacts(0x401E10, 0x77520, _MAIDINBUNNY_ACCESSORS, runtime_start=0x4242B0, version="0.87D",
                               table_stride=12, table_slots=0x200, default_handler=0x406EE0,
                               no_return=(0x424A3F,), switches=True, literals_in_data=True,
                               inline_statics={0x436EA0: 0x407A50, 0x436E94: 0x4089E0, 0x436E90: 0x40B2A0,
                                               0x436E8C: 0x40B3F0}),
    # 戦女神2, AGE 3.37C (SYS3; the re-release's engine of 2007), dumped 2026-12-26. The ctx constructor at 0x40eba0 fills
    # 512 dwords at ctx+0x62694 with the default handler 0x411530 (mov ecx, 0x200; rep stosd at 0x40f29b), then stores
    # 303 handlers, 0x1 to 0x1d8, as SYS4's do. The C runtime starts at the operator new thunk 0x4685e0 (operator new
    # 0x4685e5, its loop over malloc and _callnewh).
    "bg2": EngineFacts(0x40EBA0, 0x62694, _BG2_ACCESSORS, runtime_start=0x4685E0, version="3.37C", table_slots=0x200),
    # 幻燐の姫将軍2, AGE 3.09H (SYS3), laid out from its AGE.EXE 2026-12-26, which is not packed. The ctx constructor at
    # 0x402ed0 fills 512 dwords at ctx+0x61e88 with the default handler 0x40c910 (mov ecx, 0x200; rep stosd at 0x403407),
    # then stores 277 handlers, 0x1 to 0x1c8. The C runtime starts at operator delete 0x460ec0, before the C++ library and
    # operator new 0x461965; _CxxThrowException is 0x461edd. Its compiler copies the integer read and write, the string
    # write and the string cell into some handlers.
    "pg2": EngineFacts(0x402ED0, 0x61E88, _PG2_ACCESSORS, runtime_start=0x460EC0, version="3.09H", table_slots=0x200,
                       no_return=(0x461EDD,), switches=True, literals_in_data=True,
                       inline_statics={0x48A1C4: 0x40D680, 0x48A1BC: 0x40EC90, 0x48A1AC: 0x4162B0,
                                       0x489570: 0x4187E0}),
    # 空帝戦騎, AGE 3.21F (SYS3), laid out from its AGE.EXE 2026-12-27, which is not packed. The ctx constructor at 0x402ef0
    # fills 512 dwords at ctx+0x62420 with the default handler 0x40de90 (mov ecx, 0x200; rep stosd at 0x403646), then
    # stores 285 handlers. The C runtime starts at operator delete 0x468520; operator new is 0x468e55 and
    # _CxxThrowException 0x4693cd. The compiler is 3.09H's, with the same four readers and writers copied into handlers.
    "kuutei": EngineFacts(0x402EF0, 0x62420, _KUUTEI_ACCESSORS, runtime_start=0x468520, version="3.21F", table_slots=0x200,
                          no_return=(0x4693CD,), switches=True, literals_in_data=True,
                          inline_statics={0x491784: 0x40ED90, 0x49177C: 0x410560, 0x49176C: 0x4183D0,
                                          0x490B20: 0x41B1F0}),
    # 冥色の隷姫, AGE 3.30D (SYS3), dumped 2026-12-27. The ctx constructor at 0x40d7d0 fills 512 dwords at ctx+0x624b8 with the
    # default handler 0x410080 (mov ecx, 0x200; rep stosd at 0x40de96), then stores 288 handlers, 0x1 to 0x1cd. The C
    # runtime starts at the operator new thunk 0x4624e0, as 3.37C's does, whose compiler this is.
    "reiki": EngineFacts(0x40D7D0, 0x624B8, _REIKI_ACCESSORS, runtime_start=0x4624E0, version="3.30D", table_slots=0x200),
    # 峰深き瀬にたゆたう唄, AGE 3.32I (SYS3), dumped 2026-12-27. The ctx constructor at 0x40da90 fills 512 dwords at ctx+0x624c4
    # with the default handler 0x4103a0 (mov ecx, 0x200; rep stosd at 0x40e17b), then stores 290 handlers, 0x1 to 0x1cf. The C
    # runtime starts at the operator new thunk 0x4633d0, as 3.30D's does.
    "tayuuta": EngineFacts(0x40DA90, 0x624C4, _TAYUUTA_ACCESSORS, runtime_start=0x4633D0, version="3.32I", table_slots=0x200),
    "mahosuku": EngineFacts(0x40D8A0, 0x624C0, _MAHOSUKU_ACCESSORS, runtime_start=0x4630E0, version="3.32A", table_slots=0x200),
    "kozukuri": EngineFacts(0x40E6D0, 0x62690, _KOZUKURI_ACCESSORS, runtime_start=0x466A10, version="3.35E", table_slots=0x200),
    # 百千の定にかわたれし剋, AGE 5.02 (SYS5), laid out from its AGE.exe 2026-12-28, which is not packed; it is linked for
    # 0x10c0000, and the dump is taken to 0x400000. The ctx constructor at 0x42cfd0 fills the opcode table at ctx+0xb8104. The
    # C runtime starts at operator new 0x55e12f, 4.85Q's 0x58cbcf with its calls' targets masked.
    "hyakusen": EngineFacts(0x42CFD0, 0xB8104, _HYAKUSEN_ACCESSORS, runtime_start=0x55E12F, version="5.02",
                            jumps=(0x401005, 0x40DE04)),
}


def engine_build(engine_id: str) -> Path:
    """Where an engine's derived outputs go: build/games/<id>/ for a profile, else build/engines/<id>/."""
    if engine_id in paths.available_profiles():
        return paths.SHARED_BUILD / "games" / engine_id
    return paths.ENGINES_BUILD / engine_id


def dump_path(engine_id: str) -> Path:
    facts = ENGINES.get(engine_id)
    directory = (paths.SHARED_BUILD / facts.dump if facts is not None and facts.dump
                 else engine_build(engine_id) / "engine-dump")
    candidate = directory / "range_00400000.bin"
    if candidate.is_file():
        return candidate
    raise FileNotFoundError(
        f"{engine_id}: no unpacked engine dump at {candidate}; run tools/frida/dump_engine.py")


class Image:
    """Capstone view over one flat dump based at IMAGE_BASE."""

    def __init__(self, data: bytes, jumps: tuple[int, int] | None = None, no_return: tuple[int, ...] = (),
                 switches: bool = False):
        import capstone
        from capstone import x86
        self.x86 = x86
        self.data = data
        self.jumps = jumps
        self.no_return = frozenset(no_return)
        self.switches = switches
        self.md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
        self.md.detail = True
        self._insns: dict = {}
        self._walks: dict = {}

    def contains(self, va: int) -> bool:
        return IMAGE_BASE < va < IMAGE_BASE + len(self.data)

    def insn(self, va: int):
        if va not in self._insns:
            offset = va - IMAGE_BASE
            self._insns[va] = next(self.md.disasm(self.data[offset:offset + 16], va), None)
        return self._insns[va]

    def body(self, entry: int) -> "Body":
        if entry not in self._walks:
            self._walks[entry] = Body(self, self.walk(entry))
        return self._walks[entry]

    def walk(self, entry: int) -> list:
        """Recursive descent over one function body: follow branches, not calls; stop at ret. A switch's cases are
        followed only in a build pinned so (EngineFacts.switches)."""
        seen: dict = {}
        work = [entry]
        while work and len(seen) < WALK_LIMIT:
            va = work.pop()
            run: list = []
            while va not in seen and self.contains(va):
                i = self.insn(va)
                if i is None:
                    break
                seen[va] = i
                run.append(i)
                if i.mnemonic in ("ret", "int3") or self.never_returns(i):
                    break
                if i.mnemonic.startswith("j"):
                    target = i.operands[0]
                    if target.type == self.x86.X86_OP_IMM:
                        work.append(target.imm)
                    elif self.switches and i.mnemonic == "jmp" and target.type == self.x86.X86_OP_MEM:
                        work += self.jump_table(i, run)
                    if i.mnemonic == "jmp":
                        break
                va = self.next_address(i)
        return [seen[key] for key in sorted(seen)]

    def never_returns(self, i) -> bool:
        return bool(self.no_return) and self.call_target(i) in self.no_return

    def jump_table(self, jmp, run: list, tables: list | None = None) -> list[int]:
        """Targets of ``jmp [index*4 + table]``, bounded by the run's ``cmp index, N`` when one guards it. Each table
        read (and the byte index table in front of a two-level switch) is appended to ``tables`` as [start, end)."""
        x86 = self.x86
        mem = jmp.operands[0].mem
        if mem.base != 0 or mem.index == 0 or mem.scale != 4 or not self.contains(mem.disp & 0xFFFFFFFF):
            return []
        index, count = mem.index, None
        recent = run[-8:-1][::-1]
        for k, i in enumerate(recent):
            ops = i.operands
            if (i.mnemonic == "movzx" and ops[0].type == x86.X86_OP_REG and ops[0].reg == index
                    and ops[1].type == x86.X86_OP_MEM and ops[1].mem.base != 0 and ops[1].size == 1
                    and self.contains(ops[1].mem.disp & 0xFFFFFFFF)):
                bound = self._bound(recent[k + 1:], ops[1].mem.base)
                if bound is not None:
                    start = (ops[1].mem.disp & 0xFFFFFFFF) - IMAGE_BASE
                    count = max(self.data[start:start + bound]) + 1
                    if tables is not None:
                        tables.append((start + IMAGE_BASE, start + IMAGE_BASE + bound))
                break
            if i.mnemonic == "cmp" and ops[0].type == x86.X86_OP_REG and ops[0].reg == index:
                count = self._bound(recent[k:], index)
                break
        start = (mem.disp & 0xFFFFFFFF) - IMAGE_BASE
        targets, read = [], 0
        for n in range(count if count is not None else TABLE_LIMIT):
            if start + 4 * n + 4 > len(self.data):
                break
            target = struct.unpack_from("<I", self.data, start + 4 * n)[0]
            if count is None and not abs(target - jmp.address) < 0x10000:
                break
            read = n + 1
            if self.contains(target):
                targets.append(target)
        if tables is not None and read:
            tables.append((mem.disp & 0xFFFFFFFF, (mem.disp & 0xFFFFFFFF) + 4 * read))
        return targets

    def _bound(self, recent: list, reg: int) -> int | None:
        x86 = self.x86
        for i in recent:
            ops = i.operands
            if (i.mnemonic == "cmp" and ops[0].type == x86.X86_OP_REG and ops[0].reg == reg
                    and ops[1].type == x86.X86_OP_IMM):
                return ops[1].imm + 1
        return None

    def resolve(self, va: int) -> int:
        """The function an incremental-link jump at va goes to (EngineFacts.jumps), else va."""
        if self.jumps is not None and self.jumps[0] <= va < self.jumps[1]:
            offset = va - IMAGE_BASE
            if self.data[offset] == 0xE9:
                return va + 5 + struct.unpack_from("<i", self.data, offset + 1)[0]
        return va

    def call_target(self, i) -> int | None:
        if i.mnemonic != "call" or i.operands[0].type != self.x86.X86_OP_IMM:
            return None
        return self.resolve(i.operands[0].imm)

    def next_address(self, i) -> int:
        """Where execution continues after i when it does not branch.

        A packed image (Kamidori's AGE 4.33G) calls each Windows API through `call rel32` into a stub outside the
        module, followed by one junk byte that the stub skips on return (docs/engine-re.md, "Kamidori engine
        builds"). Decoding resumes past that byte.
        """
        target = self.call_target(i)
        junk = 1 if target is not None and not self.contains(target) else 0
        return i.address + i.size + junk


def load_image(engine_id: str, facts: EngineFacts) -> Image:
    return Image(dump_path(engine_id).read_bytes(), facts.jumps, facts.no_return, facts.switches)


class Body:
    """One walked function in address order, with branch predecessors for backward scans."""

    def __init__(self, image: Image, insns: list):
        self.image = image
        self.insns = insns
        self.preds: dict[int, list[int]] = collections.defaultdict(list)
        for k, i in enumerate(insns):
            if i.mnemonic.startswith("j") and i.operands[0].type == image.x86.X86_OP_IMM:
                self.preds[i.operands[0].imm].append(k)

    def previous(self, k: int) -> int | None:
        """The instruction executed before k on the fall-through path, else its first branch source.

        MSVC hoists argument pushes above conditional branches, so a call that begins a branch
        target can take its arguments from the block that branched to it.
        """
        i = self.insns[k]
        if k > 0:
            prior = self.insns[k - 1]
            falls_through = (self.image.next_address(prior) == i.address
                             and prior.mnemonic not in ("jmp", "ret", "int3")
                             and not self.image.never_returns(prior))
            if falls_through:
                return k - 1
        sources = self.preds.get(i.address)
        return sources[0] if sources else None

    def backwards(self, k: int):
        """Instructions before k along one predecessor path, nearest first, within CALL_WINDOW."""
        for _ in range(CALL_WINDOW):
            k = self.previous(k)
            if k is None:
                return
            yield k


def register_value(image: Image, body: Body, k: int, reg: int) -> int | None:
    """Immediate held by ``reg`` at instruction k, from the nearest earlier write on its path."""
    x86 = image.x86
    for j in body.backwards(k):
        i = body.insns[j]
        if i.mnemonic == "call":
            return None
        _, written = i.regs_access()
        if reg not in written:
            continue
        ops = i.operands
        if i.mnemonic == "mov" and ops[1].type == x86.X86_OP_IMM:
            return ops[1].imm
        if i.mnemonic == "xor" and ops[0].type == ops[1].type == x86.X86_OP_REG and ops[0].reg == ops[1].reg:
            return 0
        return None
    return None


def stack_arguments(image: Image, body: Body, k: int) -> list[int | None]:
    """Arguments pushed for the call at k, first stack argument first (None = not constant)."""
    x86 = image.x86
    args: list[int | None] = []
    for j in body.backwards(k):
        i = body.insns[j]
        if i.mnemonic in ("call", "ret"):
            break
        if i.mnemonic != "push":
            continue
        op = i.operands[0]
        if op.type == x86.X86_OP_IMM:
            args.append(op.imm & 0xFFFFFFFF)
        elif op.type == x86.X86_OP_REG:
            args.append(register_value(image, body, j, op.reg))
        else:
            args.append(None)
    return args


def dispatch_table(image: Image, facts: EngineFacts) -> dict[int, int]:
    """Opcode -> handler from the constructor's immediate stores into the dispatch table."""
    if facts.table_stride != 4:
        return member_pointer_table(image, facts)
    x86 = image.x86
    table: dict[int, int] = {}
    default = None
    insns = image.walk(facts.constructor)
    for k, i in enumerate(insns):
        if i.mnemonic in ("rep stosd",) and k:
            for j in range(k - 1, max(-1, k - 8), -1):
                prior = insns[j]
                if (prior.mnemonic == "mov" and prior.operands[0].type == x86.X86_OP_REG
                        and prior.operands[0].reg == x86.X86_REG_EAX
                        and prior.operands[1].type == x86.X86_OP_IMM):
                    default = prior.operands[1].imm
                    break
        if i.mnemonic != "mov" or len(i.operands) != 2:
            continue
        dst, src = i.operands
        if dst.type != x86.X86_OP_MEM or src.type != x86.X86_OP_IMM:
            continue
        offset = dst.mem.disp - facts.table_offset
        if 0 <= offset < facts.table_slots * 4 and offset % 4 == 0 and image.contains(src.imm):
            table[offset // 4] = image.resolve(src.imm)
    default = image.resolve(default) if default is not None else None
    return {op: handler for op, handler in table.items() if handler != default}


def member_pointer_table(image: Image, facts: EngineFacts) -> dict[int, int]:
    """Opcode -> handler where the constructor stores member pointers through registers (0.87D): it takes an entry's
    address with `lea` and a handler with `mov reg, imm`, then stores one through the other, in a straight line after
    the loop that fills the table with the default handler."""
    x86 = image.x86
    registers: dict[int, tuple[str, int]] = {}        # register -> ("this", offset) or ("value", immediate)
    table: dict[int, int] = {}
    for i in image.walk(facts.constructor):
        ops = i.operands
        if i.mnemonic == "mov" and ops[0].type == x86.X86_OP_MEM and ops[0].size == 4 and not ops[0].mem.index:
            kind, base = registers.get(ops[0].mem.base, ("this", 0))
            source = ("value", ops[1].imm) if ops[1].type == x86.X86_OP_IMM else registers.get(ops[1].reg)
            offset = base + ops[0].mem.disp - facts.table_offset
            if (kind == "this" and source is not None and source[0] == "value" and image.contains(source[1])
                    and 0 <= offset < facts.table_slots * facts.table_stride and offset % facts.table_stride == 0):
                table[offset // facts.table_stride] = image.resolve(source[1])
            continue
        value = None
        if i.mnemonic == "mov" and ops[1].type == x86.X86_OP_IMM:
            value = ("value", ops[1].imm)
        elif i.mnemonic == "lea" and not ops[1].mem.index and ops[1].mem.base not in registers:
            value = ("this", ops[1].mem.disp)
        for register in i.regs_access()[1]:
            registers.pop(register, None)
        if i.mnemonic == "call":
            for register in (x86.X86_REG_EAX, x86.X86_REG_ECX, x86.X86_REG_EDX):
                registers.pop(register, None)
        if value is not None:
            registers[ops[0].reg] = value
    return {op: handler for op, handler in table.items() if handler != facts.default_handler}


def inline_access(image: Image, facts: EngineFacts, body: Body, k: int) -> dict | None:
    """The operand access of an accessor compiled into the function at instruction k, which stores the operand's
    address (the pc plus 8 for each operand) in the accessor's static, or None."""
    x86 = image.x86
    i = body.insns[k]
    if not facts.inline_statics or i.mnemonic != "mov" or i.operands[0].type != x86.X86_OP_MEM:
        return None
    memory, source = i.operands[0].mem, i.operands[1]
    accessor = facts.accessors.get(facts.inline_statics.get(memory.disp & 0xFFFFFFFF, 0))
    if accessor is None or memory.base or memory.index or source.type != x86.X86_OP_REG:
        return None
    index = None
    for j in body.backwards(k):
        written = body.insns[j]
        if source.reg not in written.regs_access()[1]:
            continue
        offset = None
        if written.mnemonic == "add" and written.operands[1].type == x86.X86_OP_IMM:
            offset = written.operands[1].imm
        elif written.mnemonic == "lea" and not written.operands[1].mem.index:
            offset = written.operands[1].mem.disp
        if offset is not None and offset > 0 and offset % 8 == 0:
            index = offset // 8
        break
    return {"arg": index, "access": accessor.access, "accessor": accessor.name + " (inline)", "site": f"0x{i.address:x}"}


def accesses(image: Image, accessors: dict[int, Accessor], entry: int,
             depth: int = 0, visiting: frozenset = frozenset(), facts: EngineFacts | None = None) -> list[dict]:
    """Every accessor call reachable from ``entry`` (up to MAX_DEPTH callee levels), and every copy of an accessor
    compiled into a function on the way when ``facts`` names their statics."""
    found: list[dict] = []
    body = image.body(entry)
    insns = body.insns
    for k, i in enumerate(insns):
        if facts is not None:
            copy = inline_access(image, facts, body, k)
            if copy is not None:
                found.append({**copy, "depth": depth, "via": None if depth == 0 else f"0x{entry:x}"})
                continue
        target = image.call_target(i)
        if target is None:
            continue
        accessor = accessors.get(target)
        if accessor is not None:
            args = stack_arguments(image, body, k)
            index = args[accessor.index_arg - 1] if len(args) >= accessor.index_arg else None
            found.append({"arg": index, "access": accessor.access, "accessor": accessor.name,
                          "site": f"0x{i.address:x}", "depth": depth,
                          "via": None if depth == 0 else f"0x{entry:x}"})
        elif depth < MAX_DEPTH and image.contains(target) and target not in visiting:
            found += accesses(image, accessors, target, depth + 1, visiting | {entry}, facts)
    return found


def contracts(found: list[dict], argc: int | None) -> tuple[dict[int, list[str]], list[dict]]:
    """Fold accessor calls into {operand index: sorted access kinds} plus unresolved calls."""
    by_arg: dict[int, set[str]] = collections.defaultdict(set)
    unresolved = []
    for record in found:
        index = record["arg"]
        if isinstance(index, int) and 1 <= index <= (argc if argc is not None else 64):
            by_arg[index].add(record["access"])
        else:
            unresolved.append(record)
    return ({index: sorted(kinds, key=ACCESS_KINDS.index) for index, kinds in sorted(by_arg.items())},
            unresolved)


def load_opcode_argc() -> dict[int, int]:
    data = json.loads((paths.SHARED_BUILD / "opcodes.json").read_text(encoding="utf-8"))
    return {int(entry["op"], 16): int(entry["argc"]) for entry in data["opcodes"]}


def corpus_census(profile_id: str) -> dict[int, list[dict[int, int]]]:
    """Per opcode, one operand-type histogram per operand position, from ``Ome.Cli catalog-scan``'s report. A game
    being added has no opcode table to scan with until its access contracts are applied, so its census comes from
    ``Ome.Cli intake``'s report, kept beside it as ``intake.json`` (docs/adding-a-game.md, step 3)."""
    path = paths.SHARED_BUILD / "games" / profile_id / "catalog-opcode-coverage.json"
    if not path.is_file():
        path = path.with_name("intake.json")
        if not path.is_file():
            raise SystemExit(f"{path.parent}: no catalog-opcode-coverage.json (Ome.Cli catalog-scan) and no "
                             f"intake.json (Ome.Cli intake --output)")
    report = json.loads(path.read_text(encoding="utf-8"))
    census = report.get("operand_type_occurrences")
    if census is None:
        raise SystemExit(f"{path}: no operand_type_occurrences; rerun Ome.Cli catalog-scan or intake")
    return {int(op, 16): [{int(t, 16): n for t, n in position.items()} for position in positions]
            for op, positions in census.items()}


IMMEDIATE_TYPES = {0x0, 0x1, 0x2}           # integer, float, inline string literal
STORE_KINDS = {"write", "write-string", "write-float", "bind", "address", "string-cell",
               "ref-slot", "cell"}


def corpus_findings(opcodes: dict[int, dict], census: dict[int, list[dict[int, int]]]) -> dict:
    """Contradictions and gaps between native access and observed operand types."""
    literal_stores, silent = [], []
    for op, positions in sorted(census.items()):
        record = opcodes.get(op)
        if record is None:
            continue
        for index, types in enumerate(positions, start=1):
            kinds = set(record["args"].get(str(index), []))
            literal = sum(n for t, n in types.items() if t in IMMEDIATE_TYPES)
            if kinds and kinds <= STORE_KINDS and literal:
                literal_stores.append({"op": f"0x{op:x}", "arg": index, "kinds": sorted(kinds),
                                       "literal_occurrences": literal})
            if not kinds:
                silent.append({"op": f"0x{op:x}", "arg": index,
                               "types": {f"0x{t:x}": n for t, n in types.items()}})
    return {"literal_operand_in_store_position": literal_stores,
            "operand_without_native_access": silent}


def align_accessors(profile_id: str, reference: str = REFERENCE_PROFILE) -> dict[int, collections.Counter]:
    """Map a revision's accessor VAs by aligning its handlers with the reference image's."""
    ref_facts, facts = ENGINES[reference], ENGINES[profile_id]
    ref, image = load_image(reference, ref_facts), load_image(profile_id, facts)
    ref_table, table = dispatch_table(ref, ref_facts), dispatch_table(image, facts)

    def calls(img: Image, entry: int) -> list[tuple[int, tuple]]:
        body = img.body(entry)
        insns = body.insns
        return [(img.call_target(i), tuple(stack_arguments(img, body, k)[:2]))
                for k, i in enumerate(insns) if img.call_target(i) is not None]

    votes: dict[int, collections.Counter] = collections.defaultdict(collections.Counter)
    for op in sorted(set(ref_table) & set(table)):
        ref_calls, calls_here = calls(ref, ref_table[op]), calls(image, table[op])
        if len(ref_calls) != len(calls_here):
            continue
        for (ref_target, ref_args), (target, args) in zip(ref_calls, calls_here):
            accessor = ref_facts.accessors.get(ref_target)
            if accessor is not None and ref_args == args:
                votes[target][accessor.name] += 1
    return votes


def registry_contracts(model: M.Model, reports: dict[str, dict]) -> dict[int, dict[int, dict[str, list]]]:
    """{op: {operand: {abi: kinds}}} for every observed opcode, from per-profile reports."""
    plan: dict[int, dict[int, dict[str, list]]] = {}
    missing = []
    for op, oc in sorted(model.opcodes.items()):
        if not oc.observed_by or oc.argc == 0:
            continue
        per_arg: dict[int, dict[str, list]] = collections.defaultdict(dict)
        for profile_id, report in sorted(reports.items()):
            abi = model.observations[profile_id].engine_abi_id
            record = report["opcodes"].get(f"0x{op:x}")
            used = profile_id in oc.observed_by
            if record is None:
                if used:
                    missing.append(f"0x{op:x}: no {abi} handler")
                continue
            if not used and not (record["args"] or record["calls"] or record["unresolved_calls"]
                                 or (profile_id, op) in EMPTY_HANDLERS):
                continue        # the build emptied the handler and its scripts never use it: no contract to state
            argc = oc.argc
            if (profile_id, op) in SHORTER_INSTRUCTIONS:
                if used:
                    raise SystemExit(f"{profile_id} 0x{op:x}: SHORTER_INSTRUCTIONS names an opcode its scripts use")
                argc = SHORTER_INSTRUCTIONS[(profile_id, op)][0]
            for index in range(1, argc + 1):
                kinds = record["args"].get(str(index))
                if kinds is None and (op, index) in VERIFIED_IGNORED:
                    kinds = ["ignored"]
                if kinds is None and (profile_id, op) in EMPTY_HANDLERS:
                    if record["calls"] or record["unresolved_calls"]:
                        raise SystemExit(f"{profile_id} 0x{op:x}: EMPTY_HANDLERS names a handler that calls accessors")
                    kinds = ["ignored"]
                if kinds is None and (op, index) in SWITCH_CASES:
                    kinds = list(SWITCH_CASES[(op, index)])
                if kinds is None:
                    missing.append(f"0x{op:x} operand {index}: no {abi} native access")
                    continue
                # Two builds can run scripts of one ABI (3.30D and 3.32I run SYS3324): its contract holds for both.
                if per_arg[index].get(abi, list(kinds)) != list(kinds):
                    missing.append(f"0x{op:x} operand {index}: {profile_id} has {list(kinds)} where another build of {abi} "
                                   f"has {per_arg[index][abi]}")
                    continue
                per_arg[index][abi] = list(kinds)
        plan[op] = dict(per_arg)
    if missing:
        raise SystemExit("cannot apply; resolve these first:\n  " + "\n  ".join(missing))
    return plan


def _render_access(by_abi: dict[str, list]) -> str:
    def kinds(values: list) -> str:
        return "[" + ", ".join(f'"{value}"' for value in values) + "]"
    distinct = {tuple(values) for values in by_abi.values()}
    if len(distinct) == 1:
        return f"access = {kinds(next(iter(by_abi.values())))}"
    pairs = ", ".join(f"{abi} = {kinds(values)}" for abi, values in sorted(by_abi.items()))
    return f"access_by_abi = {{ {pairs} }}"


def apply_to_registry(text: str, plan: dict[int, dict[int, dict[str, list]]],
                      census: dict[int, dict[int, set[int]]]) -> str:
    """Rewrite access lines in opcodes.toml text; append operand entries an opcode lacks.

    Only `access`/`access_by_abi` lines inside the `[[opcode.semantics.args]]` blocks of an opcode
    the plan covers are owned by this function; every other line is preserved byte-for-byte and in
    its place, the access lines of an opcode no script uses (read by hand) among them. A contract
    takes the place of the access line it replaces, and an operand entry without one gets it at its end.
    """
    lines = text.split("\n")
    out: list[str] = []
    op = None
    arg_index = None
    seen_args: dict[int, set[int]] = collections.defaultdict(set)
    pending_insert: tuple[int, int] | None = None   # (op, operand) whose access line is still due

    def flush_record_tail():
        """Append operand entries the finished opcode record lacks."""
        if op is None or op not in plan:
            return
        absent = sorted(set(plan[op]) - seen_args[op])
        if not absent:
            return
        while out and out[-1] == "":
            out.pop()
        for index in absent:
            types = ", ".join(f'"{TYPE_NAMES.get(t, f"t{t:#x}")}"'
                              for t in sorted(census.get(op, {}).get(index, ())))
            out.extend(["", "[[opcode.semantics.args]]", f"i = {index}", 'role = ""',
                        f"observed_types = [{types}]", _render_access(plan[op][index])])
        out.append("")

    def emit_due():
        nonlocal pending_insert
        if pending_insert is not None:
            owner, index = pending_insert
            if index in plan.get(owner, {}):
                out.append(_render_access(plan[owner][index]))
            pending_insert = None

    for line in lines:
        stripped = line.strip()
        if stripped.startswith("[") and stripped != "[[opcode.semantics.args]]":
            emit_due()
            arg_index = None
            if stripped == "[[opcode]]" or stripped == "[[observation]]" or stripped == "[[abi_layer]]":
                flush_record_tail()
                op = None
        elif stripped == "[[opcode.semantics.args]]":
            emit_due()
        if stripped == "[[opcode.semantics.args]]":
            arg_index = 0
            out.append(line)
            continue
        if op is None and stripped.startswith("op = ") and arg_index is None:
            op = int(stripped.split("=", 1)[1].strip(), 0)
        if arg_index == 0 and stripped.startswith("i = "):
            arg_index = int(stripped.split("=", 1)[1].strip())
            seen_args[op].add(arg_index)
            pending_insert = (op, arg_index)
            out.append(line)
            continue
        if arg_index and (stripped.startswith("access = ") or stripped.startswith("access_by_abi = ")):
            if op in plan:
                emit_due()                               # the new contract in the old one's place
                continue
            pending_insert = None                        # no report covers the opcode: its line stays
        if arg_index and stripped == "":
            emit_due()
            arg_index = None
        out.append(line)
    emit_due()
    flush_record_tail()
    return "\n".join(out)


def build(profile_id: str) -> dict:
    facts = ENGINES[profile_id]
    if not facts.accessors:
        raise SystemExit(f"{profile_id}: accessors not pinned; run --align-accessors and record them")
    path = dump_path(profile_id)
    data = path.read_bytes()
    image = Image(data, facts.jumps, facts.no_return, facts.switches)
    argc = load_opcode_argc()
    table = dispatch_table(image, facts)
    opcodes = {}
    for op, handler in sorted(table.items()):
        found = accesses(image, facts.accessors, handler, facts=facts if facts.inline_statics else None)
        by_arg, unresolved = contracts(found, argc.get(op))
        loop = LOOP_INDEXED.get((profile_id, op))
        if loop is not None:
            iterations, hand_read = loop
            walked = collections.Counter({kind: count * iterations for kind, count in
                                          collections.Counter(record["access"] for record in unresolved).items()})
            expected = collections.Counter(kind for kinds in hand_read.values() for kind in kinds)
            if walked != expected:
                raise SystemExit(f"{profile_id} op 0x{op:x}: LOOP_INDEXED expects {dict(expected)}, but the walk "
                                 f"leaves {dict(walked)} unresolved; read the handler again")
            by_arg = {**by_arg, **{index: list(kinds) for index, kinds in hand_read.items()}}
            by_arg = dict(sorted(by_arg.items()))
            unresolved = []
        for index, kinds in HAND_READ.get((profile_id, op), {}).items():
            by_arg[index] = sorted({*by_arg.get(index, []), *kinds}, key=ACCESS_KINDS.index)
        opcodes[op] = {
            "handler": f"0x{handler:x}",
            "argc": argc.get(op),
            "args": {str(index): kinds for index, kinds in by_arg.items()},
            "unresolved_calls": unresolved,
            "calls": found,
        }
    return {
        "generated_by": "tools/operand_access.py",
        "profile_id": profile_id,
        "engine_dump": str(path.relative_to(paths.REPO)).replace("\\", "/"),
        "engine_dump_sha256": hashlib.sha256(data).hexdigest(),
        "constructor": f"0x{facts.constructor:x}",
        "table_offset": f"0x{facts.table_offset:x}",
        "accessors": {f"0x{va:x}": {"access": a.access, "index_arg": a.index_arg, "name": a.name}
                      for va, a in sorted(facts.accessors.items())},
        "handler_count": len(table),
        "opcodes": {f"0x{op:x}": record for op, record in opcodes.items()},
    }


def apply_main(check: bool = False) -> int:
    toml_path = paths.VM_MAP / "opcodes.toml"
    model = M.load(toml_path)
    reports, census = {}, collections.defaultdict(lambda: collections.defaultdict(set))
    for profile_id in model.observations:
        report_path = paths.SHARED_BUILD / "games" / profile_id / "operand-access.json"
        if not report_path.is_file():
            raise SystemExit(f"{report_path}: missing; run operand_access.py --game {profile_id}")
        reports[profile_id] = json.loads(report_path.read_text(encoding="utf-8"))
        for op, positions in corpus_census(profile_id).items():
            for index, types in enumerate(positions, start=1):
                census[op][index].update(types)
    plan = registry_contracts(model, reports)
    text = toml_path.read_bytes().decode("utf-8")
    updated = apply_to_registry(text, plan, census)
    if check:
        diff = [line for line in difflib.unified_diff(text.splitlines(), updated.splitlines(), lineterm="", n=0)
                if line[:1] in "+-" and not line.startswith(("+++", "---"))]
        print(f"check: {len(plan)} observed opcodes; the registry's access contracts "
              + ("match the reports" if text == updated else f"differ from the reports ({len(diff)} lines); "
                 "run --apply"))
        for line in diff[:20]:
            print("  " + line)
        return 0 if text == updated else 1
    toml_path.write_bytes(updated.encode("utf-8"))   # keep the registry LF on Windows
    errors, _ = M.lint(M.load(toml_path))
    access_errors = [error for error in errors if "access" in error or "operand" in error]
    differing = sum(1 for args in plan.values() for by_abi in args.values()
                    if len({tuple(v) for v in by_abi.values()}) > 1)
    print(f"apply: {len(plan)} observed opcodes, "
          f"{sum(len(args) for args in plan.values())} operands ({differing} revision-specific) "
          f"-> {toml_path}; access lint errors={len(access_errors)}")
    for error in access_errors[:20]:
        print("  error:", error)
    return 1 if access_errors else 0


def main(argv=None) -> int:
    parser = argparse.ArgumentParser(description=__doc__.split("\n\n")[0])
    parser.add_argument("--check-corpus", action="store_true",
                        help="cross-check against the catalog-scan operand census")
    parser.add_argument("--align-accessors", action="store_true",
                        help="propose this revision's accessor VAs by aligning with the reference image")
    parser.add_argument("--apply", action="store_true",
                        help="write access contracts from every profile's report into vm-map/opcodes.toml")
    parser.add_argument("--check", action="store_true",
                        help="report whether --apply would change vm-map/opcodes.toml, and write nothing")
    parser.add_argument("--output", type=Path, default=None)
    parser.add_argument("--engine", choices=sorted(ENGINES),
                        help="an engine dump other than the selected profile's (ENGINES key)")
    parser.add_argument("--align-to", default=REFERENCE_PROFILE, choices=sorted(ENGINES),
                        help="the image --align-accessors aligns against (default himegari)")
    args = parser.parse_args(argv)
    if args.apply or args.check:
        return apply_main(check=args.check)
    profile_id = args.engine or paths.CONTEXT.profile_id
    if profile_id not in ENGINES:
        raise SystemExit(f"{profile_id}: no engine facts recorded in tools/operand_access.py")

    if args.align_accessors:
        for va, names in sorted(align_accessors(profile_id, args.align_to).items()):
            total = sum(names.values())
            name, count = names.most_common(1)[0]
            print(f"0x{va:x}  {name:36s} {count}/{total} aligned handler calls")
        return 0

    report = build(profile_id)
    if args.check_corpus:
        census = corpus_census(profile_id)
        used = {int(op, 16): rec for op, rec in report["opcodes"].items() if int(op, 16) in census}
        report["corpus_findings"] = corpus_findings(used, census)
        report["corpus_unmapped_opcodes"] = sorted(
            f"0x{op:x}" for op in census if f"0x{op:x}" not in report["opcodes"])
    output = args.output or engine_build(profile_id) / "operand-access.json"
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(report, indent=1, ensure_ascii=False) + "\n", encoding="utf-8")
    unresolved = sum(len(r["unresolved_calls"]) for r in report["opcodes"].values())
    print(f"operand-access: profile={profile_id} handlers={report['handler_count']} "
          f"unresolved_calls={unresolved} -> {output}")
    if args.check_corpus:
        findings = report["corpus_findings"]
        print(f"  corpus: literal-in-store={len(findings['literal_operand_in_store_position'])} "
              f"no-native-access={len(findings['operand_without_native_access'])} "
              f"unmapped-opcodes={report['corpus_unmapped_opcodes']}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
