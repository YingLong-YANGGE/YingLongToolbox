//! 块⑧b 开机启动项：注册表 Run/RunOnce + 启动文件夹 + 计划任务（登录/开机/注册触发）。
//! JSON: [{"id","name","command","path","file","source","group","enabled","toggleable","task","once"}]

use crate::status::{set_message, JsonSlot, Status};
use crate::util::{json_escape, to_wide};
use std::ffi::c_void;
use std::ptr;

type Hkey = *mut c_void;
const HKEY_CURRENT_USER: Hkey = 0x8000_0001usize as Hkey;
const HKEY_LOCAL_MACHINE: Hkey = 0x8000_0002usize as Hkey;
const KEY_QUERY_VALUE: u32 = 0x0001;
const KEY_SET_VALUE: u32 = 0x0002;
const REG_SZ: u32 = 1;
const REG_EXPAND_SZ: u32 = 2;
const ERROR_SUCCESS: i32 = 0;
const ERROR_ACCESS_DENIED: i32 = 5;
const ERROR_NO_MORE_ITEMS: i32 = 259;

static STARTUP_JSON: JsonSlot = JsonSlot::new();

#[link(name = "advapi32")]
extern "system" {
    fn RegCreateKeyExW(
        key: Hkey,
        subkey: *const u16,
        reserved: u32,
        class: *const u16,
        options: u32,
        sam: u32,
        sa: *mut c_void,
        result: *mut Hkey,
        disposition: *mut u32,
    ) -> i32;
    fn RegOpenKeyExW(key: Hkey, subkey: *const u16, options: u32, sam: u32, result: *mut Hkey) -> i32;
    fn RegQueryValueExW(
        key: Hkey,
        value: *const u16,
        reserved: *mut u32,
        kind: *mut u32,
        data: *mut u8,
        size: *mut u32,
    ) -> i32;
    fn RegSetValueExW(key: Hkey, value: *const u16, reserved: u32, kind: u32, data: *const u8, size: u32) -> i32;
    fn RegEnumValueW(
        key: Hkey,
        index: u32,
        name: *mut u16,
        name_size: *mut u32,
        reserved: *mut u32,
        kind: *mut u32,
        data: *mut u8,
        data_size: *mut u32,
    ) -> i32;
    fn RegCloseKey(key: Hkey) -> i32;
}

#[link(name = "kernel32")]
extern "system" {
    fn ExpandEnvironmentStringsW(src: *const u16, dst: *mut u16, size: u32) -> u32;
}

struct RunKeyDef {
    root: Hkey,
    sub: &'static str,
    id_prefix: &'static str,
    source: &'static str,
    approved_root: Hkey,
    approved_sub: &'static str,
    once: bool,
    system_level: bool,
}

const RUN_KEYS: [RunKeyDef; 10] = [
    RunKeyDef { root: HKEY_CURRENT_USER, sub: "Software\\Microsoft\\Windows\\CurrentVersion\\Run", id_prefix: "hkcu", source: "用户注册表", approved_root: HKEY_CURRENT_USER, approved_sub: "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", once: false, system_level: false },
    RunKeyDef { root: HKEY_CURRENT_USER, sub: "Software\\Microsoft\\Windows\\CurrentVersion\\RunOnce", id_prefix: "hkcu", source: "用户一次性启动", approved_root: HKEY_CURRENT_USER, approved_sub: "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", once: true, system_level: false },
    RunKeyDef { root: HKEY_LOCAL_MACHINE, sub: "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", id_prefix: "hklm", source: "系统注册表", approved_root: HKEY_LOCAL_MACHINE, approved_sub: "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", once: false, system_level: true },
    RunKeyDef { root: HKEY_LOCAL_MACHINE, sub: "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\RunOnce", id_prefix: "hklm", source: "系统一次性启动", approved_root: HKEY_LOCAL_MACHINE, approved_sub: "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", once: true, system_level: true },
    RunKeyDef { root: HKEY_LOCAL_MACHINE, sub: "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Run", id_prefix: "hklm32", source: "系统注册表 (32 位)", approved_root: HKEY_LOCAL_MACHINE, approved_sub: "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run32", once: false, system_level: true },
    RunKeyDef { root: HKEY_LOCAL_MACHINE, sub: "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\RunOnce", id_prefix: "hklm32", source: "系统一次性启动", approved_root: HKEY_LOCAL_MACHINE, approved_sub: "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run32", once: true, system_level: true },
    RunKeyDef { root: HKEY_LOCAL_MACHINE, sub: "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer\\Run", id_prefix: "hklm", source: "系统注册表", approved_root: HKEY_LOCAL_MACHINE, approved_sub: "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", once: false, system_level: true },
    RunKeyDef { root: HKEY_CURRENT_USER, sub: "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer\\Run", id_prefix: "hkcu", source: "用户注册表", approved_root: HKEY_CURRENT_USER, approved_sub: "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", once: false, system_level: false },
    RunKeyDef { root: HKEY_CURRENT_USER, sub: "Software\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Run", id_prefix: "hkcu32", source: "用户注册表 (32 位)", approved_root: HKEY_CURRENT_USER, approved_sub: "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run32", once: false, system_level: false },
    RunKeyDef { root: HKEY_CURRENT_USER, sub: "Software\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\RunOnce", id_prefix: "hkcu32", source: "用户一次性启动", approved_root: HKEY_CURRENT_USER, approved_sub: "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run32", once: true, system_level: false },
];

fn expand_env(text: &str) -> String {
    let w = to_wide(text);
    let mut buf = [0u16; 2048];
    unsafe {
        let n = ExpandEnvironmentStringsW(w.as_ptr(), buf.as_mut_ptr(), 2048);
        if n > 0 && n <= 2048 {
            let len = (n as usize).saturating_sub(1).min(2047);
            return String::from_utf16_lossy(&buf[..len]);
        }
    }
    text.to_string()
}

fn extract_exe(command: &str) -> String {
    let expanded = expand_env(command);
    let t = expanded.trim();
    if t.is_empty() {
        return String::new();
    }
    if let Some(rest) = t.strip_prefix('"') {
        if let Some(end) = rest.find('"') {
            return rest[..end].to_string();
        }
    }
    let lower = t.to_lowercase();
    if let Some(pos) = lower.find(".exe") {
        return t[..pos + 4].trim().to_string();
    }
    t.split_whitespace().next().unwrap_or("").to_string()
}

unsafe fn wide_from_buf(buf: &[u8]) -> String {
    let units = buf.len() / 2;
    let mut v = Vec::with_capacity(units);
    for i in 0..units {
        let c = u16::from_le_bytes([buf[i * 2], buf[i * 2 + 1]]);
        if c == 0 {
            break;
        }
        v.push(c);
    }
    String::from_utf16_lossy(&v)
}

unsafe fn approved_disabled(root: Hkey, sub: &str, name: &str) -> bool {
    let mut h: Hkey = ptr::null_mut();
    let k = to_wide(sub);
    if RegOpenKeyExW(root, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) != ERROR_SUCCESS {
        return false;
    }
    let n = to_wide(name);
    let mut data = [0u8; 32];
    let mut size: u32 = 32;
    let rc = RegQueryValueExW(h, n.as_ptr(), ptr::null_mut(), ptr::null_mut(), data.as_mut_ptr(), &mut size);
    RegCloseKey(h);
    rc == ERROR_SUCCESS && size >= 1 && (data[0] & 1) != 0
}

unsafe fn write_approved(root: Hkey, sub: &str, name: &str, enabled: bool, system_level: bool) -> i32 {
    let k = to_wide(sub);
    let mut h: Hkey = ptr::null_mut();
    let mut rc = RegCreateKeyExW(
        root,
        k.as_ptr(),
        0,
        ptr::null(),
        0,
        KEY_SET_VALUE | KEY_QUERY_VALUE,
        ptr::null_mut(),
        &mut h,
        ptr::null_mut(),
    );
    if rc != 0 {
        if rc == ERROR_ACCESS_DENIED && system_level {
            set_message("修改系统级启动项需要管理员权限");
            return Status::ElevationRequired as i32;
        }
        if rc == ERROR_ACCESS_DENIED {
            set_message("写入启动项状态失败");
            return Status::Error as i32;
        }
        set_message("打开启动项状态键失败");
        return Status::Error as i32;
    }
    let n = to_wide(name);
    let mut data = [0u8; 12];
    data[0] = if enabled { 0x02 } else { 0x03 };
    rc = RegSetValueExW(h, n.as_ptr(), 0, 3 /* REG_BINARY */, data.as_ptr(), 12);
    RegCloseKey(h);
    if rc != 0 {
        if rc == ERROR_ACCESS_DENIED && system_level {
            set_message("修改系统级启动项需要管理员权限");
            return Status::ElevationRequired as i32;
        }
        set_message("写入启动项状态失败");
        return Status::Error as i32;
    }
    Status::Ok as i32
}

fn startup_item_json(
    id: &str,
    name: &str,
    command: &str,
    path: &str,
    file: &str,
    source: &str,
    group: &str,
    enabled: bool,
    toggleable: bool,
    task: bool,
    once: bool,
) -> String {
    format!(
        "{{\"id\":\"{}\",\"name\":\"{}\",\"command\":\"{}\",\"path\":\"{}\",\"file\":\"{}\",\"source\":\"{}\",\"group\":\"{}\",\"enabled\":{},\"toggleable\":{},\"task\":{},\"once\":{}}}",
        json_escape(id),
        json_escape(name),
        json_escape(command),
        json_escape(path),
        json_escape(file),
        json_escape(source),
        json_escape(group),
        if enabled { "true" } else { "false" },
        if toggleable { "true" } else { "false" },
        if task { "true" } else { "false" },
        if once { "true" } else { "false" }
    )
}

fn collect_registry(items: &mut Vec<String>) {
    unsafe {
        for def in RUN_KEYS.iter() {
            let mut h: Hkey = ptr::null_mut();
            let k = to_wide(def.sub);
            if RegOpenKeyExW(def.root, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) != ERROR_SUCCESS {
                continue;
            }
            let mut index = 0u32;
            loop {
                let mut name_buf = [0u16; 512];
                let mut name_size: u32 = 512;
                let mut data_buf = [0u8; 8192];
                let mut data_size: u32 = 8192;
                let mut kind: u32 = 0;
                let rc = RegEnumValueW(
                    h,
                    index,
                    name_buf.as_mut_ptr(),
                    &mut name_size,
                    ptr::null_mut(),
                    &mut kind,
                    data_buf.as_mut_ptr(),
                    &mut data_size,
                );
                if rc == ERROR_NO_MORE_ITEMS || rc != 0 {
                    break;
                }
                index += 1;
                if kind != REG_SZ && kind != REG_EXPAND_SZ {
                    continue;
                }
                let name = String::from_utf16_lossy(&name_buf[..name_size as usize]);
                if name.is_empty() {
                    continue;
                }
                let command = wide_from_buf(&data_buf[..data_size as usize]);
                let enabled = def.once || !approved_disabled(def.approved_root, def.approved_sub, &name);
                let id = format!("{}|{}", def.id_prefix, name);
                let file = extract_exe(&command);
                items.push(startup_item_json(
                    &id,
                    &name,
                    &command,
                    "",
                    &file,
                    def.source,
                    "注册表",
                    enabled,
                    !def.once,
                    false,
                    def.once,
                ));
            }
            RegCloseKey(h);
        }
    }
}

fn startup_folder_paths() -> [(String, &'static str, &'static str, bool); 2] {
    let appdata = std::env::var("APPDATA").unwrap_or_default();
    let programdata = std::env::var("ProgramData").unwrap_or_else(|_| "C:\\ProgramData".to_string());
    [
        (
            format!("{}\\Microsoft\\Windows\\Start Menu\\Programs\\Startup", appdata),
            "启动文件夹",
            "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder",
            false,
        ),
        (
            format!("{}\\Microsoft\\Windows\\Start Menu\\Programs\\Startup", programdata),
            "所有用户启动文件夹",
            "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder",
            true,
        ),
    ]
}

fn collect_folders(items: &mut Vec<String>) {
    for (dir, source, approved_sub, system_level) in startup_folder_paths() {
        let root = if system_level { HKEY_LOCAL_MACHINE } else { HKEY_CURRENT_USER };
        let rd = match std::fs::read_dir(&dir) {
            Ok(r) => r,
            Err(_) => continue,
        };
        let mut names: Vec<String> = Vec::new();
        for ent in rd.flatten() {
            let fname = ent.file_name().to_string_lossy().into_owned();
            if fname.eq_ignore_ascii_case("desktop.ini") {
                continue;
            }
            if ent.path().is_file() {
                names.push(fname);
            }
        }
        names.sort();
        for fname in names {
            let full = format!("{}\\{}", dir, fname);
            let is_lnk = fname.to_lowercase().ends_with(".lnk");
            let command = if is_lnk { "启动文件夹中的快捷方式" } else { "启动文件夹中的程序" };
            let enabled = !unsafe { approved_disabled(root, approved_sub, &fname) };
            let id = format!("folder|{}", fname);
            items.push(startup_item_json(
                &id,
                &fname,
                command,
                &full,
                &full,
                source,
                "启动文件夹",
                enabled,
                true,
                false,
                false,
            ));
        }
    }
}

fn collect_tasks(items: &mut Vec<String>) {
    if let Ok(tasks) = crate::tasks::list_logon_startup_tasks() {
        for t in tasks {
            let file = extract_exe(&t.command);
            let id = format!("task|{}", t.path);
            items.push(startup_item_json(
                &id,
                &t.name,
                &t.command,
                &t.path,
                &file,
                "计划任务",
                "计划任务",
                t.enabled,
                true,
                true,
                false,
            ));
        }
    }
}

pub fn list_startup_items() -> i32 {
    let mut items: Vec<String> = Vec::new();
    collect_registry(&mut items);
    collect_folders(&mut items);
    collect_tasks(&mut items);
    let mut json = String::from("[");
    json.push_str(&items.join(","));
    json.push(']');
    let count = items.len();
    STARTUP_JSON.set(&json);
    set_message(&format!("共读取到 {} 个开机启动项", count));
    Status::Ok as i32
}

pub fn get_startup_items_json() -> *const u8 {
    STARTUP_JSON.ptr()
}

pub fn set_startup_item_enabled(id_ptr: *const u8, enabled: i32) -> i32 {
    if id_ptr.is_null() {
        set_message("启动项标识为空");
        return Status::InvalidArgument as i32;
    }
    let id = unsafe { std::ffi::CStr::from_ptr(id_ptr as *const i8).to_string_lossy().into_owned() };
    if id.trim().is_empty() {
        set_message("启动项标识为空");
        return Status::InvalidArgument as i32;
    }
    let (prefix, name) = match id.split_once('|') {
        Some((p, n)) => (p, n.to_string()),
        None => {
            set_message("启动项标识无法识别");
            return Status::InvalidArgument as i32;
        }
    };
    let on = enabled != 0;
    let success_msg = if on { "已启用该启动项，下次登录生效" } else { "已禁用该启动项，下次登录生效" };
    match prefix {
        "hkcu" | "hklm" | "hkcu32" | "hklm32" => {
            // 先判断是否属于一次性启动项
            let mut once = false;
            let mut system_level = false;
            let mut approved_root = HKEY_CURRENT_USER;
            let mut approved_sub = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run";
            for def in RUN_KEYS.iter() {
                if def.id_prefix == prefix && def.once {
                    unsafe {
                        let mut h: Hkey = ptr::null_mut();
                        let k = to_wide(def.sub);
                        if RegOpenKeyExW(def.root, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) == ERROR_SUCCESS {
                            let n = to_wide(&name);
                            let mut ty: u32 = 0;
                            let mut size: u32 = 0;
                            let rc = RegQueryValueExW(h, n.as_ptr(), ptr::null_mut(), &mut ty, ptr::null_mut(), &mut size);
                            RegCloseKey(h);
                            if rc == ERROR_SUCCESS {
                                once = true;
                            }
                        }
                    }
                }
                if def.id_prefix == prefix && !def.once {
                    system_level = def.system_level;
                    approved_root = def.approved_root;
                    approved_sub = def.approved_sub;
                }
            }
            if once && !on {
                set_message("一次性启动项不能禁用，跑过一次它会自己消失");
                return Status::Error as i32;
            }
            let rc = unsafe { write_approved(approved_root, approved_sub, &name, on, system_level) };
            if rc != Status::Ok as i32 {
                return rc;
            }
            set_message(success_msg);
            Status::Ok as i32
        }
        "folder" => {
            // 判断在用户启动文件夹还是所有用户启动文件夹
            let paths = startup_folder_paths();
            let in_all = !std::path::Path::new(&format!("{}\\{}", paths[0].0, name)).exists()
                && std::path::Path::new(&format!("{}\\{}", paths[1].0, name)).exists();
            let (root, sub, system_level) = if in_all {
                (HKEY_LOCAL_MACHINE, paths[1].2, true)
            } else {
                (HKEY_CURRENT_USER, paths[0].2, false)
            };
            let rc = unsafe { write_approved(root, sub, &name, on, system_level) };
            if rc != Status::Ok as i32 {
                return rc;
            }
            set_message(success_msg);
            Status::Ok as i32
        }
        "task" => match crate::tasks::set_task_enabled_raw(&name, on) {
            Ok(()) => {
                set_message(if on { "已启用这个计划任务" } else { "已禁用这个计划任务，它不会再按计划自己跑" });
                Status::Ok as i32
            }
            Err((status, msg)) => {
                set_message(msg);
                status as i32
            }
        },
        _ => {
            set_message("启动项标识无法识别");
            Status::InvalidArgument as i32
        }
    }
}