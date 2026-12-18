//! 块⑥ 服务：枚举 / 改启动类型 / 启动 / 停止。
//! JSON: [{"name","display","state":"running|stopped|...","start":2|3|4,"third":bool}]

use crate::status::{set_message, JsonSlot, Status};
use crate::util::{format_win_error, json_escape, to_wide};
use std::ffi::c_void;
use std::ptr;

type Handle = *mut c_void;
const SC_MANAGER_CONNECT: u32 = 0x0001;
const SC_MANAGER_ENUMERATE_SERVICE: u32 = 0x0004;
const SERVICE_WIN32: u32 = 0x0000_0030;
const SERVICE_STATE_ALL: u32 = 0x0000_0003;
const SERVICE_QUERY_CONFIG: u32 = 0x0001;
const SERVICE_QUERY_STATUS: u32 = 0x0004;
const SERVICE_START: u32 = 0x0010;
const SERVICE_STOP: u32 = 0x0020;
const SERVICE_CHANGE_CONFIG: u32 = 0x0002;
const SERVICE_NO_CHANGE: u32 = 0xFFFF_FFFF;
const SERVICE_CONTROL_STOP: u32 = 1;
const ERROR_MORE_DATA: u32 = 234;
const ERROR_ACCESS_DENIED: u32 = 5;
const ERROR_SERVICE_DOES_NOT_EXIST: u32 = 1060;
const ERROR_SERVICE_NOT_ACTIVE: u32 = 1062;
const ERROR_SERVICE_ALREADY_RUNNING: u32 = 1056;
const SERVICE_STOPPED: u32 = 1;
const SERVICE_RUNNING: u32 = 4;

static SERVICES_JSON: JsonSlot = JsonSlot::new();

#[link(name = "advapi32")]
extern "system" {
    fn OpenSCManagerW(machine: *const u16, database: *const u16, access: u32) -> Handle;
    fn OpenServiceW(scm: Handle, name: *const u16, access: u32) -> Handle;
    fn CloseServiceHandle(h: Handle) -> i32;
    fn EnumServicesStatusExW(
        scm: Handle,
        info_level: u32,
        service_type: u32,
        service_state: u32,
        buf: *mut u8,
        buf_size: u32,
        bytes_needed: *mut u32,
        services_returned: *mut u32,
        resume: *mut u32,
        group: *const u16,
    ) -> i32;
    fn QueryServiceConfigW(svc: Handle, buf: *mut u8, size: u32, needed: *mut u32) -> i32;
    fn QueryServiceStatusEx(svc: Handle, level: u32, buf: *mut u8, size: u32, needed: *mut u32) -> i32;
    fn ControlService(svc: Handle, control: u32, status: *mut [u32; 7]) -> i32;
    fn StartServiceW(svc: Handle, argc: u32, argv: *const *const u16) -> i32;
    fn ChangeServiceConfigW(
        svc: Handle,
        service_type: u32,
        start_type: u32,
        error_control: u32,
        binary_path: *const u16,
        load_order: *const u16,
        tag_id: *mut u32,
        dependencies: *const u16,
        start_name: *const u16,
        password: *const u16,
        display_name: *const u16,
    ) -> i32;
}

#[link(name = "kernel32")]
extern "system" {
    fn GetLastError() -> u32;
    fn GetWindowsDirectoryW(buf: *mut u16, size: u32) -> u32;
    fn ExpandEnvironmentStringsW(src: *const u16, dst: *mut u16, size: u32) -> u32;
}

unsafe fn wide_string(p: *const u16) -> String {
    if p.is_null() {
        return String::new();
    }
    let mut len = 0usize;
    while *p.add(len) != 0 {
        len += 1;
    }
    String::from_utf16_lossy(std::slice::from_raw_parts(p, len))
}

unsafe fn read_ptr(base: *const u8, off: usize) -> *const u16 {
    ptr::read_unaligned(base.add(off) as *const *const u16)
}

unsafe fn read_u32(base: *const u8, off: usize) -> u32 {
    ptr::read_unaligned(base.add(off) as *const u32)
}

fn state_name(code: u32) -> &'static str {
    match code {
        1 => "stopped",
        2 => "starting",
        3 => "stopping",
        4 => "running",
        5 => "starting",
        6 => "pausing",
        7 => "paused",
        _ => "unknown",
    }
}

fn system_root_lower() -> String {
    unsafe {
        let mut buf = [0u16; 260];
        let n = GetWindowsDirectoryW(buf.as_mut_ptr(), 260) as usize;
        String::from_utf16_lossy(&buf[..n.min(260)]).to_lowercase()
    }
}

unsafe fn service_start_and_third(svc: Handle, _sys_root: &str) -> (u32, bool) {
    let mut buf = vec![0u8; 4096];
    let mut needed: u32 = 0;
    if QueryServiceConfigW(svc, buf.as_mut_ptr(), buf.len() as u32, &mut needed) == 0 {
        // 失败时再试一次更大缓冲
        if needed > buf.len() as u32 {
            buf = vec![0u8; needed as usize];
            if QueryServiceConfigW(svc, buf.as_mut_ptr(), buf.len() as u32, &mut needed) == 0 {
                return (3, false);
            }
        } else {
            return (3, false);
        }
    }
    let start = read_u32(buf.as_ptr(), 4);
    let raw_path = read_ptr(buf.as_ptr(), 16);
    let mut expanded_buf = [0u16; 1024];
    let expanded_ptr: *const u16 = if raw_path.is_null() {
        ptr::null()
    } else {
        let n = ExpandEnvironmentStringsW(raw_path, expanded_buf.as_mut_ptr(), 1024);
        if n > 0 && n <= 1024 {
            expanded_buf.as_ptr()
        } else {
            raw_path
        }
    };
    let path = wide_string(expanded_ptr).trim().trim_matches('"').to_lowercase();
    // 2.0.0 口径：路径小写后包含 "windows"、或 system32/\systemroot 开头的不算第三方
    let third = !path.is_empty() && !path.contains("windows") && !path.starts_with("\\systemroot") && !path.starts_with("system32");
    (start, third)
}

pub fn list_services() -> i32 {
    unsafe {
        let scm = OpenSCManagerW(ptr::null(), ptr::null(), SC_MANAGER_CONNECT | SC_MANAGER_ENUMERATE_SERVICE);
        if scm.is_null() {
            let err = GetLastError();
            if err == ERROR_ACCESS_DENIED {
                set_message("打不开服务管理器");
            } else {
                set_message("打不开服务管理器");
            }
            return Status::Error as i32;
        }
        let sys_root = system_root_lower();
        let mut all: Vec<(String, String, u32, u32, bool)> = Vec::new();
        let mut resume: u32 = 0;
        loop {
            let mut buf = vec![0u8; 256 * 1024];
            let mut needed: u32 = 0;
            let mut returned: u32 = 0;
            let rc = EnumServicesStatusExW(
                scm,
                0,
                SERVICE_WIN32,
                SERVICE_STATE_ALL,
                buf.as_mut_ptr(),
                buf.len() as u32,
                &mut needed,
                &mut returned,
                &mut resume,
                ptr::null(),
            );
            if rc == 0 && GetLastError() != ERROR_MORE_DATA {
                CloseServiceHandle(scm);
                set_message("读不到服务列表");
                return Status::Error as i32;
            }
            let stride = 56usize;
            for i in 0..returned as usize {
                let base = buf.as_ptr().add(i * stride);
                let name = wide_string(read_ptr(base, 0));
                let display = wide_string(read_ptr(base, 8));
                let current_state = read_u32(base, 16 + 4);
                let svc = OpenServiceW(scm, to_wide(&name).as_ptr(), SERVICE_QUERY_CONFIG);
                let (start, third) = if svc.is_null() {
                    (3, false)
                } else {
                    let r = service_start_and_third(svc, &sys_root);
                    CloseServiceHandle(svc);
                    r
                };
                all.push((name, display, current_state, start, third));
            }
            if rc != 0 {
                break;
            }
        }
        CloseServiceHandle(scm);
        let mut json = String::from("[");
        for (i, (name, display, state, start, third)) in all.iter().enumerate() {
            if i > 0 {
                json.push(',');
            }
            json.push_str(&format!(
                "{{\"name\":\"{}\",\"display\":\"{}\",\"state\":\"{}\",\"start\":{},\"third\":{}}}",
                json_escape(name),
                json_escape(display),
                state_name(*state),
                start,
                if *third { "true" } else { "false" }
            ));
        }
        json.push(']');
        SERVICES_JSON.set(&json);
        set_message("操作已完成");
        Status::Ok as i32
    }
}

pub fn get_services_json() -> *const u8 {
    SERVICES_JSON.ptr()
}

pub fn set_service_start(name_ptr: *const u8, start_type: i32) -> i32 {
    if name_ptr.is_null() {
        set_message("没指定是哪个服务");
        return Status::InvalidArgument as i32;
    }
    let name = unsafe { std::ffi::CStr::from_ptr(name_ptr as *const i8).to_string_lossy().into_owned() };
    if name.trim().is_empty() {
        set_message("没指定是哪个服务");
        return Status::InvalidArgument as i32;
    }
    if start_type != 2 && start_type != 3 && start_type != 4 {
        set_message("启动类型只能是自动、手动或禁用");
        return Status::InvalidArgument as i32;
    }
    unsafe {
        let scm = OpenSCManagerW(ptr::null(), ptr::null(), SC_MANAGER_CONNECT);
        if scm.is_null() {
            let err = GetLastError();
            if err == ERROR_ACCESS_DENIED {
                set_message("改服务启动类型需要管理员权限");
                return Status::ElevationRequired as i32;
            }
            set_message("打不开服务管理器");
            return Status::Error as i32;
        }
        let svc = OpenServiceW(scm, to_wide(&name).as_ptr(), SERVICE_CHANGE_CONFIG);
        if svc.is_null() {
            let err = GetLastError();
            CloseServiceHandle(scm);
            if err == ERROR_SERVICE_DOES_NOT_EXIST {
                set_message("系统里没有这个服务");
                return Status::Error as i32;
            }
            if err == ERROR_ACCESS_DENIED {
                set_message("改服务启动类型需要管理员权限");
                return Status::ElevationRequired as i32;
            }
            set_message(&format!("打不开这个服务（错误 {}：{}）", err, format_win_error(err)));
            return Status::Error as i32;
        }
        let rc = ChangeServiceConfigW(
            svc,
            SERVICE_NO_CHANGE,
            start_type as u32,
            SERVICE_NO_CHANGE,
            ptr::null(),
            ptr::null(),
            ptr::null_mut(),
            ptr::null(),
            ptr::null(),
            ptr::null(),
            ptr::null(),
        );
        let err = GetLastError();
        CloseServiceHandle(svc);
        CloseServiceHandle(scm);
        if rc != 0 {
            set_message("启动类型已改");
            Status::Ok as i32
        } else if err == ERROR_ACCESS_DENIED {
            set_message("改服务启动类型需要管理员权限");
            Status::ElevationRequired as i32
        } else {
            set_message(&format!("启动类型没改成（错误 {}：{}）", err, format_win_error(err)));
            Status::Error as i32
        }
    }
}

unsafe fn query_state(svc: Handle) -> Option<u32> {
    let mut buf = [0u8; 36];
    let mut needed: u32 = 0;
    if QueryServiceStatusEx(svc, 0, buf.as_mut_ptr(), 36, &mut needed) == 0 {
        return None;
    }
    Some(read_u32(buf.as_ptr(), 4))
}

pub fn control_service(name_ptr: *const u8, start: i32) -> i32 {
    if name_ptr.is_null() {
        set_message("没指定是哪个服务");
        return Status::InvalidArgument as i32;
    }
    let name = unsafe { std::ffi::CStr::from_ptr(name_ptr as *const i8).to_string_lossy().into_owned() };
    if name.trim().is_empty() {
        set_message("没指定是哪个服务");
        return Status::InvalidArgument as i32;
    }
    unsafe {
        let scm = OpenSCManagerW(ptr::null(), ptr::null(), SC_MANAGER_CONNECT);
        if scm.is_null() {
            let err = GetLastError();
            if err == ERROR_ACCESS_DENIED {
                set_message("启停服务需要管理员权限");
                return Status::ElevationRequired as i32;
            }
            set_message("打不开服务管理器");
            return Status::Error as i32;
        }
        let access = if start != 0 {
            SERVICE_START | SERVICE_QUERY_STATUS
        } else {
            SERVICE_STOP | SERVICE_QUERY_STATUS
        };
        let svc = OpenServiceW(scm, to_wide(&name).as_ptr(), access);
        if svc.is_null() {
            let err = GetLastError();
            CloseServiceHandle(scm);
            if err == ERROR_SERVICE_DOES_NOT_EXIST {
                set_message("系统里没有这个服务");
                return Status::Error as i32;
            }
            if err == ERROR_ACCESS_DENIED {
                set_message("启停服务需要管理员权限");
                return Status::ElevationRequired as i32;
            }
            set_message(&format!("打不开这个服务（错误 {}：{}）", err, format_win_error(err)));
            return Status::Error as i32;
        }
        let cur = query_state(svc).unwrap_or(0);
        if start != 0 {
            if cur == SERVICE_RUNNING {
                CloseServiceHandle(svc);
                CloseServiceHandle(scm);
                set_message("服务已经在运行");
                return Status::Ok as i32;
            }
            if StartServiceW(svc, 0, ptr::null()) == 0 {
                let err = GetLastError();
                CloseServiceHandle(svc);
                CloseServiceHandle(scm);
                if err == ERROR_SERVICE_ALREADY_RUNNING {
                    set_message("服务已经在运行");
                    return Status::Ok as i32;
                }
                if err == ERROR_ACCESS_DENIED {
                    set_message("启动服务需要管理员权限");
                    return Status::ElevationRequired as i32;
                }
                set_message(&format!("启动服务失败（错误 {}：{}）", err, format_win_error(err)));
                return Status::Error as i32;
            }
            // 等待进入 running，最多 8 秒
            for _ in 0..80 {
                if query_state(svc) == Some(SERVICE_RUNNING) {
                    CloseServiceHandle(svc);
                    CloseServiceHandle(scm);
                    set_message("服务已启动");
                    return Status::Ok as i32;
                }
                std::thread::sleep(std::time::Duration::from_millis(100));
            }
            CloseServiceHandle(svc);
            CloseServiceHandle(scm);
            set_message("服务一直没起来，可能被依赖项挡住了");
            return Status::Error as i32;
        } else {
            if cur == SERVICE_STOPPED {
                CloseServiceHandle(svc);
                CloseServiceHandle(scm);
                set_message("服务本来就没在运行");
                return Status::Ok as i32;
            }
            let mut status = [0u32; 7];
            if ControlService(svc, SERVICE_CONTROL_STOP, &mut status) == 0 {
                let err = GetLastError();
                CloseServiceHandle(svc);
                CloseServiceHandle(scm);
                if err == ERROR_SERVICE_NOT_ACTIVE {
                    set_message("服务本来就没在运行");
                    return Status::Ok as i32;
                }
                if err == ERROR_ACCESS_DENIED {
                    set_message("停止服务需要管理员权限");
                    return Status::ElevationRequired as i32;
                }
                set_message(&format!("停止服务失败（错误 {}：{}）", err, format_win_error(err)));
                return Status::Error as i32;
            }
            for _ in 0..60 {
                if query_state(svc) == Some(SERVICE_STOPPED) {
                    CloseServiceHandle(svc);
                    CloseServiceHandle(scm);
                    set_message("服务已停止");
                    return Status::Ok as i32;
                }
                std::thread::sleep(std::time::Duration::from_millis(100));
            }
            CloseServiceHandle(svc);
            CloseServiceHandle(scm);
            set_message("服务一直没停下，可能正在收尾");
            return Status::Error as i32;
        }
    }
}