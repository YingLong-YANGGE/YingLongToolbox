//! 2.1.1 新增内核能力：
//! 1) 一键体检的批量自动修复（图标缓存 / DNS 缓存 / 网络协议栈 / 电源方案 / 自动校时）；
//! 2) Windows 更新组件修复（停更新相关服务 → 缓存目录改名备份 → 拉起原本在运行的服务）。

use crate::status::{set_message, JsonSlot, Status};
use crate::util::{json_escape, to_wide};
use std::ffi::c_void;
use std::path::{Path, PathBuf};
use std::ptr;
use std::time::{Duration, Instant};

type Handle = *mut c_void;
type Bool = i32;

#[link(name = "kernel32")]
extern "system" {
    fn GetLastError() -> u32;
    fn GetLocalTime(st: *mut SystemTime) -> ();
}

#[repr(C)]
#[derive(Clone, Copy, Default)]
struct SystemTime {
    year: u16,
    month: u16,
    day_of_week: u16,
    day: u16,
    hour: u16,
    minute: u16,
    second: u16,
    milliseconds: u16,
}

#[link(name = "advapi32")]
extern "system" {
    fn OpenSCManagerW(machine: *const u16, database: *const u16, access: u32) -> Handle;
    fn OpenServiceW(scm: Handle, name: *const u16, access: u32) -> Handle;
    fn QueryServiceStatus(service: Handle, status: *mut ServiceStatus) -> Bool;
    #[link_name = "ControlService"]
    fn ControlServiceLocal(service: Handle, control: u32, status: *mut ServiceStatus) -> Bool;
    fn StartServiceW(service: Handle, argc: u32, argv: *const *const u16) -> Bool;
    fn CloseServiceHandle(obj: Handle) -> Bool;
    fn RegOpenKeyExW(key: Handle, subkey: *const u16, options: u32, sam: u32, result: *mut Handle) -> i32;
    fn RegQueryValueExW(
        key: Handle,
        value: *const u16,
        reserved: *mut u32,
        typ: *mut u32,
        data: *mut u8,
        size: *mut u32,
    ) -> i32;
    fn RegCloseKey(key: Handle) -> i32;
}

#[repr(C)]
#[derive(Clone, Copy, Default)]
struct ServiceStatus {
    service_type: u32,
    current_state: u32,
    controls_accepted: u32,
    win32_exit_code: u32,
    service_specific_exit_code: u32,
    check_point: u32,
    wait_hint: u32,
}

const HKEY_LOCAL_MACHINE: Handle = 0x8000_0000usize as Handle;
const KEY_QUERY_VALUE: u32 = 0x0001;
const SC_MANAGER_CONNECT: u32 = 0x0001;
const SERVICE_QUERY_STATUS: u32 = 0x0004;
const SERVICE_STOP: u32 = 0x0020;
const SERVICE_START: u32 = 0x0010;
const SERVICE_CONTROL_STOP: u32 = 1;
const SERVICE_STOPPED: u32 = 1;
const SERVICE_START_PENDING: u32 = 2;
const SERVICE_STOP_PENDING: u32 = 3;
const SERVICE_RUNNING: u32 = 4;
const ERROR_ACCESS_DENIED: u32 = 5;
const ERROR_SERVICE_DOES_NOT_EXIST: u32 = 1060;
const ERROR_SERVICE_NOT_ACTIVE: u32 = 1062;
const ERROR_SERVICE_ALREADY_RUNNING: u32 = 1056;

fn ok(text: &str) -> i32 {
    set_message(text);
    Status::Ok as i32
}

fn fail(status: Status, text: &str) -> i32 {
    set_message(text);
    status as i32
}

fn win_error_text(code: u32) -> String {
    match code {
        ERROR_ACCESS_DENIED => "错误 5（权限不足）".to_string(),
        ERROR_SERVICE_DOES_NOT_EXIST => "服务不存在".to_string(),
        ERROR_SERVICE_NOT_ACTIVE => "服务本来就没在运行".to_string(),
        other => format!("错误 {}", other),
    }
}

// ───────────────────────── 一键修复（体检批量修复） ─────────────────────────

static AUTO_REPAIR_JSON: JsonSlot = JsonSlot::new();

pub fn get_auto_repair_json() -> *const u8 {
    AUTO_REPAIR_JSON.ptr()
}

/// flags 位：1 图标缓存 / 2 DNS 缓存 / 4 网络协议栈 / 8 电源方案 / 16 自动校时。
pub fn auto_repair_health(flags: i32) -> i32 {
    const ALL: i32 = 0x1F;
    if flags == 0 || (flags & !ALL) != 0 {
        return fail(Status::InvalidArgument, "没有选择要自动修复的项目");
    }
    let steps: [(&str, &str, i32); 5] = [
        ("icons", "图标缓存", 1),
        ("dns", "DNS 缓存", 2),
        ("net", "网络协议栈", 4),
        ("power", "电源方案", 8),
        ("time", "自动校时", 16),
    ];
    let mut entries: Vec<String> = Vec::new();
    let mut ok_count = 0usize;
    let mut fail_count = 0usize;
    for (id, name, bit) in steps {
        if flags & bit == 0 {
            continue;
        }
        let status = match bit {
            1 => crate::desktop::repair_shell_icons(3),
            2 => crate::net::flush_dns_cache(),
            4 => crate::net::reset_network_stack(),
            8 => crate::power::ensure_balanced_scheme(),
            _ => crate::power::enable_time_sync(),
        };
        let message = crate::status::last_message_string();
        let success = status == 0;
        if success {
            ok_count += 1;
        } else {
            fail_count += 1;
        }
        entries.push(format!(
            "{{\"id\":\"{}\",\"name\":\"{}\",\"ok\":{},\"message\":\"{}\"}}",
            json_escape(id),
            json_escape(name),
            if success { "true" } else { "false" },
            json_escape(&message)
        ));
    }
    let json = format!("[{}]", entries.join(","));
    AUTO_REPAIR_JSON.set(&json);
    let summary = format!("一键修复完成：成功 {} 项，失败 {} 项", ok_count, fail_count);
    set_message(&summary);
    Status::Ok as i32
}

// ───────────────────────── Windows 更新组件修复 ─────────────────────────

fn reg_dword(subkey: &str, name: &str) -> Option<u32> {
    unsafe {
        let mut h: Handle = ptr::null_mut();
        let k = to_wide(subkey);
        if RegOpenKeyExW(HKEY_LOCAL_MACHINE, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) != 0 {
            return None;
        }
        let mut data = [0u8; 4];
        let mut size = 4u32;
        let mut typ = 0u32;
        let v = to_wide(name);
        let rc = RegQueryValueExW(h, v.as_ptr(), ptr::null_mut(), &mut typ, data.as_mut_ptr(), &mut size);
        RegCloseKey(h);
        if rc == 0 && size >= 4 {
            Some(u32::from_le_bytes(data))
        } else {
            None
        }
    }
}

/// 处于「彻底暂停」时：更新策略关闭或三个更新服务启动类型被置为禁用。
fn is_update_fully_paused() -> bool {
    if reg_dword("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", "NoAutoUpdate") == Some(1) {
        return true;
    }
    for svc in ["wuauserv", "UsoSvc", "WaaSMedicSvc"] {
        if reg_dword(&format!("SYSTEM\\CurrentControlSet\\Services\\{}", svc), "Start") == Some(4) {
            return true;
        }
    }
    false
}

fn service_state(scm: Handle, name: &str) -> Result<Option<u32>, String> {
    unsafe {
        let w = to_wide(name);
        let svc = OpenServiceW(scm, w.as_ptr(), SERVICE_QUERY_STATUS);
        if svc.is_null() {
            let err = GetLastError();
            if err == ERROR_SERVICE_DOES_NOT_EXIST {
                return Ok(None);
            }
            return Err(win_error_text(err));
        }
        let mut st = ServiceStatus::default();
        let rc = QueryServiceStatus(svc, &mut st);
        let err = if rc == 0 { GetLastError() } else { 0 };
        CloseServiceHandle(svc);
        if rc == 0 {
            Err(win_error_text(err))
        } else {
            Ok(Some(st.current_state))
        }
    }
}

fn wait_service_state(scm: Handle, name: &str, target: u32, timeout_ms: u64) -> bool {
    let start = Instant::now();
    loop {
        match service_state(scm, name) {
            Ok(Some(state)) if state == target => return true,
            Ok(None) => return false,
            _ => {}
        }
        if start.elapsed().as_millis() as u64 >= timeout_ms {
            return false;
        }
        std::thread::sleep(Duration::from_millis(250));
    }
}

/// 停止一个服务；返回它原本是否在运行。
fn stop_service(scm: Handle, name: &str) -> Result<bool, String> {
    match service_state(scm, name) {
        Ok(None) => return Ok(false),
        Ok(Some(state)) if state == SERVICE_STOPPED => return Ok(false),
        Ok(Some(_)) => {}
        Err(text) => return Err(text),
    }
    unsafe {
        let w = to_wide(name);
        let svc = OpenServiceW(scm, w.as_ptr(), SERVICE_STOP | SERVICE_QUERY_STATUS);
        if svc.is_null() {
            let err = GetLastError();
            if err == ERROR_SERVICE_DOES_NOT_EXIST {
                return Ok(false);
            }
            return Err(win_error_text(err));
        }
        let mut st = ServiceStatus::default();
        let rc = ControlServiceLocal(svc, SERVICE_CONTROL_STOP, &mut st);
        let ctrl_err = if rc == 0 { GetLastError() } else { 0 };
        CloseServiceHandle(svc);
        if wait_service_state(scm, name, SERVICE_STOPPED, 18_000) {
            Ok(true)
        } else if ctrl_err != 0 && ctrl_err != ERROR_SERVICE_NOT_ACTIVE {
            Err(win_error_text(ctrl_err))
        } else {
            Err("停止超时".to_string())
        }
    }
}

fn start_service(scm: Handle, name: &str) -> Result<(), String> {
    match service_state(scm, name) {
        Ok(Some(SERVICE_RUNNING)) => return Ok(()),
        Ok(None) => return Ok(()),
        _ => {}
    }
    unsafe {
        let w = to_wide(name);
        let svc = OpenServiceW(scm, w.as_ptr(), SERVICE_START | SERVICE_QUERY_STATUS);
        if svc.is_null() {
            let err = GetLastError();
            if err == ERROR_SERVICE_DOES_NOT_EXIST {
                return Ok(());
            }
            return Err(win_error_text(err));
        }
        let rc = StartServiceW(svc, 0, ptr::null());
        let err = if rc == 0 { GetLastError() } else { 0 };
        CloseServiceHandle(svc);
        if rc == 0 && err != ERROR_SERVICE_ALREADY_RUNNING && err != ERROR_SERVICE_NOT_ACTIVE {
            return Err(win_error_text(err));
        }
        if wait_service_state(scm, name, SERVICE_RUNNING, 12_000) {
            Ok(())
        } else {
            Err("启动超时".to_string())
        }
    }
}

fn timestamp_text() -> String {
    unsafe {
        let mut st = SystemTime::default();
        GetLocalTime(&mut st);
        format!(
            "{:04}{:02}{:02}-{:02}{:02}{:02}",
            st.year, st.month, st.day, st.hour, st.minute, st.second
        )
    }
}

fn backup_path_for(path: &Path) -> PathBuf {
    let base = format!("{}.old-{}", path.to_string_lossy(), timestamp_text());
    let mut candidate = PathBuf::from(&base);
    let mut index = 2u32;
    while candidate.exists() {
        candidate = PathBuf::from(format!("{}-{}", base, index));
        index += 1;
    }
    candidate
}

fn io_error_text(err: &std::io::Error) -> String {
    match err.raw_os_error() {
        Some(5) => "没有权限".to_string(),
        Some(32) | Some(33) => "可能仍被占用".to_string(),
        Some(code) => format!("错误 {}", code),
        None => err.to_string(),
    }
}

/// 目录存在就改名为带时间戳的 .old 备份；返回 Ok(Some(备份名)) / Ok(None)(目录不存在) / Err(原因)。
fn rename_with_backup(path: &Path) -> Result<Option<String>, String> {
    if !path.exists() {
        return Ok(None);
    }
    let dest = backup_path_for(path);
    match std::fs::rename(path, &dest) {
        Ok(()) => {
            let name = dest
                .file_name()
                .map(|n| n.to_string_lossy().into_owned())
                .unwrap_or_else(|| dest.to_string_lossy().into_owned());
            Ok(Some(name))
        }
        Err(err) => Err(io_error_text(&err)),
    }
}

pub fn repair_update_components() -> i32 {
    if !crate::sysinfo::is_elevated() {
        return fail(Status::ElevationRequired, "修复更新组件需要管理员权限");
    }
    unsafe {
        let scm = OpenSCManagerW(ptr::null(), ptr::null(), SC_MANAGER_CONNECT);
        if scm.is_null() {
            let err = GetLastError();
            if err == ERROR_ACCESS_DENIED {
                return fail(Status::ElevationRequired, "修复更新组件需要管理员权限");
            }
            return fail(Status::Error, &format!("打开服务管理器失败（{}）", win_error_text(err)));
        }

        let paused = is_update_fully_paused();
        let services = ["wuauserv", "bits", "cryptsvc", "dosvc"];
        let mut running_before: Vec<&str> = Vec::new();
        let mut stop_errors: Vec<String> = Vec::new();
        for name in services {
            if let Ok(Some(state)) = service_state(scm, name) {
                if state == SERVICE_RUNNING || state == SERVICE_START_PENDING || state == SERVICE_STOP_PENDING {
                    running_before.push(name);
                }
            }
            if let Err(reason) = stop_service(scm, name) {
                stop_errors.push(format!("{}（{}）", name, reason));
            }
        }

        let root = std::env::var("SystemRoot").unwrap_or_else(|_| "C:\\Windows".to_string());
        let dirs = [
            ("SoftwareDistribution", PathBuf::from(format!("{}\\SoftwareDistribution", root))),
            ("catroot2", PathBuf::from(format!("{}\\System32\\catroot2", root))),
        ];
        let mut renamed: Vec<&str> = Vec::new();
        let mut missing: Vec<&str> = Vec::new();
        let mut rename_errors: Vec<String> = Vec::new();
        for (label, dir) in &dirs {
            match rename_with_backup(dir) {
                Ok(Some(_)) => renamed.push(label),
                Ok(None) => missing.push(label),
                Err(reason) => rename_errors.push(format!("{} 改名失败（{}）", label, reason)),
            }
        }

        let mut start_errors: Vec<String> = Vec::new();
        if !paused {
            for name in &running_before {
                if let Err(reason) = start_service(scm, *name) {
                    start_errors.push(format!("{}（{}）", name, reason));
                }
            }
        }
        CloseServiceHandle(scm);

        let mut message = if renamed.len() == 2 {
            "已修复更新组件：SoftwareDistribution 与 catroot2 已改名备份，下次更新会自动重建干净缓存".to_string()
        } else if renamed.len() == 1 {
            format!("已修复更新组件：{} 已改名备份", renamed[0])
        } else if missing.len() == 2 {
            "更新缓存目录本来就不存在，无需清理".to_string()
        } else {
            "更新组件检查完成".to_string()
        };
        if !missing.is_empty() && renamed.len() > 0 {
            message.push_str(&format!("；{} 本来就不存在", missing.join("、")));
        }
        if !start_errors.is_empty() {
            message.push_str(&format!("；原本在运行的服务没能全部拉起：{}", start_errors.join("、")));
        } else if paused && !running_before.is_empty() {
            message.push_str("；当前处于彻底暂停，更新服务保持停用");
        } else if paused {
            message.push_str("；当前处于彻底暂停，更新服务保持停用");
        }
        if !stop_errors.is_empty() {
            message.push_str(&format!("；停止服务失败：{}", stop_errors.join("、")));
        }
        if !rename_errors.is_empty() {
            message.push_str(&format!("；{}", rename_errors.join("；")));
        }

        if stop_errors.is_empty() && rename_errors.is_empty() && start_errors.is_empty() {
            ok(&message)
        } else {
            let status = if message.contains("权限不足") || message.contains("错误 5") {
                Status::ElevationRequired
            } else {
                Status::Error
            };
            fail(status, &message)
        }
    }
}