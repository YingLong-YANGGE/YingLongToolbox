//! 块⑤ 体检：14 个健康项。
//! 输出 {"items":[{"id","state","n0","n1","n2","flag"}...],"elevated":true}
//! state: 0 Ok / 1 Warn / 2 Bad / 3 Skip

use crate::status::{set_message, JsonSlot, Status};
use crate::util::to_wide;
use std::ffi::c_void;
use std::ptr;

type Hkey = *mut c_void;
type Handle = *mut c_void;
const HKEY_CURRENT_USER: Hkey = 0x8000_0001usize as Hkey;
const HKEY_LOCAL_MACHINE: Hkey = 0x8000_0002usize as Hkey;
const KEY_QUERY_VALUE: u32 = 0x0001;
const RRF_RT_REG_DWORD: u32 = 0x0000_0010;
const RRF_RT_REG_MULTI_SZ: u32 = 0x0000_0020;
const ERROR_NO_MORE_ITEMS: i32 = 259;
const INVALID_HANDLE_VALUE: Handle = -1isize as Handle;
const DIGCF_PRESENT: u32 = 0x0000_0002;
const DIGCF_ALLCLASSES: u32 = 0x0000_0004;

static HEALTH_JSON: JsonSlot = JsonSlot::new();

#[repr(C)]
struct MemoryStatusEx {
    dw_length: u32,
    dw_memory_load: u32,
    ull_total_phys: u64,
    ull_avail_phys: u64,
    ull_total_page_file: u64,
    ull_avail_page_file: u64,
    ull_total_virtual: u64,
    ull_avail_virtual: u64,
    ull_avail_extended_virtual: u64,
}

#[repr(C)]
struct SpDeviceInfoData {
    cb_size: u32,
    class_guid: [u8; 16],
    dev_inst: u32,
    reserved: usize,
}

#[link(name = "kernel32")]
extern "system" {
    fn GlobalMemoryStatusEx(buf: *mut MemoryStatusEx) -> i32;
    fn GetDiskFreeSpaceExW(
        path: *const u16,
        free_avail: *mut u64,
        total: *mut u64,
        free_total: *mut u64,
    ) -> i32;
    fn GetWindowsDirectoryW(buf: *mut u16, size: u32) -> u32;
    fn DeviceIoControl(
        device: Handle,
        code: u32,
        in_buf: *mut c_void,
        in_size: u32,
        out_buf: *mut c_void,
        out_size: u32,
        returned: *mut u32,
        overlapped: *mut c_void,
    ) -> i32;
    fn CreateFileW(
        name: *const u16,
        access: u32,
        share: u32,
        sa: *mut c_void,
        disposition: u32,
        flags: u32,
        template: Handle,
    ) -> Handle;
    fn CloseHandle(h: Handle) -> i32;
}

#[link(name = "advapi32")]
extern "system" {
    #[link_name = "RegGetValueW"]
    fn RegGetValueW_h(
        hkey: Hkey,
        subkey: *const u16,
        value: *const u16,
        flags: u32,
        ty: *mut u32,
        data: *mut c_void,
        size: *mut u32,
    ) -> i32;
    #[link_name = "RegOpenKeyExW"]
    fn RegOpenKeyExW_h(hkey: Hkey, subkey: *const u16, options: u32, sam: u32, result: *mut Hkey) -> i32;
    #[link_name = "RegQueryValueExW"]
    fn RegQueryValueExW_h(
        hkey: Hkey,
        name: *const u16,
        reserved: *mut u32,
        ty: *mut u32,
        data: *mut u8,
        size: *mut u32,
    ) -> i32;
    #[link_name = "RegEnumValueW"]
    fn RegEnumValueW_h(
        hkey: Hkey,
        index: u32,
        name: *mut u16,
        name_size: *mut u32,
        reserved: *mut u32,
        ty: *mut u32,
        data: *mut u8,
        data_size: *mut u32,
    ) -> i32;
    #[link_name = "RegCloseKey"]
    fn RegCloseKey_h(hkey: Hkey) -> i32;
}

#[link(name = "setupapi")]
extern "system" {
    #[link_name = "SetupDiGetClassDevsW"]
    fn SetupDiGetClassDevsW_h(guid: *const u8, enumerator: *const u16, parent: Handle, flags: u32) -> Handle;
    #[link_name = "SetupDiEnumDeviceInfo"]
    fn SetupDiEnumDeviceInfo_h(set: Handle, index: u32, data: *mut SpDeviceInfoData) -> i32;
    #[link_name = "SetupDiDestroyDeviceInfoList"]
    fn SetupDiDestroyDeviceInfoList_h(set: Handle) -> i32;
}

#[link(name = "cfgmgr32")]
extern "system" {
    fn CM_Get_DevNode_Status(status: *mut u32, problem: *mut u32, dn: u32, flags: u32) -> u32;
}

unsafe fn read_reg_dword(root: Hkey, subkey: &str, value: &str) -> Option<u32> {
    let k = to_wide(subkey);
    let v = to_wide(value);
    let mut data: u32 = 0;
    let mut size: u32 = 4;
    let rc = RegGetValueW_h(root, k.as_ptr(), v.as_ptr(), RRF_RT_REG_DWORD, ptr::null_mut(), &mut data as *mut u32 as *mut c_void, &mut size);
    if rc == 0 {
        Some(data)
    } else {
        None
    }
}

unsafe fn read_reg_multi_sz(root: Hkey, subkey: &str, value: &str) -> Option<Vec<String>> {
    let k = to_wide(subkey);
    let v = to_wide(value);
    let mut size: u32 = 0;
    let rc = RegGetValueW_h(root, k.as_ptr(), v.as_ptr(), RRF_RT_REG_MULTI_SZ, ptr::null_mut(), ptr::null_mut(), &mut size);
    if rc != 0 && rc != 234 {
        return None;
    }
    if size == 0 {
        return Some(Vec::new());
    }
    let mut buf = vec![0u16; (size as usize) / 2 + 1];
    let mut sz = (buf.len() * 2) as u32;
    let rc2 = RegGetValueW_h(root, k.as_ptr(), v.as_ptr(), RRF_RT_REG_MULTI_SZ, ptr::null_mut(), buf.as_mut_ptr() as *mut c_void, &mut sz);
    if rc2 != 0 {
        return None;
    }
    let mut out = Vec::new();
    let mut i = 0usize;
    let limit = (sz as usize) / 2;
    while i < limit && i < buf.len() {
        let mut s = Vec::new();
        while i < limit && buf[i] != 0 {
            s.push(buf[i]);
            i += 1;
        }
        if !s.is_empty() {
            out.push(String::from_utf16_lossy(&s));
        }
        i += 1;
    }
    Some(out)
}

fn item_json(id: &str, state: i32, n0: i64, n1: i64, n2: i64, flag: i64) -> String {
    format!(
        "{{\"id\":\"{}\",\"state\":{},\"n0\":{},\"n1\":{},\"n2\":{},\"flag\":{}}}",
        id, state, n0, n1, n2, flag
    )
}

fn disk_item() -> String {
    unsafe {
        let mut wd = [0u16; 260];
        let n = GetWindowsDirectoryW(wd.as_mut_ptr(), 260);
        let mut root_path = if n >= 2 {
            String::from_utf16_lossy(&wd[..2]) + "\\"
        } else {
            "C:\\".to_string()
        };
        if root_path.len() < 3 {
            root_path = "C:\\".to_string();
        }
        let w = to_wide(&root_path);
        let mut free_avail: u64 = 0;
        let mut total: u64 = 0;
        let mut free_total: u64 = 0;
        if GetDiskFreeSpaceExW(w.as_ptr(), &mut free_avail, &mut total, &mut free_total) == 0 {
            return item_json("disk", 3, 0, 0, 0, 0);
        }
        let pct = if total > 0 { (free_avail as u128 * 100 / total as u128) as i32 } else { 100 };
        let state = if pct < 5 { 2 } else if pct < 15 { 1 } else { 0 };
        item_json("disk", state, free_avail as i64, total as i64, 0, 0)
    }
}

fn memory_item() -> (String, u64) {
    unsafe {
        let mut m = MemoryStatusEx {
            dw_length: std::mem::size_of::<MemoryStatusEx>() as u32,
            dw_memory_load: 0,
            ull_total_phys: 0,
            ull_avail_phys: 0,
            ull_total_page_file: 0,
            ull_avail_page_file: 0,
            ull_total_virtual: 0,
            ull_avail_virtual: 0,
            ull_avail_extended_virtual: 0,
        };
        if GlobalMemoryStatusEx(&mut m) == 0 || m.ull_total_phys == 0 {
            return (item_json("memory", 3, 0, 0, 0, 0), 0);
        }
        let used = m.ull_total_phys.saturating_sub(m.ull_avail_phys);
        let pct = used as u128 * 100 / m.ull_total_phys as u128;
        let state = if pct > 90 {
            2
        } else if pct > 80 {
            1
        } else {
            0
        };
        (item_json("memory", state, used as i64, m.ull_total_phys as i64, 0, 0), m.ull_total_phys)
    }
}

fn pagefile_item(total_phys: u64) -> String {
    let n1 = (total_phys / 1_048_576) as i64;
    unsafe {
        let entries = read_reg_multi_sz(
            HKEY_LOCAL_MACHINE,
            "SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management",
            "PagingFiles",
        )
        .unwrap_or_default();
        let mut enabled = false;
        let mut fixed_mb: i64 = 0;
        for e in &entries {
            let t = e.trim();
            if t.is_empty() {
                continue;
            }
            let parts: Vec<&str> = t.split_whitespace().collect();
            if parts.is_empty() {
                continue;
            }
            enabled = true;
            let initial: i64 = parts.get(1).and_then(|s| s.parse().ok()).unwrap_or(0);
            if initial > 0 && fixed_mb == 0 {
                fixed_mb = initial;
            }
        }
        let flag = if enabled { 1 } else { 0 };
        let state = if !enabled {
            2
        } else if fixed_mb != 0 && fixed_mb < n1 / 4 {
            1
        } else {
            0
        };
        item_json("pagefile", state, fixed_mb, n1, 0, flag)
    }
}

unsafe fn count_run_key(root: Hkey, subkey: &str, approved_subkey: Option<&str>) -> (i64, i64) {
    let mut h: Hkey = ptr::null_mut();
    let k = to_wide(subkey);
    if RegOpenKeyExW_h(root, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) != 0 {
        return (0, 0);
    }
    let mut approved: Hkey = ptr::null_mut();
    let mut has_approved = false;
    if let Some(ap) = approved_subkey {
        let ak = to_wide(ap);
        if RegOpenKeyExW_h(root, ak.as_ptr(), 0, KEY_QUERY_VALUE, &mut approved) == 0 {
            has_approved = true;
        }
    }
    let mut total = 0i64;
    let mut enabled = 0i64;
    let mut index = 0u32;
    loop {
        let mut name = [0u16; 512];
        let mut name_size: u32 = 512;
        let rc = RegEnumValueW_h(h, index, name.as_mut_ptr(), &mut name_size, ptr::null_mut(), ptr::null_mut(), ptr::null_mut(), ptr::null_mut());
        if rc == ERROR_NO_MORE_ITEMS || rc != 0 {
            break;
        }
        index += 1;
        total += 1;
        let mut disabled = false;
        if has_approved {
            let mut data = [0u8; 32];
            let mut size: u32 = 32;
            let rc2 = RegQueryValueExW_h(approved, name.as_ptr(), ptr::null_mut(), ptr::null_mut(), data.as_mut_ptr(), &mut size);
            if rc2 == 0 && size >= 1 && (data[0] & 1) != 0 {
                disabled = true;
            }
        }
        if !disabled {
            enabled += 1;
        }
    }
    if has_approved {
        RegCloseKey_h(approved);
    }
    RegCloseKey_h(h);
    (enabled, total)
}

unsafe fn count_startup_folder(root: Hkey, dir: &str, approved_subkey: &str) -> (i64, i64) {
    let rd = match std::fs::read_dir(dir) {
        Ok(r) => r,
        Err(_) => return (0, 0),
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
    let mut approved: Hkey = ptr::null_mut();
    let mut has_approved = false;
    let ak = to_wide(approved_subkey);
    if RegOpenKeyExW_h(root, ak.as_ptr(), 0, KEY_QUERY_VALUE, &mut approved) == 0 {
        has_approved = true;
    }
    let mut enabled = 0i64;
    let mut total = 0i64;
    for fname in names {
        total += 1;
        let mut disabled = false;
        if has_approved {
            let wname = to_wide(&fname);
            let mut data = [0u8; 32];
            let mut size: u32 = 32;
            let rc = RegQueryValueExW_h(approved, wname.as_ptr(), ptr::null_mut(), ptr::null_mut(), data.as_mut_ptr(), &mut size);
            if rc == 0 && size >= 1 && (data[0] & 1) != 0 {
                disabled = true;
            }
        }
        if !disabled {
            enabled += 1;
        }
    }
    if has_approved {
        RegCloseKey_h(approved);
    }
    (enabled, total)
}

fn startup_item() -> String {
    unsafe {
        let mut enabled = 0i64;
        let mut total = 0i64;
        let cases: [(Hkey, &str, &str, Option<&str>); 8] = [
            (HKEY_CURRENT_USER, "Software\\Microsoft\\Windows\\CurrentVersion\\Run", "hkcu", Some("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run")),
            (HKEY_CURRENT_USER, "Software\\Microsoft\\Windows\\CurrentVersion\\RunOnce", "hkcu-once", None),
            (HKEY_LOCAL_MACHINE, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", "hklm", Some("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run")),
            (HKEY_LOCAL_MACHINE, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\RunOnce", "hklm-once", None),
            (HKEY_LOCAL_MACHINE, "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Run", "hklm32", Some("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run32")),
            (HKEY_LOCAL_MACHINE, "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\RunOnce", "hklm32-once", None),
            (HKEY_LOCAL_MACHINE, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer\\Run", "policy", None),
            (HKEY_CURRENT_USER, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer\\Run", "policy-user", None),
        ];
        for (root, sub, _tag, appr) in cases {
            let (e, t) = count_run_key(root, sub, appr);
            enabled += e;
            total += t;
        }
        let appdata = std::env::var("APPDATA").unwrap_or_default();
        let programdata = std::env::var("ProgramData").unwrap_or_else(|_| "C:\\ProgramData".to_string());
        let (e, t) = count_startup_folder(
            HKEY_CURRENT_USER,
            &format!("{}\\Microsoft\\Windows\\Start Menu\\Programs\\Startup", appdata),
            "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder",
        );
        enabled += e;
        total += t;
        let (e, t) = count_startup_folder(
            HKEY_LOCAL_MACHINE,
            &format!("{}\\Microsoft\\Windows\\Start Menu\\Programs\\Startup", programdata),
            "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder",
        );
        enabled += e;
        total += t;
        // 数量是短小的数字，直接放字段里
        let _ = &mut enabled;
        item_json("startup", 0, enabled, total, 0, 0)
    }
}

fn reboot_pending() -> bool {
    unsafe {
        let checks = [
            "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\RebootPending",
            "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WindowsUpdate\\Auto Update\\RebootRequired",
        ];
        for sub in checks {
            let mut h: Hkey = ptr::null_mut();
            let k = to_wide(sub);
            if RegOpenKeyExW_h(HKEY_LOCAL_MACHINE, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) == 0 {
                RegCloseKey_h(h);
                return true;
            }
        }
        let mut h: Hkey = ptr::null_mut();
        let k = to_wide("SYSTEM\\CurrentControlSet\\Control\\Session Manager");
        if RegOpenKeyExW_h(HKEY_LOCAL_MACHINE, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) == 0 {
            let name = to_wide("PendingFileRenameOperations");
            let mut size: u32 = 0;
            let rc = RegQueryValueExW_h(h, name.as_ptr(), ptr::null_mut(), ptr::null_mut(), ptr::null_mut(), &mut size);
            RegCloseKey_h(h);
            if rc == 0 && size > 2 {
                return true;
            }
        }
        false
    }
}

fn reboot_item() -> String {
    let pending = reboot_pending();
    item_json("reboot", if pending { 1 } else { 0 }, if pending { 1 } else { 0 }, 0, 0, 0)
}

fn icons_item() -> String {
    let local = std::env::var("LOCALAPPDATA").unwrap_or_default();
    let mut total: u64 = 0;
    if !local.is_empty() {
        let db = format!("{}\\IconCache.db", local);
        if let Ok(md) = std::fs::metadata(&db) {
            total += md.len();
        }
        let dir = format!("{}\\Microsoft\\Windows\\Explorer", local);
        if let Ok(rd) = std::fs::read_dir(&dir) {
            for ent in rd.flatten() {
                let name = ent.file_name().to_string_lossy().to_lowercase();
                if name.starts_with("iconcache") && name.ends_with(".db") {
                    if let Ok(md) = ent.metadata() {
                        if md.is_file() {
                            total += md.len();
                        }
                    }
                }
            }
        }
    }
    let state = if total > 100 * 1024 * 1024 {
        2
    } else if total > 30 * 1024 * 1024 {
        1
    } else {
        0
    };
    item_json("icons", state, total as i64, 0, 0, 0)
}

fn dns_item() -> String {
    let (total, with_dns, any_up) = crate::net::health_dns_summary();
    if !any_up {
        return item_json("dns", 3, 0, 0, 0, 0);
    }
    let state = if with_dns == 0 || total == 0 { 2 } else { 0 };
    item_json("dns", state, total as i64, with_dns as i64, 0, 0)
}

fn net_item() -> String {
    let (ms, flag) = crate::net::health_net_probe();
    let state = if flag == 3 { 0 } else if flag == 0 { 2 } else { 1 };
    item_json("net", state, ms as i64, 0, 0, flag as i64)
}

fn battery_item() -> String {
    match crate::battery::read_battery() {
        Ok(b) if b.present => {
            let pct = if b.designed_mwh > 0 {
                (b.full_mwh as i64 * 100 / b.designed_mwh as i64) as i64
            } else {
                0
            };
            let state = if pct < 60 {
                2
            } else if pct < 80 {
                1
            } else {
                0
            };
            item_json("battery", state, b.designed_mwh as i64, b.full_mwh as i64, b.cycle_count as i64, pct)
        }
        _ => item_json("battery", 3, 0, 0, 0, 0),
    }
}

fn power_item() -> String {
    match crate::power::health_power_summary() {
        Some((code, ac_video)) => {
            let state = if code == 2 {
                2
            } else if ac_video == 0 {
                1
            } else {
                0
            };
            item_json("power", state, code as i64, ac_video as i64, 0, 0)
        }
        None => item_json("power", 3, 0, 0, 0, 0),
    }
}

fn time_item() -> String {
    let start = unsafe { read_reg_dword(HKEY_LOCAL_MACHINE, "SYSTEM\\CurrentControlSet\\Services\\W32Time", "Start") }.unwrap_or(2);
    let state = if start == 2 { 0 } else { 1 };
    item_json("time", state, start as i64, 0, 0, 0)
}

fn uptime_item() -> String {
    let secs = crate::sysinfo::uptime_seconds();
    let days = secs / 86400;
    let state = if days > 14 {
        2
    } else if days > 7 {
        1
    } else {
        0
    };
    item_json("uptime", state, secs as i64, 0, 0, 0)
}

fn devices_item() -> String {
    unsafe {
        let set = SetupDiGetClassDevsW_h(ptr::null(), ptr::null(), ptr::null_mut(), DIGCF_PRESENT | DIGCF_ALLCLASSES);
        if set == INVALID_HANDLE_VALUE || set.is_null() {
            return item_json("devices", 3, 0, 0, 0, 0);
        }
        let mut total: i64 = 0;
        let mut problems: i64 = 0;
        let mut index = 0u32;
        loop {
            let mut data = SpDeviceInfoData {
                cb_size: std::mem::size_of::<SpDeviceInfoData>() as u32,
                class_guid: [0u8; 16],
                dev_inst: 0,
                reserved: 0,
            };
            if SetupDiEnumDeviceInfo_h(set, index, &mut data) == 0 {
                break;
            }
            index += 1;
            total += 1;
            let mut status: u32 = 0;
            let mut problem: u32 = 0;
            let rc = CM_Get_DevNode_Status(&mut status, &mut problem, data.dev_inst, 0);
            if rc == 0 && (problem != 0 || (status & 0x400) != 0) {
                problems += 1;
            }
        }
        SetupDiDestroyDeviceInfoList_h(set);
        let state = if problems > 0 { 2 } else { 0 };
        item_json("devices", state, problems, total, 0, 0)
    }
}

fn storage_item() -> String {
    unsafe {
        let path = to_wide("\\\\.\\PhysicalDrive0");
        let h = CreateFileW(path.as_ptr(), 0x8000_0000, 0x1 | 0x2, ptr::null_mut(), 3, 0, ptr::null_mut());
        if h == INVALID_HANDLE_VALUE || h.is_null() {
            return item_json("storage", 3, 0, 0, 0, 0);
        }
        let mut buf = vec![0u8; 516];
        let mut returned: u32 = 0;
        let rc = DeviceIoControl(
            h,
            0x002D_4440,
            ptr::null_mut(),
            0,
            buf.as_mut_ptr() as *mut c_void,
            buf.len() as u32,
            &mut returned,
            ptr::null_mut(),
        );
        CloseHandle(h);
        if rc == 0 {
            return item_json("storage", 3, 0, 0, 0, 0);
        }
        let predict = u32::from_le_bytes([buf[0], buf[1], buf[2], buf[3]]) != 0;
        let state = if predict { 2 } else { 0 };
        item_json("storage", state, 0, 0, 0, if predict { 1 } else { 0 })
    }
}

pub fn run_health_check() -> i32 {
    let disk = disk_item();
    let (memory, total_phys) = memory_item();
    let pagefile = pagefile_item(total_phys);
    let startup = startup_item();
    let reboot = reboot_item();
    let icons = icons_item();
    let dns = dns_item();
    let net = net_item();
    let battery = battery_item();
    let power = power_item();
    let time = time_item();
    let uptime = uptime_item();
    let devices = devices_item();
    let storage = storage_item();

    let items = [disk, memory, pagefile, startup, reboot, icons, dns, net, battery, power, time, uptime, devices, storage];
    let total = items.len();
    let mut attention = 0usize;
    for it in &items {
        // 数一下 state 为 1 / 2 的项
        if let Some(pos) = it.find("\"state\":") {
            let rest = &it[pos + 8..];
            let d: String = rest.chars().take_while(|c| c.is_ascii_digit()).collect();
            if let Ok(v) = d.parse::<i32>() {
                if v == 1 || v == 2 {
                    attention += 1;
                }
            }
        }
    }
    let mut json = String::from("{\"items\":[");
    for (i, it) in items.iter().enumerate() {
        if i > 0 {
            json.push(',');
        }
        json.push_str(it);
    }
    json.push_str("],\"elevated\":");
    json.push_str(if crate::sysinfo::is_elevated() { "true" } else { "false" });
    json.push('}');
    HEALTH_JSON.set(&json);
    set_message(&format!("体检完成：{} 项，{} 项需要留意", total, attention));
    Status::Ok as i32
}

pub fn get_health_json() -> *const u8 {
    HEALTH_JSON.ptr()
}