from __future__ import annotations
import re
def _guess_language_from_token(token: str) -> Optional[str]:
    t = token.lower()
    if t.endswith((".cpp", ".cxx", ".cc", ".c++", ".cp")):
        return "CXX"
    if t.endswith(".c"):
        return "C"
    return None


def _extract_from_ninja(build_dir: Path) -> Tuple[Set[str], Set[str], Set[str], Set[str], Set[str]]:
    ninja_file = build_dir / "build.ninja"
    if not ninja_file.exists():
        return set(), set(), set(), set(), set()

    arch_flags: Set[str] = set()
    c_compile_flags: Set[str] = set()
    cxx_compile_flags: Set[str] = set()
    defines: Set[str] = set()
    includes: Set[str] = set()

    lines = ninja_file.read_text(encoding="utf-8", errors="ignore").splitlines()
    i = 0
    while i < len(lines):
        line = lines[i]
        stripped = line.strip()
        if not stripped.startswith("build ") or ":" not in stripped:
            i += 1
            continue

        # e.g. build xxx.obj: C_COMPILER__target ...
        after_colon = stripped.split(":", 1)[1].strip()
        if not after_colon:
            i += 1
            continue
        parts = after_colon.split()
        if not parts:
            i += 1
            continue

        rule = parts[0]
        lang: Optional[str] = None
        if rule.startswith("CXX_COMPILER"):
            lang = "CXX"
        elif rule.startswith("C_COMPILER"):
            lang = "C"
        else:
            # 兜底：从源文件后缀推断
            for p in parts[1:]:
                g = _guess_language_from_token(p)
                if g:
                    lang = g
                    break

        flags_line = ""
        defines_line = ""
        includes_line = ""

        j = i + 1
        while j < len(lines) and lines[j].startswith("  "):
            kv = lines[j].strip()
            if kv.startswith("FLAGS = "):
                flags_line = kv[len("FLAGS = "):]
            elif kv.startswith("DEFINES = "):
                defines_line = kv[len("DEFINES = "):]
            elif kv.startswith("INCLUDES = "):
                includes_line = kv[len("INCLUDES = "):]
            j += 1

        if lang and (flags_line or defines_line or includes_line):
            merged = []
            if flags_line:
                merged.extend(_split_command(flags_line))
            if defines_line:
                merged.extend(_split_command(defines_line))
            if includes_line:
                merged.extend(_split_command(includes_line))

            a, c, d, inc = _extract_flags_from_tokens(merged, build_dir)
            arch_flags.update(a)
            defines.update(d)
            includes.update(inc)
            if lang == "CXX":
                cxx_compile_flags.update(c)
            else:
                c_compile_flags.update(c - CXX_ONLY_FLAGS)

        i = j

    return arch_flags, c_compile_flags, cxx_compile_flags, defines, includes

"""
Generate a reusable Stage-2 CMake fragment from Stage-1 build artifacts.

The script scans the Stage-1 build directory (prefer compile_commands.json),
extracts architecture flags, include paths, and preprocessor definitions,
and writes a CMake file that can be included by sdk/CMakeLists.txt.
"""

import argparse
import json
import shlex
import shutil
from pathlib import Path
from typing import Dict, Iterable, List, Optional, Set, Tuple


ARCH_FLAG_PREFIXES = (
    "-mcpu=",
    "-march=",
    "-mfpu=",
    "-mfloat-abi=",
    "-mthumb",
    "-mabi=",
)

COMPILE_FLAG_PREFIXES = (
    "-ffunction-sections",
    "-fdata-sections",
    "-fshort-enums",
    "-fno-",
    "-funwind-tables",
    "-fasynchronous-unwind-tables",
    "-fvisibility=",
    "-O",
    "-g",
)

# Flags that are only meaningful in C++ and must NOT be placed in C compile flags.
CXX_ONLY_FLAGS: frozenset = frozenset({
    "-fno-rtti",
    "-fno-exceptions",
    "-fno-threadsafe-statics",
})

UNWIND_WRAP_SYMBOLS = (
    "_Unwind_RaiseException",
    "_Unwind_Resume",
    "_Unwind_ForcedUnwind",
    "_Unwind_Complete",
    "_Unwind_DeleteException",
    "_Unwind_GetRegionStart",
    "_Unwind_GetLanguageSpecificData",
    "_Unwind_VRS_Get",
    "_Unwind_VRS_Set",
    "_Unwind_VRS_Pop",
    "__gnu_unwind_frame",
    "__aeabi_unwind_cpp_pr0",
    "__aeabi_unwind_cpp_pr1",
    "__aeabi_unwind_cpp_pr2",
)

UNSAFE_DEFINES_EXACT = {
    "__ASSEMBLY__",
}

UNSAFE_DEFINES_PREFIXES = (
    "main=",
)


# 自动扫描 ICS NativeAOT user libs 目录下所有 .a 文件
def _find_all_static_libs(user_libs_dir: Path) -> list[str]:
    return sorted([
        f.name for f in user_libs_dir.glob("*.a") if f.is_file()
    ])


def _norm_path(p: str, base: Path) -> str:
    p = p.strip().strip('"')
    if not p:
        return p
    path = Path(p)
    if not path.is_absolute():
        path = (base / path).resolve()
    return str(path)


def _split_command(cmd: str) -> List[str]:
    # posix=False keeps Windows path behavior.
    try:
        return shlex.split(cmd, posix=False)
    except ValueError:
        # Fallback: very rare malformed command line.
        return cmd.split()


def _extract_flags_from_tokens(tokens: List[str], cwd: Path) -> Tuple[Set[str], Set[str], Set[str], Set[str]]:
    arch_flags: Set[str] = set()
    compile_flags: Set[str] = set()
    defines: Set[str] = set()
    includes: Set[str] = set()

    i = 0
    while i < len(tokens):
        t = tokens[i]

        if t == "-D" and i + 1 < len(tokens):
            defines.add(tokens[i + 1])
            i += 2
            continue
        if t.startswith("-D") and len(t) > 2:
            defines.add(t[2:])
            i += 1
            continue

        if t == "-I" and i + 1 < len(tokens):
            includes.add(_norm_path(tokens[i + 1], cwd))
            i += 2
            continue
        if t.startswith("-I") and len(t) > 2:
            includes.add(_norm_path(t[2:], cwd))
            i += 1
            continue

        if t == "-isystem" and i + 1 < len(tokens):
            includes.add(_norm_path(tokens[i + 1], cwd))
            i += 2
            continue
        if t.startswith("-isystem") and len(t) > len("-isystem"):
            includes.add(_norm_path(t[len("-isystem"):], cwd))
            i += 1
            continue

        if t in ("-c", "-o", "-MF", "-MT", "-MQ", "-x"):
            i += 2
            continue

        if t.endswith((".c", ".cc", ".cpp", ".cxx", ".S", ".s", ".o")):
            i += 1
            continue

        if any(t.startswith(p) for p in ARCH_FLAG_PREFIXES):
            arch_flags.add(t)
            i += 1
            continue

        if any(t.startswith(p) for p in COMPILE_FLAG_PREFIXES):
            compile_flags.add(t)
            i += 1
            continue

        i += 1

    return arch_flags, compile_flags, defines, includes


def _extract_from_compile_commands(build_dir: Path) -> Tuple[Set[str], Set[str], Set[str], Set[str], Set[str]]:
    compile_db = build_dir / "compile_commands.json"
    if compile_db.exists():
        data = json.loads(compile_db.read_text(encoding="utf-8"))
        arch_flags: Set[str] = set()
        c_compile_flags: Set[str] = set()
        cxx_compile_flags: Set[str] = set()
        defines: Set[str] = set()
        includes: Set[str] = set()

        for entry in data:
            directory = Path(entry.get("directory") or build_dir)
            if "arguments" in entry and isinstance(entry["arguments"], list):
                tokens = [str(x) for x in entry["arguments"]]
            else:
                tokens = _split_command(entry.get("command", ""))

            a, c, d, inc = _extract_flags_from_tokens(tokens, directory)
            arch_flags.update(a)
            defines.update(d)
            includes.update(inc)

            file_token = str(entry.get("file") or "")
            lang = _guess_language_from_token(file_token)
            if not lang:
                for t in tokens:
                    guessed = _guess_language_from_token(str(t))
                    if guessed:
                        lang = guessed
                        break
            if lang == "CXX":
                cxx_compile_flags.update(c)
            else:
                c_compile_flags.update(c - CXX_ONLY_FLAGS)

        return arch_flags, c_compile_flags, cxx_compile_flags, defines, includes
    # fallback: ninja
    return _extract_from_ninja(build_dir)


def _extract_arch_flags_from_linktxt(build_dir: Path) -> Set[str]:
    results: Set[str] = set()
    candidates = list(build_dir.glob("**/nuttx.dir/link.txt"))
    if not candidates:
        candidates = list(build_dir.glob("**/link.txt"))

    for link_txt in candidates[:10]:
        content = link_txt.read_text(encoding="utf-8", errors="ignore")
        tokens = _split_command(content)
        for t in tokens:
            if any(t.startswith(p) for p in ARCH_FLAG_PREFIXES):
                results.add(t)
    return results


def _to_sorted_list(values: Iterable[str]) -> List[str]:
    return sorted({v for v in values if v})


def _emit_list_cmake(lines: List[str], var_name: str, values: List[str]) -> None:
    lines.append(f"set({var_name}")
    for v in values:
        escaped = v.replace("\\", "/").replace('"', '\\"')
        lines.append(f'    "{escaped}"')
    lines.append(")")
    lines.append("")


def _is_relative_to(path: Path, root: Path) -> bool:
    try:
        path.relative_to(root)
        return True
    except ValueError:
        return False


def _copy_include_tree(src: Path, dst: Path) -> int:
    if not src.exists():
        return 0
    if dst.exists():
        shutil.rmtree(dst)
    shutil.copytree(src, dst)
    return sum(1 for p in dst.rglob("*") if p.is_file())


def _prepare_user_libs_headers(
    user_libs_dir: Path,
    build_dir: Path,
    nuttx_dir: Path,
    apps_dir: Path,
) -> Dict[str, Path]:
    user_libs_include = user_libs_dir / "include"
    user_libs_include.mkdir(parents=True, exist_ok=True)

    mapping = {
        "nuttx": (nuttx_dir / "include", user_libs_include / "nuttx"),
        "nuttx_build": (build_dir / "include", user_libs_include / "nuttx_build"),
        "apps": (apps_dir / "include", user_libs_include / "apps"),
    }

    copied_stats = {}
    for key, (src, dst) in mapping.items():
        copied_stats[key] = _copy_include_tree(src, dst)

    print("[INFO] ICS NativeAOT user libs 头文件复制完成:")
    for key, count in copied_stats.items():
        print(f"  - {key}: {count} files")

    return {
        "nuttx_src": mapping["nuttx"][0],
        "nuttx_dst": mapping["nuttx"][1],
        "nuttx_build_src": mapping["nuttx_build"][0],
        "nuttx_build_dst": mapping["nuttx_build"][1],
        "apps_src": mapping["apps"][0],
        "apps_dst": mapping["apps"][1],
    }


def _map_include_to_user_libs(
    include_path: str,
    roots: Dict[str, Path],
    user_libs_dir: Path,
) -> Optional[str]:
    p = Path(include_path).resolve()

    if _is_relative_to(p, roots["nuttx_build_src"]):
        rel = p.relative_to(roots["nuttx_build_src"]).as_posix()
        suffix = "" if rel == "." else f"/{rel}"
        return f"${{ICS_NATIVEAOT_USER_LIBS}}/include/nuttx_build{suffix}"

    if _is_relative_to(p, roots["nuttx_src"]):
        rel = p.relative_to(roots["nuttx_src"]).as_posix()
        suffix = "" if rel == "." else f"/{rel}"
        return f"${{ICS_NATIVEAOT_USER_LIBS}}/include/nuttx{suffix}"

    if _is_relative_to(p, roots["apps_src"]):
        rel = p.relative_to(roots["apps_src"]).as_posix()
        suffix = "" if rel == "." else f"/{rel}"
        return f"${{ICS_NATIVEAOT_USER_LIBS}}/include/apps{suffix}"

    return None


def _sanitize_defines(defines: Iterable[str]) -> List[str]:
    filtered: Set[str] = set()
    for d in defines:
        if d in UNSAFE_DEFINES_EXACT:
            continue
        if any(d.startswith(prefix) for prefix in UNSAFE_DEFINES_PREFIXES):
            continue
        filtered.add(d)
    return _to_sorted_list(filtered)


def generate_cmake(
    build_dir: Path,
    output: Path,
    user_libs_dir: Path,
    nuttx_dir: Path,
    apps_dir: Path,
) -> None:
    arch_flags, c_compile_flags, cxx_compile_flags, defines, includes = _extract_from_compile_commands(build_dir)
    arch_flags.update(_extract_arch_flags_from_linktxt(build_dir))

    roots = _prepare_user_libs_headers(user_libs_dir=user_libs_dir, build_dir=build_dir, nuttx_dir=nuttx_dir, apps_dir=apps_dir)

    mapped_includes: Set[str] = set()
    for inc in includes:
        mapped = _map_include_to_user_libs(inc, roots, user_libs_dir)
        if mapped:
            mapped_includes.add(mapped)

    # 为分发包补充基础 include 根目录（运行期从 ICS_NATIVEAOT_USER_LIBS 查找）
    mapped_includes.add("${ICS_NATIVEAOT_USER_LIBS}/include/nuttx")
    mapped_includes.add("${ICS_NATIVEAOT_USER_LIBS}/include/nuttx_build")
    mapped_includes.add("${ICS_NATIVEAOT_USER_LIBS}/include/apps")

    arch_flags_l = _to_sorted_list(arch_flags)
    c_compile_flags_l = _to_sorted_list(c_compile_flags)
    cxx_compile_flags_l = _to_sorted_list(cxx_compile_flags)
    defines_l = _sanitize_defines(defines)
    includes_l = _to_sorted_list(mapped_includes)
    unwind_wrap_link_flags_l = [f"-Wl,--wrap={sym}" for sym in UNWIND_WRAP_SYMBOLS]
    pal_library_names = _find_all_static_libs(user_libs_dir)
    pal_libraries_l = [
        f"${{ICS_NATIVEAOT_USER_LIBS}}/{name}"
        for name in pal_library_names
    ]

    lines: List[str] = []
    lines.append("# Auto-generated by gen_ics_nativeaot_user_cmake.py")
    lines.append("# Source build dir: {}".format(str(build_dir).replace("\\", "/")))
    lines.append("# Standalone ICS NativeAOT user CMake file. You can edit target name/sources/options as needed.")
    lines.append("cmake_minimum_required(VERSION 3.16)")
    lines.append("project(IcsNativeAotUserImage C CXX)")
    lines.append("set(ICS_NATIVEAOT_USER_LIBS \"\" CACHE PATH \"Path to ICS NativeAOT user libs directory (contains include/, *.a, targets, etc.)\")")
    lines.append("if(NOT ICS_NATIVEAOT_USER_LIBS)")
    lines.append("    message(FATAL_ERROR \"Please set ICS_NATIVEAOT_USER_LIBS, e.g. -DICS_NATIVEAOT_USER_LIBS=/path/to/libs\")")
    lines.append("endif()")
    lines.append("file(TO_CMAKE_PATH \"${ICS_NATIVEAOT_USER_LIBS}\" ICS_NATIVEAOT_USER_LIBS)")
    lines.append("")

    _emit_list_cmake(lines, "ICS_NATIVEAOT_USER_ARCH_FLAGS", arch_flags_l)
    _emit_list_cmake(lines, "ICS_NATIVEAOT_USER_C_COMPILE_FLAGS", c_compile_flags_l)
    _emit_list_cmake(lines, "ICS_NATIVEAOT_USER_CXX_COMPILE_FLAGS", cxx_compile_flags_l)
    _emit_list_cmake(lines, "ICS_NATIVEAOT_USER_DEFINITIONS", defines_l)
    _emit_list_cmake(lines, "ICS_NATIVEAOT_USER_INCLUDE_DIRS", includes_l)
    _emit_list_cmake(lines, "ICS_NATIVEAOT_USER_UNWIND_WRAP_LINK_FLAGS", unwind_wrap_link_flags_l)
    _emit_list_cmake(lines, "ICS_NATIVEAOT_USER_LIBRARIES", pal_libraries_l)

    lines.append("set(ICS_NATIVEAOT_USER_TARGET_NAME \"ics_nativeaot_user.elf\" CACHE STRING \"ICS NativeAOT user ELF target name\")")
    lines.append("set(ICS_NATIVEAOT_USER_TARGET_BASENAME \"${ICS_NATIVEAOT_USER_TARGET_NAME}\")")
    lines.append("string(REGEX REPLACE \"\\.[^./\\\\]+$\" \"\" ICS_NATIVEAOT_USER_TARGET_BASENAME \"${ICS_NATIVEAOT_USER_TARGET_BASENAME}\")")
    lines.append("")
    lines.append("set(ICS_NATIVEAOT_USER_SOURCES")
    lines.append("    ${CMAKE_CURRENT_LIST_DIR}/IcsUserAotImageHeader.c")
    lines.append(")")
    lines.append("")
    lines.append("set(ICS_NATIVEAOT_USER_OBJECTS \"\" CACHE STRING \"Optional user object files (.o), semicolon-separated. Relative paths are resolved from CMAKE_CURRENT_LIST_DIR\")")
    lines.append("")
    lines.append("set(ICS_NATIVEAOT_USER_OBJECTS_RESOLVED)")
    lines.append("if(ICS_NATIVEAOT_USER_OBJECTS)")
    lines.append("    foreach(_obj IN LISTS ICS_NATIVEAOT_USER_OBJECTS)")
    lines.append("        if(IS_ABSOLUTE \"${_obj}\")")
    lines.append("            list(APPEND ICS_NATIVEAOT_USER_OBJECTS_RESOLVED \"${_obj}\")")
    lines.append("        else()")
    lines.append("            list(APPEND ICS_NATIVEAOT_USER_OBJECTS_RESOLVED \"${CMAKE_CURRENT_LIST_DIR}/${_obj}\")")
    lines.append("        endif()")
    lines.append("    endforeach()")
    lines.append("endif()")
    lines.append("")
    lines.append("add_executable(${ICS_NATIVEAOT_USER_TARGET_NAME} ${ICS_NATIVEAOT_USER_SOURCES} ${ICS_NATIVEAOT_USER_OBJECTS_RESOLVED})")
    lines.append("")
    lines.append("if(ICS_NATIVEAOT_USER_ARCH_FLAGS)")
    lines.append("    target_compile_options(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE ${ICS_NATIVEAOT_USER_ARCH_FLAGS})")
    lines.append("endif()")
    lines.append("if(ICS_NATIVEAOT_USER_C_COMPILE_FLAGS)")
    lines.append("    target_compile_options(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE $<$<COMPILE_LANGUAGE:C>:${ICS_NATIVEAOT_USER_C_COMPILE_FLAGS}>)")
    lines.append("endif()")
    lines.append("if(ICS_NATIVEAOT_USER_CXX_COMPILE_FLAGS)")
    lines.append("    target_compile_options(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE $<$<COMPILE_LANGUAGE:CXX>:${ICS_NATIVEAOT_USER_CXX_COMPILE_FLAGS}>)")
    lines.append("endif()")
    lines.append("if(ICS_NATIVEAOT_USER_DEFINITIONS)")
    lines.append("    target_compile_definitions(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE ${ICS_NATIVEAOT_USER_DEFINITIONS})")
    lines.append("endif()")
    lines.append("if(ICS_NATIVEAOT_USER_INCLUDE_DIRS)")
    lines.append("    target_include_directories(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE ${ICS_NATIVEAOT_USER_INCLUDE_DIRS})")
    lines.append("endif()")
    lines.append("")

    lines.append("if(ICS_NATIVEAOT_USER_ARCH_FLAGS)")
    lines.append("    target_link_options(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE ${ICS_NATIVEAOT_USER_ARCH_FLAGS})")
    lines.append("endif()")
    lines.append("if(ICS_NATIVEAOT_USER_UNWIND_WRAP_LINK_FLAGS)")
    lines.append("    target_link_options(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE ${ICS_NATIVEAOT_USER_UNWIND_WRAP_LINK_FLAGS})")
    lines.append("endif()")
    lines.append("if(ICS_NATIVEAOT_USER_LIBRARIES)")
    lines.append("    target_link_libraries(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE ${ICS_NATIVEAOT_USER_LIBRARIES})")
    lines.append("endif()")
    lines.append("")

    lines.append("target_link_options(${ICS_NATIVEAOT_USER_TARGET_NAME} PRIVATE")
    lines.append("    \"-nostartfiles\"")
    lines.append("    \"-nostdlib\"")
    lines.append("    \"-T${ICS_NATIVEAOT_USER_LIBS}/ics_user.ld\"")
    lines.append("    \"-T${ICS_NATIVEAOT_USER_LIBS}/nuttx_symbols.ld\"")
    lines.append("    \"-Wl,-Map=${CMAKE_BINARY_DIR}/${ICS_NATIVEAOT_USER_TARGET_BASENAME}.map\"")
    lines.append("    \"-Wl,--gc-sections\"")
    lines.append("    \"-Wl,--print-memory-usage\"")
    lines.append(")")
    lines.append("")

    lines.append("if(NOT CMAKE_OBJCOPY)")
    lines.append("    find_program(CMAKE_OBJCOPY NAMES arm-none-eabi-objcopy REQUIRED)")
    lines.append("endif()")
    lines.append("if(NOT CMAKE_OBJDUMP)")
    lines.append("    find_program(CMAKE_OBJDUMP NAMES arm-none-eabi-objdump REQUIRED)")
    lines.append("endif()")
    lines.append("if(NOT CMAKE_NM)")
    lines.append("    find_program(CMAKE_NM NAMES arm-none-eabi-nm REQUIRED)")
    lines.append("endif()")
    lines.append("")

    lines.append("set(ICS_NATIVEAOT_USER_BIN \"${CMAKE_BINARY_DIR}/${ICS_NATIVEAOT_USER_TARGET_BASENAME}.bin\")")
    lines.append("set(ICS_NATIVEAOT_USER_BIN_POSTBUILD \"${CMAKE_BINARY_DIR}/${ICS_NATIVEAOT_USER_TARGET_BASENAME}_PostBuild.bin\")")
    lines.append("set(ICS_NATIVEAOT_USER_DISASM \"${CMAKE_BINARY_DIR}/${ICS_NATIVEAOT_USER_TARGET_BASENAME}.disasm\")")
    lines.append("set(ICS_NATIVEAOT_USER_SYMBOLS \"${CMAKE_BINARY_DIR}/${ICS_NATIVEAOT_USER_TARGET_BASENAME}.symbols\")")
    lines.append("")
    lines.append("set(ICS_NATIVEAOT_USER_DISASM_SCRIPT \"${CMAKE_CURRENT_LIST_DIR}/gen_disasm.cmake\")")
    lines.append("if(NOT EXISTS \"${ICS_NATIVEAOT_USER_DISASM_SCRIPT}\")")
    lines.append("    set(ICS_NATIVEAOT_USER_DISASM_SCRIPT \"${ICS_NATIVEAOT_USER_LIBS}/gen_disasm.cmake\")")
    lines.append("endif()")
    lines.append("")
    lines.append("add_custom_command(TARGET ${ICS_NATIVEAOT_USER_TARGET_NAME} POST_BUILD")
    lines.append("    COMMAND ${CMAKE_OBJCOPY} -O binary $<TARGET_FILE:${ICS_NATIVEAOT_USER_TARGET_NAME}> ${ICS_NATIVEAOT_USER_BIN}")
    lines.append("    COMMAND python")
    lines.append("        \"${ICS_NATIVEAOT_USER_LIBS}/post_link_crc.py\"")
    lines.append("        $<TARGET_FILE:${ICS_NATIVEAOT_USER_TARGET_NAME}>")
    lines.append("        --bin ${ICS_NATIVEAOT_USER_BIN_POSTBUILD}")
    lines.append("    COMMAND ${CMAKE_COMMAND}")
    lines.append("        -DOBJDUMP=${CMAKE_OBJDUMP}")
    lines.append("        -DNM=${CMAKE_NM}")
    lines.append("        -DINPUT_ELF=$<TARGET_FILE:${ICS_NATIVEAOT_USER_TARGET_NAME}>")
    lines.append("        -DOUTPUT_DISASM=${ICS_NATIVEAOT_USER_DISASM}")
    lines.append("        -DOUTPUT_SYMBOLS=${ICS_NATIVEAOT_USER_SYMBOLS}")
    lines.append("        -P ${ICS_NATIVEAOT_USER_DISASM_SCRIPT}")
    lines.append("    COMMENT \"Generating ${ICS_NATIVEAOT_USER_TARGET_NAME}.bin/disasm/symbols + CRC32\"")
    lines.append(")")

    lines.append("set(CMAKE_C_STANDARD 11)")
    lines.append("set(CMAKE_C_STANDARD_REQUIRED ON)")
    lines.append("set(CMAKE_CXX_STANDARD 17)")
    lines.append("set(CMAKE_CXX_STANDARD_REQUIRED ON)")
    lines.append("")

    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text("\n".join(lines), encoding="utf-8")



def main() -> int:
    parser = argparse.ArgumentParser(description="Generate standalone Stage-2 CMake file from Stage-1 build outputs")
    parser.add_argument("--build-dir", required=True, help="Stage-1 build directory (contains compile_commands.json)")
    parser.add_argument("--ics-nativeaot-user-libs-dir", dest="user_libs_dir", required=True, help="ICS NativeAOT user libs directory (contains include/, *.a, targets, etc.)")
    parser.add_argument("--nuttx-dir", required=True, help="NuttX repository root directory")
    parser.add_argument("--apps-dir", required=True, help="NuttX apps repository root directory")
    parser.add_argument("--output", required=True, help="Output standalone CMake file path (for example: CMakeLists.txt)")
    args = parser.parse_args()

    build_dir = Path(args.build_dir).resolve()
    user_libs_dir = Path(args.user_libs_dir).resolve()
    nuttx_dir = Path(args.nuttx_dir).resolve()
    apps_dir = Path(args.apps_dir).resolve()
    output = Path(args.output).resolve()

    generate_cmake(
        build_dir=build_dir,
        output=output,
        user_libs_dir=user_libs_dir,
        nuttx_dir=nuttx_dir,
        apps_dir=apps_dir,
    )
    print(f"[OK] Generated Stage-2 CMake settings: {output}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
