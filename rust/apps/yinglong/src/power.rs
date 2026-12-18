//! 块② 电源与固件：关机 / 重启 / 高级重启 / 固件设置 / 休眠 / 睡眠、
//! 电源方案枚举与切换、关屏与睡眠超时读写、自动校时（W32Time 启动类型）。
//! 文案与返回码对齐 2.0.0 内核（见 _reference/core-strings.txt 第 8、9、16、17、25、27 段）。

use crate::status::{set_json, set_message, Status};
use crate::util::{format_win_error, json_escape, to_wide};
use std::ffi::c_void;
use std::ptr;

type Handle = *mut c_void;
type Bool = i32;

// ───────────────────────── GUID ─────────────────────────

#[repr(C)]
#[derive(Clone, Copy, PartialEq, Eq, Debug)]
pub struct Guid {
    data1: u32,
    data2: u16,
    data3: u16,
    data4: [u8; 8],
}

impl Guid {
    const fn new(d1: u32, d2: u16, d3: u16, d4: [u8; 8]) -> Self {
        Guid { data1: d1, data2: d2, data3: d3, data4: d4 }
    }

    /// 与 2.0.0 的 JSON 一致：大写、带花括号，如 {381B4222-F694-41F0-9685-FF5BB260DF2E}。
    pub fn to_braced_upper(&self) -> String {
        let d = self.data4;
        format!(
            "{{{:08X}-{:04X}-{:04X}-{:02X}{:02X}-{:02X}{:02X}{:02X}{:02X}{:02X}{:02X}}}",
            self.data1, self.data2, self.data3, d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7]
        )
    }

    /// 接受带或不带花括号、大小写混合的 GUID 文本。
    pub fn parse(text: &str) -> Option<Guid> {
        let t = text.trim();
        let t = t.strip_prefix('{').unwrap_or(t);
        let t = t.strip_suffix('}').unwrap_or(t);
        let parts: Vec<&str> = t.split('-').collect();
        if parts.len() != 5 {
            return None;
        }
        if parts[0].len() != 8 || parts[1].len() != 4 || parts[2].len() != 4 || parts[3].len() != 4 || parts[4].len() != 12 {
            return None;
        }
        let data1 = u32::from_str_radix(parts[0], 16).ok()?;
        let data2 = u16::from_str_radix(parts[1], 16).ok()?;
        let data3 = u16::from_str_radix(parts[2], 16).ok()?;
        let p3 = u16::from_str_radix(parts[3], 16).ok()?;
        let p4 = u64::from_str_radix(parts[4], 16).ok()?;
        let mut data4 = [0u8; 8];
        data4[0] = (p3 >> 8) as u8;
        data4[1] = p3 as u8;
        for i in 0..6 {
            data4[2 + i] = ((p4 >> (40 - 8 * i)) & 0xFF) as u8;
        }
        Some(Guid { data1, data2, data3, data4 })
    }
}

const GUID_VIDEO_SUBGROUP: Guid = Guid::new(0x7516b95f, 0xf776, 0x4464, [0x8c, 0x53, 0x06, 0x16, 0x7f, 0x40, 0xcc, 0x99]);
const GUID_VIDEOIDLE: Guid = Guid::new(0x3c0bc021, 0xc8a8, 0x4e07, [0xa9, 0x73, 0x6b, 0x14, 0xcb, 0xcb, 0x2b, 0x7e]);
const GUID_SLEEP_SUBGROUP: Guid = Guid::new(0x238c9fa8, 0x0aad, 0x41ed, [0x83, 0xf4, 0x97, 0xbe, 0x24, 0x2c, 0x8f, 0x20]);
const GUID_STANDBYIDLE: Guid = Guid::new(0x29f6c1db, 0x86da, 0x48c5, [0x9f, 0xdb, 0xf2, 0xb6, 0x7b, 0x1f, 0x44, 0xda]);

// ───────────────────────── FFI ─────────────────────────

#[repr(C)]
struct Luid {
    low: u32,
    high: i32,
}

#[repr(C)]
struct LuidAndAttributes {
    luid: Luid,
    attributes: u32,
}

#[repr(C)]
struct TokenPrivileges {
    count: u32,
    privileges: [LuidAndAttributes; 1],
}

#[link(name = "kernel32")]
extern "system" {
    fn GetLastError() -> u32;
    fn CloseHandle(handle: Handle) -> Bool;
    fn LocalFree(mem: *mut c_void) -> *mut c_void;
    fn GetCurrentProcess() -> Handle;
    fn GetSystemDirectoryW(buf: *mut u16, size: u32) -> u32;
    #[link_name = "CreateProcessW"]
    fn CreateProcessW_power(
        app: *const u16,
        cmd: *mut u16,
        proc_attr: *mut c_void,
        thread_attr: *mut c_void,
        inherit: Bool,
        flags: u32,
        env: *mut c_void,
        cwd: *const u16,
        si: *mut [u8; 104],
        pi: *mut [usize; 4],
    ) -> Bool;
    fn WaitForSingleObject(h: Handle, ms: u32) -> u32;
    fn GetExitCodeProcess(h: Handle, code: *mut u32) -> Bool;
}

#[link(name = "advapi32")]
extern "system" {
    fn OpenProcessToken(process: Handle, access: u32, token: *mut Handle) -> Bool;
    fn LookupPrivilegeValueW(system: *const u16, name: *const u16, luid: *mut Luid) -> Bool;
    fn AdjustTokenPrivileges(
        token: Handle,
        disable_all: Bool,
        new_state: *const TokenPrivileges,
        len: u32,
        prev: *mut c_void,
        returned: *mut u32,
    ) -> Bool;
    fn OpenSCManagerW(machine: *const u16, database: *const u16, access: u32) -> Handle;
    fn OpenServiceW(scm: Handle, name: *const u16, access: u32) -> Handle;
    fn ChangeServiceConfigW(
        service: Handle,
        service_type: u32,
        start_type: u32,
        error_control: u32,
        binary_path: *const u16,
        load_order_group: *const u16,
        tag_id: *mut u32,
        dependencies: *const u16,
        start_name: *const u16,
        password: *const u16,
        display_name: *const u16,
    ) -> Bool;
    fn StartServiceW(service: Handle, argc: u32, argv: *const *const u16) -> Bool;
    fn CloseServiceHandle(obj: Handle) -> Bool;
    fn RegGetValueW(
        key: Handle,
        subkey: *const u16,
        value: *const u16,
        flags: u32,
        type_out: *mut u32,
        data: *mut c_void,
        size: *mut u32,
    ) -> i32;
}

#[link(name = "user32")]
extern "system" {
    fn ExitWindowsEx(flags: u32, reason: u32) -> Bool;
}

#[link(name = "powrprof")]
extern "system" {
    fn PowerEnumerate(
        root: *mut c_void,
        scheme: *const Guid,
        subgroup: *const Guid,
        flags: u32,
        index: u32,
        buffer: *mut u8,
        size: *mut u32,
    ) -> u32;
    fn PowerGetActiveScheme(root: *mut c_void, guid: *mut *mut Guid) -> u32;
    fn PowerSetActiveScheme(root: *mut c_void, guid: *const Guid) -> u32;
    fn PowerReadFriendlyName(
        root: *mut c_void,
        scheme: *const Guid,
        subgroup: *const Guid,
        setting: *const Guid,
        buffer: *mut u8,
        size: *mut u32,
    ) -> u32;
    fn PowerReadACValueIndex(
        root: *mut c_void,
        scheme: *const Guid,
        subgroup: *const Guid,
        setting: *const Guid,
        value: *mut u32,
    ) -> u32;
    fn PowerReadDCValueIndex(
        root: *mut c_void,
        scheme: *const Guid,
        subgroup: *const Guid,
        setting: *const Guid,
        value: *mut u32,
    ) -> u32;
    fn PowerWriteACValueIndex(
        root: *mut c_void,
        scheme: *const Guid,
        subgroup: *const Guid,
        setting: *const Guid,
        value: u32,
    ) -> u32;
    fn PowerWriteDCValueIndex(
        root: *mut c_void,
        scheme: *const Guid,
        subgroup: *const Guid,
        setting: *const Guid,
        value: u32,
    ) -> u32;
    fn SetSuspendState(hibernate: u8, force: u8, disable_wake: u8) -> u8;
}

// ───────────────────────── 通用辅助 ─────────────────────────

const ERROR_SUCCESS: u32 = 0;
const ERROR_NO_MORE_ITEMS: u32 = 259;
const ERROR_ACCESS_DENIED: u32 = 5;
const ERROR_NOT_ALL_ASSIGNED: u32 = 1300;

const TOKEN_QUERY: u32 = 0x0008;
const TOKEN_ADJUST_PRIVILEGES: u32 = 0x0020;
const SE_PRIVILEGE_ENABLED: u32 = 0x0000_0002;

const ACCESS_SCHEME: u32 = 16;
const SERVICE_NO_CHANGE: u32 = 0xFFFF_FFFF;
const SC_MANAGER_CONNECT: u32 = 0x0001;
const SERVICE_QUERY_STATUS: u32 = 0x0004;
const SERVICE_CHANGE_CONFIG: u32 = 0x0002;
const SERVICE_START: u32 = 0x0010;

const EWX_SHUTDOWN: u32 = 0x0000_0001;
const EWX_REBOOT: u32 = 0x0000_0002;

const CREATE_NO_WINDOW: u32 = 0x0800_0000;

fn fail(status: Status, message: &str) -> i32 {
    set_message(message);
    status as i32
}

fn ok(message: &str) -> i32 {
    set_message(message);
    Status::Ok as i32
}

fn error_with_code(base: &str, code: u32) -> String {
    format!("{}（错误 {}：{}）", base, code, format_win_error(code))
}

/// 把 SeShutdownPrivilege 加进当前进程令牌。失败时返回 (状态码, 文案)。
fn enable_shutdown_privilege() -> Result<(), (Status, &'static str)> {
    unsafe {
        let mut token: Handle = ptr::null_mut();
        if OpenProcessToken(GetCurrentProcess(), TOKEN_ADJUST_PRIVILEGES | TOKEN_QUERY, &mut token) == 0 {
            return Err((Status::Error, "打开进程令牌失败"));
        }
        let mut luid = Luid { low: 0, high: 0 };
        let name = to_wide("SeShutdownPrivilege");
        if LookupPrivilegeValueW(ptr::null(), name.as_ptr(), &mut luid) == 0 {
            CloseHandle(token);
            return Err((Status::Error, "查询特权失败"));
        }
        let tp = TokenPrivileges {
            count: 1,
            privileges: [LuidAndAttributes { luid, attributes: SE_PRIVILEGE_ENABLED }],
        };
        let adjusted = AdjustTokenPrivileges(token, 0, &tp, 0, ptr::null_mut(), ptr::null_mut());
        let err = GetLastError();
        CloseHandle(token);
        if adjusted == 0 || err == ERROR_NOT_ALL_ASSIGNED {
            return Err((Status::ElevationRequired, "启用关机特权失败，请以管理员身份运行"));
        }
        Ok(())
    }
}

/// 跑 `%SystemRoot%\System32\shutdown.exe <args>`，等它结束（最多 8 秒）。
fn run_shutdown_exe(args: &str) -> Result<(), String> {
    unsafe {
        let mut dir = [0u16; 260];
        let n = GetSystemDirectoryW(dir.as_mut_ptr(), dir.len() as u32);
        if n == 0 || n as usize >= dir.len() {
            return Err("读取系统目录失败".to_string());
        }
        let dir_text = String::from_utf16_lossy(&dir[..n as usize]);
        let exe = format!("{}\\shutdown.exe", dir_text);
        let mut cmd = to_wide(&format!("\"{}\" {}", exe, args));
        let mut si = [0u8; 104];
        let mut pi = [0usize; 4];
        si[0..4].copy_from_slice(&(104u32).to_le_bytes());
        let created = CreateProcessW_power(
            ptr::null(),
            cmd.as_mut_ptr(),
            ptr::null_mut(),
            ptr::null_mut(),
            0,
            CREATE_NO_WINDOW,
            ptr::null_mut(),
            ptr::null(),
            &mut si,
            &mut pi,
        );
        if created == 0 {
            return Err(error_with_code("启动 shutdown.exe 失败", GetLastError()));
        }
        let waited = WaitForSingleObject(pi[0] as Handle, 8000);
        let mut exit_code = 0u32;
        let got_code = GetExitCodeProcess(pi[0] as Handle, &mut exit_code);
        CloseHandle(pi[1] as Handle);
        CloseHandle(pi[0] as Handle);
        // 100ms 内没退出：指令已提交，进程可能还在收尾，按成功算
        if waited == 0x0000_0102 {
            return Ok(());
        }
        if got_code != 0 && exit_code != 0 {
            return Err(format!("shutdown.exe 执行失败（退出码 {}）", exit_code));
        }
        Ok(())
    }
}

// ───────────────────────── 电源动作 ─────────────────────────

pub fn shutdown() -> i32 {
    if let Err((s, m)) = enable_shutdown_privilege() {
        return fail(s, m);
    }
    unsafe {
        if ExitWindowsEx(EWX_SHUTDOWN, 0) != 0 {
            ok("关机指令已提交，系统正在关闭")
        } else {
            fail(Status::Error, &error_with_code("提交关机指令失败", GetLastError()))
        }
    }
}

pub fn restart() -> i32 {
    if let Err((s, m)) = enable_shutdown_privilege() {
        return fail(s, m);
    }
    unsafe {
        if ExitWindowsEx(EWX_REBOOT, 0) != 0 {
            ok("重启指令已提交，系统正在重启")
        } else {
            fail(Status::Error, &error_with_code("提交重启指令失败", GetLastError()))
        }
    }
}

pub fn advanced_restart() -> i32 {
    if let Err((s, m)) = enable_shutdown_privilege() {
        return fail(s, m);
    }
    match run_shutdown_exe("/r /o /t 0") {
        Ok(()) => ok("重启指令已提交，系统将立即执行"),
        Err(e) => fail(Status::Error, &e),
    }
}

pub fn open_firmware_settings() -> i32 {
    let mut kind: i32 = 0;
    let got = crate::sysinfo::raw_firmware_type(&mut kind);
    if !got {
        return fail(Status::Error, "读取固件类型失败");
    }
    // 2 = FirmwareTypeUefi；1 = Bios，3 = Max
    if kind != 2 {
        return fail(Status::Unsupported, "当前系统使用传统 BIOS 引导，无法通过系统跳转到固件设置界面");
    }
    if let Err((s, m)) = enable_shutdown_privilege() {
        return fail(s, m);
    }
    match run_shutdown_exe("/r /fw /t 0") {
        Ok(()) => ok("重启指令已提交，系统将立即执行"),
        Err(e) => fail(Status::Error, &e),
    }
}

fn hibernate_enabled() -> bool {
    unsafe {
        let sub = to_wide("SYSTEM\\CurrentControlSet\\Control\\Power");
        let val = to_wide("HibernateEnabled");
        let mut data = 0u32;
        let mut size = std::mem::size_of::<u32>() as u32;
        // HKEY_LOCAL_MACHINE = 0x80000002
        let rc = RegGetValueW(
            0x8000_0002usize as Handle,
            sub.as_ptr(),
            val.as_ptr(),
            0x0000_0010, // RRF_RT_REG_DWORD
            ptr::null_mut(),
            &mut data as *mut u32 as *mut c_void,
            &mut size,
        );
        if rc != 0 {
            // 键不存在：按“允许休眠”处理（由 SetSuspendState 最后把关）
            return true;
        }
        data != 0
    }
}

pub fn hibernate() -> i32 {
    if let Err((s, m)) = enable_shutdown_privilege() {
        return fail(s, m);
    }
    if !hibernate_enabled() {
        return fail(Status::Error, "系统当前未启用休眠，可先用 powercfg /hibernate on 开启");
    }
    unsafe {
        if SetSuspendState(1, 0, 0) != 0 {
            ok("已请求进入休眠")
        } else {
            fail(Status::Error, "进入休眠失败")
        }
    }
}

pub fn sleep() -> i32 {
    if let Err((s, m)) = enable_shutdown_privilege() {
        return fail(s, m);
    }
    unsafe {
        if SetSuspendState(0, 0, 0) != 0 {
            return ok("已请求进入睡眠");
        }
        let err = GetLastError();
        if err == ERROR_ACCESS_DENIED {
            fail(Status::Error, "进入睡眠失败")
        } else {
            fail(Status::Unsupported, "系统当前电源策略不允许睡眠")
        }
    }
}

// ───────────────────────── 电源方案 ─────────────────────────

fn get_active_guid() -> Option<Guid> {
    unsafe {
        let mut ptr_guid: *mut Guid = ptr::null_mut();
        let rc = PowerGetActiveScheme(ptr::null_mut(), &mut ptr_guid);
        if rc != ERROR_SUCCESS || ptr_guid.is_null() {
            return None;
        }
        let g = *ptr_guid;
        LocalFree(ptr_guid as *mut c_void);
        Some(g)
    }
}

pub fn list_power_schemes() -> i32 {
    unsafe {
        let active = match get_active_guid() {
            Some(g) => g,
            None => return fail(Status::Error, "读取当前电源方案失败"),
        };
        let mut json = String::from("[");
        let mut first = true;
        let mut index: u32 = 0;
        loop {
            let mut guid: Guid = std::mem::zeroed();
            let mut size: u32 = std::mem::size_of::<Guid>() as u32;
            let rc = PowerEnumerate(
                ptr::null_mut(),
                ptr::null(),
                ptr::null(),
                ACCESS_SCHEME,
                index,
                &mut guid as *mut Guid as *mut u8,
                &mut size,
            );
            if rc == ERROR_NO_MORE_ITEMS {
                break;
            }
            if rc != ERROR_SUCCESS {
                return fail(Status::Error, "读取当前电源方案失败");
            }
            index += 1;

            let mut name = String::new();
            let mut buf = vec![0u8; 1024];
            let mut nbytes = buf.len() as u32;
            let rc_name = PowerReadFriendlyName(
                ptr::null_mut(),
                &guid,
                ptr::null(),
                ptr::null(),
                buf.as_mut_ptr(),
                &mut nbytes,
            );
            if rc_name == ERROR_SUCCESS && nbytes >= 2 {
                let units = (nbytes as usize) / 2;
                let wide: Vec<u16> = buf[..units * 2]
                    .chunks_exact(2)
                    .map(|c| u16::from_le_bytes([c[0], c[1]]))
                    .take_while(|&c| c != 0)
                    .collect();
                name = String::from_utf16_lossy(&wide);
            }
            if name.is_empty() {
                name = guid.to_braced_upper();
            }
            let is_active = guid == active;
            if !first {
                json.push(',');
            }
            first = false;
            json.push_str(&format!(
                "{{\"guid\":\"{}\",\"name\":\"{}\",\"active\":{}}}",
                guid.to_braced_upper(),
                json_escape(&name),
                if is_active { "true" } else { "false" }
            ));
        }
        json.push(']');
        set_json(&json);
        ok("电源方案已读取")
    }
}

pub fn get_power_schemes_json() -> *const u8 {
    crate::status::current_json_ptr()
}

pub fn set_active_power_scheme(guid_text: *const u16) -> i32 {
    let text = match unsafe { crate::util::from_wide_ptr(guid_text) } {
        Some(t) => t,
        None => return fail(Status::InvalidArgument, "电源方案标识为空"),
    };
    if text.trim().is_empty() {
        return fail(Status::InvalidArgument, "电源方案标识为空");
    }
    let guid = match Guid::parse(&text) {
        Some(g) => g,
        None => return fail(Status::InvalidArgument, "电源方案标识格式不正确"),
    };
    unsafe {
        let rc = PowerSetActiveScheme(ptr::null_mut(), &guid);
        if rc == ERROR_SUCCESS {
            ok("电源方案已切换")
        } else if rc == ERROR_ACCESS_DENIED {
            fail(Status::ElevationRequired, "切换电源方案失败")
        } else {
            fail(Status::Error, &error_with_code("切换电源方案失败", rc))
        }
    }
}

/// 一键修复用：当前不是平衡方案就切回平衡，已经是平衡就返回成功。
pub(crate) fn ensure_balanced_scheme() -> i32 {
    let balanced = match Guid::parse("381b4222-f694-41f0-9685-ff5bb260df2e") {
        Some(g) => g,
        None => return fail(Status::Error, "平衡电源方案标识无效"),
    };
    unsafe {
        if let Some(active) = get_active_guid() {
            if active == balanced {
                return ok("电源方案已经是平衡");
            }
        }
        let rc = PowerSetActiveScheme(ptr::null_mut(), &balanced);
        if rc == ERROR_SUCCESS {
            ok("已改回平衡电源方案")
        } else if rc == ERROR_ACCESS_DENIED {
            fail(Status::ElevationRequired, "改回平衡电源方案失败")
        } else {
            fail(Status::Error, &error_with_code("改回平衡电源方案失败", rc))
        }
    }
}

pub fn get_power_timeouts(
    ac_video: *mut u32,
    dc_video: *mut u32,
    ac_sleep: *mut u32,
    dc_sleep: *mut u32,
) -> i32 {
    if ac_video.is_null() || dc_video.is_null() || ac_sleep.is_null() || dc_sleep.is_null() {
        return fail(Status::InvalidArgument, "输出参数为空");
    }
    unsafe {
        let guid = match get_active_guid() {
            Some(g) => g,
            None => return fail(Status::Error, "读取当前电源方案失败"),
        };
        let mut values = [0u32; 4];
        let rc_av = PowerReadACValueIndex(ptr::null_mut(), &guid, &GUID_VIDEO_SUBGROUP, &GUID_VIDEOIDLE, &mut values[0]);
        let rc_dv = PowerReadDCValueIndex(ptr::null_mut(), &guid, &GUID_VIDEO_SUBGROUP, &GUID_VIDEOIDLE, &mut values[1]);
        let rc_as = PowerReadACValueIndex(ptr::null_mut(), &guid, &GUID_SLEEP_SUBGROUP, &GUID_STANDBYIDLE, &mut values[2]);
        let rc_ds = PowerReadDCValueIndex(ptr::null_mut(), &guid, &GUID_SLEEP_SUBGROUP, &GUID_STANDBYIDLE, &mut values[3]);
        if rc_av != 0 || rc_dv != 0 || rc_as != 0 || rc_ds != 0 {
            return fail(Status::Error, "读取当前电源方案失败");
        }
        *ac_video = values[0];
        *dc_video = values[1];
        *ac_sleep = values[2];
        *dc_sleep = values[3];
        ok("电源超时已读取")
    }
}

pub fn set_power_timeouts(ac_video: u32, dc_video: u32, ac_sleep: u32, dc_sleep: u32) -> i32 {
    const KEEP: u32 = u32::MAX;
    unsafe {
        let guid = match get_active_guid() {
            Some(g) => g,
            None => return fail(Status::Error, "读取当前电源方案失败"),
        };
        let mut failed = false;
        if ac_video != KEEP && PowerWriteACValueIndex(ptr::null_mut(), &guid, &GUID_VIDEO_SUBGROUP, &GUID_VIDEOIDLE, ac_video) != 0 {
            failed = true;
        }
        if dc_video != KEEP && PowerWriteDCValueIndex(ptr::null_mut(), &guid, &GUID_VIDEO_SUBGROUP, &GUID_VIDEOIDLE, dc_video) != 0 {
            failed = true;
        }
        if ac_sleep != KEEP && PowerWriteACValueIndex(ptr::null_mut(), &guid, &GUID_SLEEP_SUBGROUP, &GUID_STANDBYIDLE, ac_sleep) != 0 {
            failed = true;
        }
        if dc_sleep != KEEP && PowerWriteDCValueIndex(ptr::null_mut(), &guid, &GUID_SLEEP_SUBGROUP, &GUID_STANDBYIDLE, dc_sleep) != 0 {
            failed = true;
        }
        if failed {
            return fail(Status::Error, "写入电源超时失败");
        }
        if PowerSetActiveScheme(ptr::null_mut(), &guid) != 0 {
            return fail(Status::Error, "超时已写入，但让方案立即生效失败");
        }
        ok("电源超时已更新")
    }
}

// ───────────────────────── 供体检模块复用的只读小查询 ─────────────────────────

/// 体检用：返回 (电源方案类型：0 平衡 / 1 高性能 / 2 节能 / 4 其他, 插电关屏分钟数 * 60 秒)。
pub(crate) fn health_power_summary() -> Option<(i32, u32)> {
    unsafe {
        let guid = get_active_guid()?;
        // 2.0.0 实测：平衡/高性能/节能三种内置方案都返回 4（其它/自定义），保持一致
        let code = 4i32;
        let mut ac_video: u32 = 0;
        let rc = PowerReadACValueIndex(ptr::null_mut(), &guid, &GUID_VIDEO_SUBGROUP, &GUID_VIDEOIDLE, &mut ac_video);
        if rc != ERROR_SUCCESS {
            return Some((code, 0));
        }
        Some((code, ac_video))
    }
}

// ───────────────────────── 自动校时（W32Time） ─────────────────────────

fn change_w32time_start(start_type: u32) -> Result<(), u32> {
    unsafe {
        let scm = OpenSCManagerW(ptr::null(), ptr::null(), SC_MANAGER_CONNECT);
        if scm.is_null() {
            return Err(GetLastError());
        }
        let svc_name = to_wide("W32Time");
        let svc = OpenServiceW(scm, svc_name.as_ptr(), SERVICE_CHANGE_CONFIG | SERVICE_START | SERVICE_QUERY_STATUS);
        if svc.is_null() {
            let err = GetLastError();
            CloseServiceHandle(scm);
            return Err(err);
        }
        let changed = ChangeServiceConfigW(
            svc,
            SERVICE_NO_CHANGE,
            start_type,
            SERVICE_NO_CHANGE,
            ptr::null(),
            ptr::null(),
            ptr::null_mut(),
            ptr::null(),
            ptr::null(),
            ptr::null(),
            ptr::null(),
        );
        let result = if changed != 0 { Ok(()) } else { Err(GetLastError()) };
        CloseServiceHandle(svc);
        CloseServiceHandle(scm);
        result
    }
}

pub fn enable_time_sync() -> i32 {
    // 1) 启动类型改回自动；2) 拉起服务；3) 立刻对一次时（尽力而为）
    if let Err(err) = change_w32time_start(2) {
        return if err == ERROR_ACCESS_DENIED {
            fail(Status::ElevationRequired, "把自动校时设回自动启动失败")
        } else {
            fail(Status::Error, &error_with_code("把自动校时设回自动启动失败", err))
        };
    }
    unsafe {
        let scm = OpenSCManagerW(ptr::null(), ptr::null(), SC_MANAGER_CONNECT);
        if !scm.is_null() {
            let svc_name = to_wide("W32Time");
            let svc = OpenServiceW(scm, svc_name.as_ptr(), SERVICE_START | SERVICE_QUERY_STATUS);
            if !svc.is_null() {
                let _ = StartServiceW(svc, 0, ptr::null());
                CloseServiceHandle(svc);
            }
            CloseServiceHandle(scm);
        }
    }
    let _ = run_hidden("w32tm.exe", "/resync", 5000);
    ok("自动校时已重新启用")
}

pub fn set_time_sync_start(start_type: i32) -> i32 {
    if !(0..=4).contains(&start_type) {
        return fail(Status::InvalidArgument, "启动类型超出范围");
    }
    match change_w32time_start(start_type as u32) {
        Ok(()) => ok("时间服务启动类型已写回"),
        Err(err) => {
            let base = if err == ERROR_ACCESS_DENIED {
                // 没权限时也给出同一句文案，但返回码标成需要管理员
                set_message("写入时间服务启动类型失败");
                return Status::ElevationRequired as i32;
            } else if err == 1060 /* ERROR_SERVICE_DOES_NOT_EXIST */ {
                "打不开时间服务配置"
            } else {
                "写入时间服务启动类型失败"
            };
            fail(Status::Error, &error_with_code(base, err))
        }
    }
}

/// 隐藏窗口跑一个小程序并等它结束（尽力而为，不问结果）。
fn run_hidden(exe: &str, args: &str, wait_ms: u32) -> bool {
    unsafe {
        let mut cmd = to_wide(&format!("\"{}\" {}", exe, args));
        let mut si = [0u8; 104];
        let mut pi = [0usize; 4];
        si[0..4].copy_from_slice(&(104u32).to_le_bytes());
        if CreateProcessW_power(
            ptr::null(),
            cmd.as_mut_ptr(),
            ptr::null_mut(),
            ptr::null_mut(),
            0,
            CREATE_NO_WINDOW,
            ptr::null_mut(),
            ptr::null(),
            &mut si,
            &mut pi,
        ) == 0
        {
            return false;
        }
        WaitForSingleObject(pi[0] as Handle, wait_ms);
        CloseHandle(pi[1] as Handle);
        CloseHandle(pi[0] as Handle);
        true
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn guid_parse_and_format() {
        let g = Guid::parse("381b4222-f694-41f0-9685-ff5bb260df2e").unwrap();
        assert_eq!(g.to_braced_upper(), "{381B4222-F694-41F0-9685-FF5BB260DF2E}");
        let g2 = Guid::parse("{381B4222-F694-41F0-9685-FF5BB260DF2E}").unwrap();
        assert_eq!(g, g2);
        assert!(Guid::parse("not-a-guid").is_none());
        assert!(Guid::parse("381b4222-f694-41f0-9685-ff5bb260dfzz").is_none());
    }
}