#!/usr/bin/env python3
"""
gen_user_link_script.py

根据第一阶段产物（nuttx.elf + flash_app_flat.ld.tmp），
自动生成：
    1) 第二阶段用户代码布局脚本 ics_user.ld
    2) 可交付给客户的符号表脚本 nuttx_symbols.ld
    3) mcu_loader/IcsUserAotImageHeader.c（用户镜像头实例）

用法：
  python3 gen_user_link_script.py \
      --nuttx-elf  <build_dir>/nuttx.elf \
      --orig-ld    <build_dir>/flash_app_flat.ld.tmp \
      --output     <out_dir>/ics_user.ld \
      [--align     64]
      [--toolchain arm-none-eabi]

第二阶段链接命令示例（客户侧，不需要 nuttx.elf）：
  arm-none-eabi-ld \
      -T ics_user.ld \
    -T nuttx_symbols.ld \
      user.o \
      libSystem_Native.a libopenssl.a libSystem_Security_Cryptography_Native.a \
      libSystem_Net_Security_Native_Nuttx.a libSystem_IO_Compression_Native.a libBrotli.a \
      -o ics_user.elf
"""

from __future__ import annotations

import argparse
import re
import subprocess
import sys
from pathlib import Path


EXCLUDED_SYMBOL_SUBSTRINGS = (
    "vac_activation_blob_enc_Section",
)


# ---------------------------------------------------------------------------
# 解析 LD 脚本里的 MEMORY 块，提取 flash / ram 的 ORIGIN 和 LENGTH
# ---------------------------------------------------------------------------

def _eval_ld_expr(expr: str) -> int:
    """
    计算链接脚本里的地址/大小表达式，支持：
      0xC0000000+0x1000   24M -0x1000   40M   0x1000
    """
    # 把 <n>M / <n>K 替换成十进制数字
    expr = re.sub(r'(\d+)\s*M\b', lambda m: str(int(m.group(1)) * 1024 * 1024), expr)
    expr = re.sub(r'(\d+)\s*K\b', lambda m: str(int(m.group(1)) * 1024), expr)
    # 去除多余空格后用 eval 求值（仅含数字和算术运算符，安全）
    expr = re.sub(r'\s+', '', expr)
    try:
        return int(eval(expr))          # noqa: S307 (仅处理纯算术)
    except Exception as e:
        raise ValueError(f"无法解析表达式: {expr!r} — {e}") from e


def parse_memory_regions(ld_path: Path) -> dict[str, tuple[int, int]]:
    """
    解析 MEMORY { ... } 块，返回 {region_name: (origin, end)} 字典。
    支持形如：
        flash (rx) : ORIGIN = 0xC0000000+0x1000, LENGTH = 24M -0x1000
    """
    text = ld_path.read_text(encoding="utf-8", errors="replace")

    # 提取 MEMORY { ... } 块
    m = re.search(r'MEMORY\s*\{([^}]+)\}', text, re.DOTALL)
    if not m:
        raise RuntimeError(f"在 {ld_path} 中找不到 MEMORY 块")

    regions: dict[str, tuple[int, int]] = {}
    for line in m.group(1).splitlines():
        line = line.strip()
        if not line or line.startswith('#') or line.startswith('//'):
            continue
        # 格式：name (attrs) : ORIGIN = <expr>, LENGTH = <expr>
        rm = re.match(
            r'(\w+)\s*(?:\([^)]*\))?\s*:\s*ORIGIN\s*=\s*([^,]+),\s*LENGTH\s*=\s*(.+)',
            line, re.IGNORECASE
        )
        if not rm:
            continue
        name   = rm.group(1).strip().lower()
        origin = _eval_ld_expr(rm.group(2).strip())
        length = _eval_ld_expr(rm.group(3).strip())
        regions[name] = (origin, origin + length)

    if not regions:
        raise RuntimeError(f"MEMORY 块解析失败，未找到任何 region：{ld_path}")
    return regions


# ---------------------------------------------------------------------------
# 从 ELF 文件读取符号地址
# ---------------------------------------------------------------------------

def get_symbol_address(elf: Path, symbol: str, nm: str) -> int | None:
    try:
        r = subprocess.run(
            [nm, "--defined-only", str(elf)],
            capture_output=True, text=True, check=True
        )
    except FileNotFoundError:
        print(f"[ERROR] 找不到 nm 工具: {nm}，请检查工具链是否在 PATH 中", file=sys.stderr)
        sys.exit(1)
    except subprocess.CalledProcessError as e:
        print(f"[ERROR] nm 执行失败: {e}", file=sys.stderr)
        sys.exit(1)

    for line in r.stdout.splitlines():
        parts = line.strip().split()
        if len(parts) >= 3 and parts[2] == symbol:
            return int(parts[0], 16)
    return None


def export_symbol_table_ld(elf: Path, output: Path, nm: str) -> int:
    """
    从第一阶段 ELF 导出全局已定义符号，生成可交付的 ld 脚本。
    生成形式：
      PROVIDE(symbol_name = 0x12345678);
    """
    try:
        r = subprocess.run(
            [nm, "-g", "--defined-only", str(elf)],
            capture_output=True, text=True, check=True
        )
    except FileNotFoundError:
        print(f"[ERROR] 找不到 nm 工具: {nm}", file=sys.stderr)
        sys.exit(1)
    except subprocess.CalledProcessError as e:
        print(f"[ERROR] 导出符号表失败: {e}", file=sys.stderr)
        sys.exit(1)

    # ld 脚本里符号名支持字母/数字/下划线/点/$
    name_pat = re.compile(r"^[A-Za-z_.$][A-Za-z0-9_.$]*$")

    sym_map: dict[str, int] = {}
    filtered_count = 0
    for line in r.stdout.splitlines():
        parts = line.strip().split()
        if len(parts) < 3:
            continue

        addr_s, _stype, name = parts[0], parts[1], parts[2]
        if not re.fullmatch(r"[0-9A-Fa-f]+", addr_s):
            continue
        if not name_pat.fullmatch(name):
            continue
        if any(substr in name for substr in EXCLUDED_SYMBOL_SUBSTRINGS):
            filtered_count += 1
            continue

        # 同名符号保留首次出现（通常唯一）
        sym_map.setdefault(name, int(addr_s, 16))

    lines = [
        "/* nuttx_symbols.ld — 由 gen_user_link_script.py 自动生成 */",
        "/* 提供第一阶段已链接符号绝对地址，供第二阶段链接使用 */",
        "",
    ]
    for name in sorted(sym_map.keys()):
        lines.append(f"PROVIDE({name} = 0x{sym_map[name]:08x});")
    lines.append("")

    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text("\n".join(lines), encoding="utf-8")
    print(f"[OK] 符号表脚本已生成: {output} (共 {len(sym_map)} 个符号, 过滤 {filtered_count} 个)")
    return len(sym_map)


# ---------------------------------------------------------------------------
# 地址对齐
# ---------------------------------------------------------------------------

def align_up(addr: int, align: int) -> int:
    return (addr + align - 1) & ~(align - 1)


# ---------------------------------------------------------------------------
# 生成 ics_user.ld
# ---------------------------------------------------------------------------

def generate_linker_script(
    user_flash_origin: int,
    user_flash_length: int,
    user_ram_origin: int,
    user_ram_length: int,
    ram_start: int,
    ram_size: int,
    align: int,
    output: Path,
):
    # 详细注释内容
    ram_end = ram_start + ram_size
    detailed_comment = f"""/*
 * ics_user.ld — 第二阶段用户代码链接脚本
 * 由 gen_user_link_script.py 自动生成，请勿手动修改。
 *
 * 第一阶段符号通过 nuttx.elf 提取：
 *   ICS_NATIVEAOT_USER_IMAGE_START = 0x{user_flash_origin:08x}
 *   USER_RAM_START                = 0x{ram_start:08x}
 *   USER_RAM_SIZE                 = 0x{ram_size:08x}
 *   ram_end                  = USER_RAM_START[0x{ram_start:08x}] + USER_RAM_SIZE[0x{ram_size:08x}] = 0x{ram_end:08x}
 *   align                    = {align}
 *
 * 计算过程：
 *   user_flash_origin = ICS_NATIVEAOT_USER_IMAGE_START[0x{user_flash_origin:08x}] = 0x{user_flash_origin:08x}
 *   user_ram_origin  = align_up(USER_RAM_START[0x{ram_start:08x}], align[{align}]) = 0x{user_ram_origin:08x}
 *   user_flash_length = USER_RAM_START[0x{ram_start:08x}] - user_flash_origin[0x{user_flash_origin:08x}] = 0x{user_flash_length:x}
 *   user_ram_length   = ram_end[0x{ram_end:08x}] - user_ram_origin[0x{user_ram_origin:08x}] = 0x{user_ram_length:x}
 */
"""

    script = f"""{detailed_comment}

MEMORY
{{
    flash (rx)  : ORIGIN = {user_flash_origin:#010x}, LENGTH = {user_flash_length:#010x}   /* ICS_NATIVEAOT_USER_IMAGE_START, 长度=USER_RAM_START-flash ORIGIN */
    ram   (rwx) : ORIGIN = {user_ram_origin:#010x},   LENGTH = {user_ram_length:#010x}   /* align_up(USER_RAM_START, align), 长度=ram_end-ram ORIGIN */
}}

OUTPUT_ARCH(arm)
ENTRY(__managed__Main)

SECTIONS
{{
    . = ORIGIN(flash);

    .ics_nativeaot_user_header :
    {{
        __ics_nativeaot_user_image_start = ABSOLUTE(.);
        KEEP(*(.ics_nativeaot_user_header))
    }} > flash

    /* ------------------------------------------------------------------ */
    /* 代码段 & 只读数据                                                    */
    /* ------------------------------------------------------------------ */
    .text :
    {{
        _suser_text = ABSOLUTE(.);
        __start___managedcode = .;
        *(__managedcode)
        __stop___managedcode = .;

        __start___unbox = .;
        *(__unbox)
        __stop___unbox = .;

        *(.text .text.*)
        *(.rodata .rodata.*)
        *(.gnu.linkonce.t.*)
        *(.gnu.linkonce.r.*)
        *(.fixup)
        *(.gnu.warning)
        *(.glue_7)
        *(.glue_7t)
        *(.got)
        *(.gcc_except_table)

        . = ALIGN(4);
        __start___modules = .;
        KEEP(*(__modules))
        __stop___modules = .;

        . = ALIGN(4);
    }} > flash

    .ARM.extab :
    {{
        __user_extab_start = ABSOLUTE(.);
        *(.ARM.extab* .gnu.linkonce.armextab.*)
        __user_extab_end = ABSOLUTE(.);
    }} > flash

    .ARM.exidx :
    {{
        __user_exidx_start = ABSOLUTE(.);
        *(.ARM.exidx* .gnu.linkonce.armexidx.*)
        __user_exidx_end = ABSOLUTE(.);
    }} > flash

    .preinit_array :
    {{
        . = ALIGN(4);
        PROVIDE_HIDDEN (__user_preinit_array_start = .);
        KEEP (*(.preinit_array*))
        PROVIDE_HIDDEN (__user_preinit_array_end = .);
    }} > flash

    .init_array :
    {{
        . = ALIGN(4);
        PROVIDE_HIDDEN (__user_init_array_start = .);
        KEEP (*(SORT(.init_array.*)))
        KEEP (*(.init_array))
        PROVIDE_HIDDEN (__user_init_array_end = .);
    }} > flash

    .fini_array :
    {{
        . = ALIGN(4);
        PROVIDE_HIDDEN (__user_fini_array_start = .);
        KEEP (*(SORT(.fini_array.*)))
        KEEP (*(.fini_array))
        PROVIDE_HIDDEN (__user_fini_array_end = .);
    }} > flash

    .eh_frame :
    {{
        __user_eh_frame_start = .;
        KEEP (*(.eh_frame))
        __user_eh_frame_end = .;
    }} > flash

    /* ------------------------------------------------------------------ */
    /* 已初始化数据（flash 中存储，运行时复制到 RAM）                        */
    /* ------------------------------------------------------------------ */
    .data :
    {{
        _suser_data = ABSOLUTE(.);
        *(.data .data.*)
        *(.gnu.linkonce.d.*)
        CONSTRUCTORS
        . = ALIGN(4);
        _euser_data = ABSOLUTE(.);
    }} > ram AT > flash

    /* ------------------------------------------------------------------ */
    /* 未初始化数据（BSS）                                                  */
    /* ------------------------------------------------------------------ */
    .bss (NOLOAD) :
    {{
        _suser_bss = ABSOLUTE(.);
        __hydrated_start = .;
        *(.hydrated)
        __hydrated_end = .;
        *(.bss .bss.*)
        *(.gnu.linkonce.b.*)
        *(COMMON)
        . = ALIGN(4);
        _euser_bss = ABSOLUTE(.);
    }} > ram

    _sidata = LOADADDR(.data);
    /* .data 的 LMA 结束地址（即 bin 中 .data 的结束，开区间末端） */
    __ics_nativeaot_user_image_end = (LOADADDR(.data) + SIZEOF(.data));

    /DISCARD/ :
    {{
        *(.note.*)
        *(.comment)
    }}
}}
"""
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(script, encoding="utf-8")

    print(f"[OK] 链接脚本已生成: {output}")
    print(f"     用户 Flash : {user_flash_origin:#010x} + {user_flash_length // 1024} KB")
    print(f"     用户 RAM   : {user_ram_origin:#010x} + {user_ram_length // 1024} KB")


def generate_header_c(output: Path) -> None:
    content = """/* Auto-generated by gen_user_link_script.py */
#include <ics/nativeaot.h>
#include <stdint.h>
#include <ics/OsAotVersion.h>

#ifndef ICS_USER_AOT_VENDOR_STRING
#define ICS_USER_AOT_VENDOR_STRING "ICS AOT Image"
#endif

extern void *ics_user_get_export_address(const char *name);

extern const uint8_t __ics_nativeaot_user_image_start;
extern const uint8_t __ics_nativeaot_user_image_end;

extern const uint8_t __start___managedcode;
extern const uint8_t __stop___managedcode;
extern const uint8_t __start___unbox;
extern const uint8_t __stop___unbox;
extern void * __start___modules[];
extern void * __stop___modules[];

extern const uint8_t __user_exidx_start;
extern const uint8_t __user_exidx_end;
extern const uint8_t __user_extab_start;
extern const uint8_t __user_extab_end;
extern const uint8_t __hydrated_start;
extern const uint8_t __hydrated_end;
extern const uint8_t _sidata;
extern const uint8_t _suser_data;
extern const uint8_t _euser_data;
extern const uint8_t _suser_bss;
extern const uint8_t _euser_bss;

__attribute__((used, section(".ics_nativeaot_user_header")))
const struct IcsUserAotImageHeader g_icsUserAotImageHeader = {
    .Magic      = ICS_USER_AOT_IMAGE_MAGIC,
    .HeaderCrc32 = 0,  /* patched by post_link_crc.py after linking */
    .OsAotRuntimeVersion = OS_AOT_RUNTIME_VERSION,
    .ImageCRC32 = 0,   /* patched by post_link_crc.py after linking */
    .ImageStart = (void *)&__ics_nativeaot_user_image_start,
    .ImageEnd   = (void *)&__ics_nativeaot_user_image_end,
    .GetExportAddress = ics_user_get_export_address,
    .VendorString = ICS_USER_AOT_VENDOR_STRING,

    .ManagedCodeStart = (void *)&__start___managedcode,
    .ManagedCodeEnd   = (void *)&__stop___managedcode,
    .UnboxCodeStart   = (void *)&__start___unbox,
    .UnboxCodeEnd     = (void *)&__stop___unbox,

    .ModulesStart = (void *)__start___modules,
    .ModulesEnd   = (void *)__stop___modules,

    .ExidxStart = (void *)&__user_exidx_start,
    .ExidxEnd   = (void *)&__user_exidx_end,
    .ExtabStart = (void *)&__user_extab_start,
    .ExtabEnd   = (void *)&__user_extab_end,

    .HydratedStart = (void *)&__hydrated_start,
    .HydratedEnd   = (void *)&__hydrated_end,

    .DataSectionLoadStart = (void *)&_sidata,
    .DataSectionRunStart  = (void *)&_suser_data,
    .DataSectionRunEnd    = (void *)&_euser_data,
    .BssSectionRunStart   = (void *)&_suser_bss,
    .BssSectionRunEnd     = (void *)&_euser_bss,
};
"""
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(content, encoding="utf-8")
    print(f"[OK] 已生成头实例源码: {output}")


# ---------------------------------------------------------------------------
# 主函数
# ---------------------------------------------------------------------------

def main() -> None:
    parser = argparse.ArgumentParser(
        description="根据 nuttx.elf 生成第二阶段用户代码链接脚本 ics_user.ld（仅依赖ELF符号）"
    )
    parser.add_argument("--nuttx-elf",  required=True, type=Path,
                        help="第一阶段 nuttx.elf 路径")
    parser.add_argument("--output",     required=True, type=Path,
                        help="输出用户链接脚本路径，如 build_flat_multiple_link/ics_user.ld")
    parser.add_argument("--symbols-output", required=True, type=Path,
                        help="输出符号表脚本路径，如 build_flat_multiple_link/nuttx_symbols.ld")
    parser.add_argument("--header-c-output", type=Path,
                        help="输出 IcsUserAotImageHeader.c 路径")
    parser.add_argument("--align",      type=int, default=64,
                        help="用户代码起始地址对齐字节数（默认 64）")
    parser.add_argument("--toolchain",  default="arm-none-eabi",
                        help="工具链前缀（默认 arm-none-eabi）")
    args = parser.parse_args()

    nm = f"{args.toolchain}-nm"

    # 1. 仅从 ELF 读取关键符号
    print(f"[INFO] 读取符号: {args.nuttx_elf}")

    ics_image_start = get_symbol_address(args.nuttx_elf, "ICS_NATIVEAOT_USER_IMAGE_START", nm)
    ram_start = get_symbol_address(args.nuttx_elf, "USER_RAM_START", nm)
    ram_size = get_symbol_address(args.nuttx_elf, "USER_RAM_SIZE", nm)
    if ics_image_start is None:
        print("[ERROR] 找不到 ICS_NATIVEAOT_USER_IMAGE_START 符号", file=sys.stderr)
        sys.exit(1)
    if ram_start is None:
        print("[ERROR] 找不到 USER_RAM_START 符号", file=sys.stderr)
        sys.exit(1)
    if ram_size is None:
        print("[ERROR] 找不到 USER_RAM_SIZE 符号", file=sys.stderr)
        sys.exit(1)
    ram_end = ram_start + ram_size

    print(f"[INFO] ICS_NATIVEAOT_USER_IMAGE_START = {ics_image_start:#010x}  (用户 Flash 起点)")
    print(f"[INFO] USER_RAM_START = {ram_start:#010x}  USER_RAM_SIZE = {ram_size:#x}")
    print(f"[INFO] 用户 RAM 起始基准使用 USER_RAM_START（不再依赖 _ebss）")

    # 2. 对齐，计算用户区域大小
    align = args.align
    user_flash_origin = ics_image_start
    # 用户 RAM 起始：直接基于 USER_RAM_START 对齐，不再依赖第一阶段 _ebss
    user_ram_origin = align_up(ram_start, align)
    user_flash_length = ram_start - user_flash_origin
    user_ram_length = ram_end - user_ram_origin

    if user_flash_length <= 0:
        print(f"[ERROR] Flash 区域无效：user_ram_origin({user_ram_origin:#x}) <= user_flash_origin({user_flash_origin:#x})", file=sys.stderr)
        sys.exit(1)
    if user_ram_length <= 0:
        print(f"[ERROR] RAM 区域无效：user_ram_origin({user_ram_origin:#x}) >= ram_end({ram_end:#x})", file=sys.stderr)
        sys.exit(1)

    # 3. 生成链接脚本
    generate_linker_script(
        user_flash_origin, user_flash_length,
        user_ram_origin,   user_ram_length,
        ram_start, ram_size, align,
        args.output,
    )

    # 4. 导出可交付符号表（客户侧链接使用）
    export_symbol_table_ld(args.nuttx_elf, args.symbols_output, nm)

    # 5. 生成用户镜像头实例源码
    if args.header_c_output is not None:
        generate_header_c(args.header_c_output)


if __name__ == "__main__":
    main()