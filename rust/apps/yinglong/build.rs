//! 为内核 DLL 嵌入与应用一致的 Windows 文件版本 / 产品版本资源。
//! 仅依赖标准库和 Windows SDK 的 rc.exe，不引入第三方 crate。

use std::env;
use std::fs;
use std::path::{Path, PathBuf};
use std::process::Command;

fn version_numbers(version: &str) -> (u16, u16, u16, u16) {
    let mut values = [0u16; 4];
    for (index, part) in version.split('.').take(4).enumerate() {
        values[index] = part.parse::<u16>().unwrap_or(0);
    }
    (values[0], values[1], values[2], values[3])
}

fn find_rc() -> Option<PathBuf> {
    if let Ok(path) = env::var("RC_PATH") {
        let candidate = PathBuf::from(path);
        if candidate.is_file() {
            return Some(candidate);
        }
    }

    if let Ok(kits) = env::var("WindowsSdkDir") {
        let bin = Path::new(&kits).join("bin");
        if let Some(found) = newest_rc_under(&bin) {
            return Some(found);
        }
    }

    if let Ok(program_files_x86) = env::var("ProgramFiles(x86)") {
        let bin = Path::new(&program_files_x86)
            .join("Windows Kits")
            .join("10")
            .join("bin");
        if let Some(found) = newest_rc_under(&bin) {
            return Some(found);
        }
    }

    let path = env::var_os("PATH")?;
    for dir in env::split_paths(&path) {
        let candidate = dir.join("rc.exe");
        if candidate.is_file() {
            return Some(candidate);
        }
    }
    None
}

fn newest_rc_under(bin: &Path) -> Option<PathBuf> {
    let entries = fs::read_dir(bin).ok()?;
    let mut versions: Vec<PathBuf> = entries
        .filter_map(|entry| entry.ok().map(|item| item.path()))
        .filter(|path| path.is_dir())
        .collect();
    versions.sort();
    versions.reverse();
    for version_dir in versions {
        for arch in ["x64", "x86", "arm64"] {
            let candidate = version_dir.join(arch).join("rc.exe");
            if candidate.is_file() {
                return Some(candidate);
            }
        }
    }
    None
}

fn main() {
    println!("cargo:rerun-if-changed=build.rs");
    println!("cargo:rerun-if-changed=Cargo.toml");

    let version = env::var("CARGO_PKG_VERSION").unwrap_or_else(|_| "0.0.0".to_string());
    let (major, minor, patch, build) = version_numbers(&version);
    let out_dir = PathBuf::from(env::var("OUT_DIR").expect("缺少 OUT_DIR"));
    let rc_path = out_dir.join("yinglong_version.rc");
    let res_path = out_dir.join("yinglong_version.res");

    let rc_text = format!(
        r#"1 VERSIONINFO
FILEVERSION {major},{minor},{patch},{build}
PRODUCTVERSION {major},{minor},{patch},{build}
FILEFLAGSMASK 0x3fL
FILEFLAGS 0x0L
FILEOS 0x40004L
FILETYPE 0x2L
FILESUBTYPE 0x0L
BEGIN
  BLOCK "StringFileInfo"
  BEGIN
    BLOCK "080404b0"
    BEGIN
      VALUE "CompanyName", "YingLong"
      VALUE "FileDescription", "应龙工具箱内核"
      VALUE "FileVersion", "{version}"
      VALUE "InternalName", "YingLong.Core.dll"
      VALUE "LegalCopyright", "Copyright (c) YingLong"
      VALUE "OriginalFilename", "YingLong.Core.dll"
      VALUE "ProductName", "应龙工具箱"
      VALUE "ProductVersion", "{version}"
    END
  END
  BLOCK "VarFileInfo"
  BEGIN
    VALUE "Translation", 0x804, 1200
  END
END
"#
    );

    // rc.exe 通过 BOM 识别 UTF-16LE，确保中文资源字符串不会受系统代码页影响。
    let mut encoded = vec![0xFFu8, 0xFEu8];
    for unit in rc_text.encode_utf16() {
        encoded.extend_from_slice(&unit.to_le_bytes());
    }
    fs::write(&rc_path, &encoded).expect("写入内核版本资源脚本失败");

    let rc = find_rc().expect("未找到 rc.exe：请安装 Windows SDK，或设置 RC_PATH");
    let status = Command::new(&rc)
        .arg("/nologo")
        .arg("/fo")
        .arg(&res_path)
        .arg(&rc_path)
        .status()
        .expect("调用 rc.exe 失败");
    if !status.success() {
        panic!("编译内核版本资源失败：rc.exe 退出码 {status}");
    }

    println!("cargo:rustc-link-arg={}", res_path.display());
}