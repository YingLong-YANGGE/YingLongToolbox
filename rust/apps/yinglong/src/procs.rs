//! 块⑦ 进程：枚举（内存 / 窗口 / 监听端口 / 连接数）/ 结束进程。
//! JSON: [{"pid","name","mem","win","title","ports","conns"}]

use crate::status::{set_message, JsonSlot, Status};
use crate::util::{format_win_error, json_escape};
use std::collections::HashMap;
use std::ffi::c_void;
use std::ptr;

type Handle = *mut c_void;
type Bool = i32;

const TH32CS_SNAPPROCESS: u32 = 0x0000_0002;
const PROCESS_TERMINATE: u32 = 0x0001;
const PROCESS_QUERY_LIMITED_INFORMATION: u32 = 0x1000;
const PROCESS_VM_READ: u32 = 0x0010;
const INVALID_HANDLE_VALUE: Handle = -1isize as Handle;
const ERROR_ACCESS_DENIED: u32 = 5;
const ERROR_INVALID_PARAMETER: u32 = 87;
const AF_INET: u32 = 2;
const AF_INET6: u32 = 23;
const TCP_TABLE_OWNER_PID_LISTENER: u32 = 3;
const TCP_TABLE_OWNER_PID_ALL: u32 = 5;
const MIB_TCP_STATE_LISTEN: u32 = 2;
const UDP_TABLE_OWNER_PID: u32 = 1;

static PROCS_JSON: JsonSlot = JsonSlot::new();

#[repr(C)]
struct ProcessEntry32W {
    dw_size: u32,
    cnt_usage: u32,
    th32_process_id: u32,
    th32_default_heap_id: usize,
    th32_module_id: u32,
    cnt_threads: u32,
    th32_parent_process_id: u32,
    pc_pri_class_base: i32,
    dw_flags: u32,
    sz_exe_file: [u16; 260],
}

#[repr(C)]
struct ProcessMemoryCounters {
    cb: u32,
    page_fault_count: u32,
    peak_working_set_size: usize,
    working_set_size: usize,
    quota_peak_paged_pool_usage: usize,
    quota_paged_pool_usage: usize,
    quota_peak_non_paged_pool_usage: usize,
    quota_non_paged_pool_usage: usize,
    pagefile_usage: usize,
    peak_pagefile_usage: usize,
}

#[link(name = "kernel32")]
extern "system" {
    fn GetLastError() -> u32;
    fn CloseHandle(h: Handle) -> Bool;
    fn OpenProcess(access: u32, inherit: Bool, pid: u32) -> Handle;
    fn TerminateProcess(h: Handle, code: u32) -> Bool;
    fn CreateToolhelp32Snapshot(flags: u32, pid: u32) -> Handle;
    fn Process32FirstW(snap: Handle, entry: *mut ProcessEntry32W) -> Bool;
    fn Process32NextW(snap: Handle, entry: *mut ProcessEntry32W) -> Bool;
    #[link_name = "K32GetProcessMemoryInfo"]
    fn K32GetProcessMemoryInfo(h: Handle, pmc: *mut ProcessMemoryCounters, cb: u32) -> Bool;
}

#[link(name = "user32")]
extern "system" {
    fn EnumWindows(cb: extern "system" fn(Handle, isize) -> Bool, lparam: isize) -> Bool;
    fn IsWindowVisible(hwnd: Handle) -> Bool;
    fn GetWindowTextW(hwnd: Handle, buf: *mut u16, max: i32) -> i32;
    fn GetWindowThreadProcessId(hwnd: Handle, pid: *mut u32) -> u32;
}

#[link(name = "iphlpapi")]
extern "system" {
    fn GetExtendedTcpTable(
        table: *mut u8,
        size: *mut u32,
        order: Bool,
        af: u32,
        table_class: u32,
        reserved: u32,
    ) -> u32;
    fn GetExtendedUdpTable(
        table: *mut u8,
        size: *mut u32,
        order: Bool,
        af: u32,
        table_class: u32,
        reserved: u32,
    ) -> u32;
}

extern "system" fn enum_window_cb(hwnd: Handle, lparam: isize) -> Bool {
    unsafe {
        if IsWindowVisible(hwnd) == 0 {
            return 1;
        }
        let mut buf = [0u16; 256];
        let n = GetWindowTextW(hwnd, buf.as_mut_ptr(), 256);
        if n <= 0 {
            return 1;
        }
        let mut pid: u32 = 0;
        GetWindowThreadProcessId(hwnd, &mut pid);
        let titles = &mut *(lparam as *mut HashMap<u32, String>);
        if pid != 0 && !titles.contains_key(&pid) {
            titles.insert(pid, String::from_utf16_lossy(&buf[..n as usize]));
        }
        1
    }
}

fn pid_title_map() -> HashMap<u32, String> {
    let mut map: HashMap<u32, String> = HashMap::new();
    unsafe {
        EnumWindows(enum_window_cb, &mut map as *mut HashMap<u32, String> as isize);
    }
    map
}

unsafe fn tcp_table(af: u32, class: u32) -> Option<Vec<u8>> {
    let mut size: u32 = 0;
    let rc = GetExtendedTcpTable(ptr::null_mut(), &mut size, 0, af, class, 0);
    if rc != 122 || size == 0 {
        return None;
    }
    let mut buf = vec![0u8; size as usize];
    let rc2 = GetExtendedTcpTable(buf.as_mut_ptr(), &mut size, 0, af, class, 0);
    if rc2 != 0 {
        return None;
    }
    buf.truncate(size as usize);
    Some(buf)
}

unsafe fn udp_table(af: u32) -> Option<Vec<u8>> {
    let mut size: u32 = 0;
    let rc = GetExtendedUdpTable(ptr::null_mut(), &mut size, 0, af, UDP_TABLE_OWNER_PID, 0);
    if rc != 122 || size == 0 {
        return None;
    }
    let mut buf = vec![0u8; size as usize];
    let rc2 = GetExtendedUdpTable(buf.as_mut_ptr(), &mut size, 0, af, UDP_TABLE_OWNER_PID, 0);
    if rc2 != 0 {
        return None;
    }
    buf.truncate(size as usize);
    Some(buf)
}

unsafe fn collect_ports() -> HashMap<u32, Vec<u16>> {
    let mut map: HashMap<u32, Vec<u16>> = HashMap::new();
    // IPv4 监听表
    if let Some(buf) = tcp_table(AF_INET, TCP_TABLE_OWNER_PID_LISTENER) {
        let count = ptr::read_unaligned(buf.as_ptr() as *const u32) as usize;
        let rows = buf.as_ptr().add(4);
        for i in 0..count {
            let row = rows.add(i * 24);
            let port_raw = ptr::read_unaligned(row.add(8) as *const u32);
            let pid = ptr::read_unaligned(row.add(20) as *const u32);
            let port = (((port_raw & 0xFF) << 8) | ((port_raw >> 8) & 0xFF)) as u16;
            let e = map.entry(pid).or_default();
            if !e.contains(&port) {
                e.push(port);
            }
        }
    }
    // IPv6 监听表
    if let Some(buf) = tcp_table(AF_INET6, TCP_TABLE_OWNER_PID_LISTENER) {
        let count = ptr::read_unaligned(buf.as_ptr() as *const u32) as usize;
        let rows = buf.as_ptr().add(4);
        for i in 0..count {
            let row = rows.add(i * 56);
            let port_raw = ptr::read_unaligned(row.add(20) as *const u32);
            let pid = ptr::read_unaligned(row.add(52) as *const u32);
            let port = (((port_raw & 0xFF) << 8) | ((port_raw >> 8) & 0xFF)) as u16;
            let e = map.entry(pid).or_default();
            if !e.contains(&port) {
                e.push(port);
            }
        }
    }
    // IPv4 UDP 表（行 12 字节：localAddr 0, localPort 4, pid 8）
    if let Some(buf) = udp_table(AF_INET) {
        let count = ptr::read_unaligned(buf.as_ptr() as *const u32) as usize;
        let rows = buf.as_ptr().add(4);
        for i in 0..count {
            let row = rows.add(i * 12);
            let port_raw = ptr::read_unaligned(row.add(4) as *const u32);
            let pid = ptr::read_unaligned(row.add(8) as *const u32);
            let port = (((port_raw & 0xFF) << 8) | ((port_raw >> 8) & 0xFF)) as u16;
            let e = map.entry(pid).or_default();
            if !e.contains(&port) {
                e.push(port);
            }
        }
    }
    // IPv6 UDP 表（行 28 字节：localAddr[16] 0, scopeId 16, localPort 20, pid 24）
    if let Some(buf) = udp_table(AF_INET6) {
        let count = ptr::read_unaligned(buf.as_ptr() as *const u32) as usize;
        let rows = buf.as_ptr().add(4);
        for i in 0..count {
            let row = rows.add(i * 28);
            let port_raw = ptr::read_unaligned(row.add(20) as *const u32);
            let pid = ptr::read_unaligned(row.add(24) as *const u32);
            let port = (((port_raw & 0xFF) << 8) | ((port_raw >> 8) & 0xFF)) as u16;
            let e = map.entry(pid).or_default();
            if !e.contains(&port) {
                e.push(port);
            }
        }
    }
    map
}

struct ConnStat {
    count: u32,
}

unsafe fn collect_conns() -> HashMap<u32, ConnStat> {
    let mut map: HashMap<u32, ConnStat> = HashMap::new();
    if let Some(buf) = tcp_table(AF_INET, TCP_TABLE_OWNER_PID_ALL) {
        let count = ptr::read_unaligned(buf.as_ptr() as *const u32) as usize;
        let rows = buf.as_ptr().add(4);
        for i in 0..count {
            let row = rows.add(i * 24);
            let state = ptr::read_unaligned(row as *const u32);
            if state == MIB_TCP_STATE_LISTEN {
                continue;
            }
            let pid = ptr::read_unaligned(row.add(20) as *const u32);
            map.entry(pid).or_insert(ConnStat { count: 0 }).count += 1;
        }
    }
    if let Some(buf) = tcp_table(AF_INET6, TCP_TABLE_OWNER_PID_ALL) {
        let count = ptr::read_unaligned(buf.as_ptr() as *const u32) as usize;
        let rows = buf.as_ptr().add(4);
        for i in 0..count {
            let row = rows.add(i * 56);
            let state = ptr::read_unaligned(row.add(48) as *const u32);
            if state == MIB_TCP_STATE_LISTEN {
                continue;
            }
            let pid = ptr::read_unaligned(row.add(52) as *const u32);
            map.entry(pid).or_insert(ConnStat { count: 0 }).count += 1;
        }
    }
    map
}

fn process_mem(pid: u32) -> u64 {
    if pid == 0 {
        return 0;
    }
    unsafe {
        let mut h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_VM_READ, 0, pid);
        if h.is_null() {
            h = OpenProcess(0x0400 | PROCESS_VM_READ, 0, pid);
        }
        if h.is_null() {
            h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, 0, pid);
        }
        if h.is_null() {
            return 0;
        }
        let mut pmc = ProcessMemoryCounters {
            cb: std::mem::size_of::<ProcessMemoryCounters>() as u32,
            page_fault_count: 0,
            peak_working_set_size: 0,
            working_set_size: 0,
            quota_peak_paged_pool_usage: 0,
            quota_paged_pool_usage: 0,
            quota_peak_non_paged_pool_usage: 0,
            quota_non_paged_pool_usage: 0,
            pagefile_usage: 0,
            peak_pagefile_usage: 0,
        };
        let ok = K32GetProcessMemoryInfo(h, &mut pmc, std::mem::size_of::<ProcessMemoryCounters>() as u32);
        CloseHandle(h);
        if ok != 0 {
            pmc.working_set_size as u64
        } else {
            0
        }
    }
}

pub fn list_processes() -> i32 {
    unsafe {
        let snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
        if snap == INVALID_HANDLE_VALUE || snap.is_null() {
            set_message("读不到进程列表");
            return Status::Error as i32;
        }
        let mut entries: Vec<(u32, String)> = Vec::new();
        let mut pe = ProcessEntry32W {
            dw_size: std::mem::size_of::<ProcessEntry32W>() as u32,
            cnt_usage: 0,
            th32_process_id: 0,
            th32_default_heap_id: 0,
            th32_module_id: 0,
            cnt_threads: 0,
            th32_parent_process_id: 0,
            pc_pri_class_base: 0,
            dw_flags: 0,
            sz_exe_file: [0u16; 260],
        };
        if Process32FirstW(snap, &mut pe) != 0 {
            loop {
                let mut len = 0usize;
                while len < 260 && pe.sz_exe_file[len] != 0 {
                    len += 1;
                }
                let name = String::from_utf16_lossy(&pe.sz_exe_file[..len]);
                entries.push((pe.th32_process_id, name));
                if Process32NextW(snap, &mut pe) == 0 {
                    break;
                }
            }
        }
        CloseHandle(snap);
        if entries.is_empty() {
            set_message("读不到进程列表");
            return Status::Error as i32;
        }
        entries.sort_by_key(|e| e.0);
        let titles = pid_title_map();
        let ports = collect_ports();
        let conns = collect_conns();
        let mut json = String::from("[");
        for (i, (pid, name)) in entries.iter().enumerate() {
            if i > 0 {
                json.push(',');
            }
            let mem = process_mem(*pid);
            let title = titles.get(pid).cloned().unwrap_or_default();
            let win = !title.is_empty();
            let port_list = ports
                .get(pid)
                .map(|v| v.iter().map(|p| p.to_string()).collect::<Vec<_>>().join(","))
                .unwrap_or_default();
            let conn_count = conns.get(pid).map(|c| c.count).unwrap_or(0);
            json.push_str(&format!(
                "{{\"pid\":{},\"name\":\"{}\",\"mem\":{},\"win\":{},\"title\":\"{}\",\"ports\":\"{}\",\"conns\":{}}}",
                pid,
                json_escape(name),
                mem,
                if win { "true" } else { "false" },
                json_escape(&title),
                port_list,
                conn_count
            ));
        }
        json.push(']');
        PROCS_JSON.set(&json);
        set_message("操作已完成");
        Status::Ok as i32
    }
}

pub fn get_processes_json() -> *const u8 {
    PROCS_JSON.ptr()
}

pub fn kill_process(pid: u32) -> i32 {
    if pid == 0 || pid == 4 {
        set_message("系统进程不能结束");
        return Status::Error as i32;
    }
    unsafe {
        let h = OpenProcess(PROCESS_TERMINATE, 0, pid);
        if h.is_null() {
            let err = GetLastError();
            if err == ERROR_INVALID_PARAMETER {
                set_message("这个进程已经不在了");
                Status::Error as i32
            } else if err == ERROR_ACCESS_DENIED {
                set_message("结束这个进程需要管理员权限");
                Status::ElevationRequired as i32
            } else {
                set_message(&format!("打不开这个进程（错误 {}：{}）", err, format_win_error(err)));
                Status::Error as i32
            }
        } else {
            let rc = TerminateProcess(h, 1);
            let err = GetLastError();
            CloseHandle(h);
            if rc != 0 {
                set_message("进程已结束");
                Status::Ok as i32
            } else if err == ERROR_ACCESS_DENIED {
                set_message("结束这个进程需要管理员权限");
                Status::ElevationRequired as i32
            } else {
                set_message(&format!("没能结束这个进程（错误 {}：{}）", err, format_win_error(err)));
                Status::Error as i32
            }
        }
    }
}