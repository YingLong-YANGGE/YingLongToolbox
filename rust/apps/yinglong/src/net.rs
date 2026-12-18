//! 块④ 网络：DNS 缓存 / 重置协议栈 / 网络连通性检查 / 网卡列表与 DNS 设置 /
//! hosts 文件读写 / 系统代理设置。
//! 文案与 JSON 形状对齐 2.0.0（NetDoctorView、NetworkPlusService、core-strings.txt）。

use crate::status::{set_message, JsonSlot, Status, WideSlot};
use crate::util::{from_wide_ptr, json_escape, to_wide};
use std::ffi::{c_void, CStr};
use std::ptr;

type Handle = *mut c_void;
type Bool = i32;
type Hkey = *mut c_void;

const HKEY_CURRENT_USER: Hkey = 0x8000_0001usize as Hkey;
const KEY_SET_VALUE: u32 = 0x0002;
const REG_SZ: u32 = 1;
const REG_DWORD: u32 = 4;
const ERROR_SUCCESS: i32 = 0;
const RRF_RT_REG_SZ: u32 = 0x0000_0002;
const RRF_RT_REG_DWORD: u32 = 0x0000_0010;

const INTERNET_SETTINGS_KEY: &str = "Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings";
const TCPIP_INTERFACES_KEY: &str = "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters\\Interfaces\\";

const AF_INET: i32 = 2;
const AF_INET6: i32 = 23;
const SOCK_STREAM: i32 = 1;
const IPPROTO_TCP: i32 = 6;
const FIONBIO: i32 = -2147195266; // 0x8004667E
const WSAEWOULDBLOCK: i32 = 10035;
const INVALID_SOCKET: usize = !0usize;

static NETCHECK_JSON: JsonSlot = JsonSlot::new();
static ADAPTERS_JSON: JsonSlot = JsonSlot::new();
static HOSTS_TEXT: WideSlot = WideSlot::new();

#[repr(C)]
struct WsaData {
    data: [u8; 512],
}

#[repr(C)]
struct TimeVal {
    tv_sec: i32,
    tv_usec: i32,
}

#[repr(C)]
struct FdSet {
    count: u32,
    array: [usize; 64],
}

#[repr(C)]
struct SockAddrIn {
    family: u16,
    port: u16,
    addr: u32,
    zero: [u8; 8],
}

#[repr(C)]
struct AddrInfoHints {
    flags: i32,
    family: i32,
    socktype: i32,
    protocol: i32,
    addrlen: usize,
    canonname: *mut i8,
    addr: *mut c_void,
    next: *mut c_void,
}

#[link(name = "kernel32")]
extern "system" {
    fn LoadLibraryW(name: *const u16) -> Handle;
    fn GetProcAddress(module: Handle, name: *const u8) -> *mut c_void;
    fn FreeLibrary(module: Handle) -> Bool;
    fn GetWindowsDirectoryW(buf: *mut u16, size: u32) -> u32;
    #[link_name = "CreateProcessW"]
    fn CreateProcessW_net(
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
    fn CloseHandle(h: Handle) -> Bool;
}

#[link(name = "advapi32")]
extern "system" {
    fn RegGetValueW(
        key: Hkey,
        subkey: *const u16,
        value: *const u16,
        flags: u32,
        type_out: *mut u32,
        data: *mut c_void,
        size: *mut u32,
    ) -> i32;
    fn RegOpenKeyExW(key: Hkey, subkey: *const u16, options: u32, sam: u32, result: *mut Hkey) -> i32;
    fn RegSetValueExW(key: Hkey, value: *const u16, reserved: u32, kind: u32, data: *const u8, size: u32) -> i32;
    fn RegCloseKey(key: Hkey) -> i32;
}

#[link(name = "iphlpapi")]
extern "system" {
    fn GetAdaptersAddresses(
        family: u32,
        flags: u32,
        reserved: *mut c_void,
        addresses: *mut u8,
        size: *mut u32,
    ) -> u32;
    fn IcmpCreateFile() -> Handle;
    fn IcmpSendEcho(
        handle: Handle,
        destination: u32,
        request: *mut c_void,
        request_size: u16,
        options: *mut c_void,
        reply: *mut c_void,
        reply_size: u32,
        timeout: u32,
    ) -> u32;
    fn IcmpCloseHandle(handle: Handle) -> Bool;
}

#[link(name = "ws2_32")]
extern "system" {
    fn WSAStartup(version: u16, data: *mut WsaData) -> i32;
    fn WSACleanup() -> i32;
    fn getaddrinfo(node: *const i8, service: *const i8, hints: *const AddrInfoHints, res: *mut *mut c_void) -> i32;
    fn freeaddrinfo(res: *mut c_void);
    fn socket(family: i32, kind: i32, protocol: i32) -> usize;
    fn ioctlsocket(s: usize, cmd: i32, arg: *mut u32) -> i32;
    fn connect(s: usize, name: *const u8, namelen: i32) -> i32;
    fn select(nfds: i32, read: *mut FdSet, write: *mut FdSet, except: *mut FdSet, timeout: *const TimeVal) -> i32;
    fn closesocket(s: usize) -> i32;
    fn htons(host: u16) -> u16;
    fn inet_addr(cp: *const i8) -> u32;
    fn WSAGetLastError() -> i32;
}

#[link(name = "wininet")]
extern "system" {
    fn InternetSetOptionW(h: Handle, option: u32, buffer: *mut c_void, len: u32) -> Bool;
}

fn fail(status: Status, message: &str) -> i32 {
    set_message(message);
    status as i32
}

fn ok(message: &str) -> i32 {
    set_message(message);
    Status::Ok as i32
}

// (保留给后续错误码拼接)

// ───────────────────────── 小工具 ─────────────────────────

fn read_reg_sz(hkey: Hkey, subkey: &str, value: &str) -> Option<String> {
    unsafe {
        let sub = to_wide(subkey);
        let val = to_wide(value);
        let mut size: u32 = 0;
        let rc = RegGetValueW(hkey, sub.as_ptr(), val.as_ptr(), RRF_RT_REG_SZ, ptr::null_mut(), ptr::null_mut(), &mut size);
        if rc != 0 || size == 0 {
            return None;
        }
        let mut buf = vec![0u16; (size as usize).div_ceil(2) + 1];
        let mut size2 = (buf.len() * 2) as u32;
        let rc = RegGetValueW(hkey, sub.as_ptr(), val.as_ptr(), RRF_RT_REG_SZ, ptr::null_mut(), buf.as_mut_ptr() as *mut c_void, &mut size2);
        if rc != 0 {
            return None;
        }
        let mut len = 0usize;
        while len < buf.len() && buf[len] != 0 {
            len += 1;
        }
        Some(String::from_utf16_lossy(&buf[..len]))
    }
}

fn read_reg_dword(hkey: Hkey, subkey: &str, value: &str) -> Option<u32> {
    unsafe {
        let sub = to_wide(subkey);
        let val = to_wide(value);
        let mut data: u32 = 0;
        let mut size: u32 = 4;
        let rc = RegGetValueW(
            hkey,
            sub.as_ptr(),
            val.as_ptr(),
            RRF_RT_REG_DWORD,
            ptr::null_mut(),
            &mut data as *mut u32 as *mut c_void,
            &mut size,
        );
        if rc == 0 {
            Some(data)
        } else {
            None
        }
    }
}

/// 跑一个命令行程序并等它结束，返回退出码；启动失败返回 None。
fn run_process(exe: &str, args: &str, timeout_ms: u32) -> Option<u32> {
    unsafe {
        let mut cmd = to_wide(&format!("\"{}\" {}", exe, args));
        let mut si = [0u8; 104];
        let mut pi = [0usize; 4];
        si[0..4].copy_from_slice(&(104u32).to_le_bytes());
        if CreateProcessW_net(
            ptr::null(),
            cmd.as_mut_ptr(),
            ptr::null_mut(),
            ptr::null_mut(),
            0,
            0x0800_0000,
            ptr::null_mut(),
            ptr::null(),
            &mut si,
            &mut pi,
        ) == 0
        {
            return None;
        }
        let wait = WaitForSingleObject(pi[0] as Handle, timeout_ms);
        let mut code: u32 = 0;
        if wait != 0 {
            // 0 = WAIT_OBJECT_0
            let _ = GetExitCodeProcess(pi[0] as Handle, &mut code);
        }
        CloseHandle(pi[0] as Handle);
        CloseHandle(pi[1] as Handle);
        Some(code)
    }
}

fn system_root() -> String {
    std::env::var("SystemRoot").unwrap_or_else(|_| "C:\\Windows".to_string())
}

fn hosts_path() -> String {
    format!("{}\\System32\\drivers\\etc\\hosts", system_root())
}

fn count_hosts_entries(text: &str) -> i32 {
    let mut count = 0i32;
    for line in text.lines() {
        let t = line.trim();
        if t.is_empty() || t.starts_with('#') {
            continue;
        }
        count += 1;
    }
    count
}

// ───────────────────────── DNS 缓存 / 协议栈 ─────────────────────────

fn flush_dns_native() -> bool {
    unsafe {
        let name = to_wide("dnsapi.dll");
        let module = LoadLibraryW(name.as_ptr());
        if module.is_null() {
            return false;
        }
        let sym = GetProcAddress(module, b"DnsFlushResolverCache\0".as_ptr());
        let mut success = false;
        if !sym.is_null() {
            let f: extern "system" fn() -> i32 = std::mem::transmute(sym);
            success = f() != 0;
        }
        FreeLibrary(module);
        success
    }
}

pub fn flush_dns_cache() -> i32 {
    if flush_dns_native() {
        ok("已刷新 DNS 解析缓存")
    } else {
        fail(Status::Error, "刷新 DNS 缓存失败，可尝试以管理员身份运行")
    }
}

pub fn reset_network_stack() -> i32 {
    let elevated = crate::sysinfo::is_elevated();
    let dir = {
        unsafe {
            let mut buf = [0u16; 260];
            let n = GetWindowsDirectoryW(buf.as_mut_ptr(), buf.len() as u32);
            if n == 0 || n as usize >= buf.len() {
                return fail(Status::Error, "读不到系统目录");
            }
            String::from_utf16_lossy(&buf[..n as usize])
        }
    };
    let netsh = format!("{}\\System32\\netsh.exe", dir);
    match run_process(&netsh, "winsock reset", 30000) {
        Some(0) => {}
        _ => {
            return if elevated {
                fail(Status::Error, "重置 Winsock 失败，请稍后重试")
            } else {
                fail(Status::ElevationRequired, "重置 Winsock 失败，请稍后重试")
            };
        }
    }
    match run_process(&netsh, "int ip reset", 30000) {
        Some(0) => ok("已重置 Winsock 与 TCP/IP 协议栈，重启后完全生效"),
        _ => {
            if elevated {
                fail(Status::Error, "重置 TCP/IP 协议栈失败，请稍后重试")
            } else {
                fail(Status::ElevationRequired, "重置 TCP/IP 协议栈失败，请稍后重试")
            }
        }
    }
}

// ───────────────────────── 网卡枚举 ─────────────────────────

struct Adapter {
    alias: String,
    desc: String,
    guid: String,
    index: u32,
    up: bool,
    ipv4: String,
    gateway: String,
    dhcp: bool,
    dns_auto: bool,
    dns: Vec<String>,
}

unsafe fn read_u32(base: *const u8, off: usize) -> u32 {
    ptr::read_unaligned(base.add(off) as *const u32)
}
unsafe fn read_ptr(base: *const u8, off: usize) -> *const u8 {
    ptr::read_unaligned(base.add(off) as *const *const u8)
}
unsafe fn cstr_to_string(p: *const u8) -> String {
    if p.is_null() {
        return String::new();
    }
    CStr::from_ptr(p as *const i8).to_string_lossy().into_owned()
}
unsafe fn wide_ptr_string(p: *const u16) -> String {
    if p.is_null() {
        return String::new();
    }
    let mut len = 0usize;
    while *p.add(len) != 0 {
        len += 1;
    }
    String::from_utf16_lossy(std::slice::from_raw_parts(p, len))
}

fn sockaddr_to_ipv4(addr: *const u8) -> Option<String> {
    if addr.is_null() {
        return None;
    }
    unsafe {
        let family = ptr::read_unaligned(addr as *const u16);
        if family != AF_INET as u16 {
            return None;
        }
        let a = ptr::read_unaligned(addr.add(4) as *const u32);
        let b = a.to_ne_bytes();
        Some(format!("{}.{}.{}.{}", b[0], b[1], b[2], b[3]))
    }
}

fn enumerate_adapters() -> Option<Vec<Adapter>> {
    unsafe {
        let mut size: u32 = 16 * 1024;
        let mut rc: u32;
        let mut buf: Vec<u8>;
        loop {
            buf = vec![0u8; size as usize];
            rc = GetAdaptersAddresses(AF_INET as u32, 0x80, ptr::null_mut(), buf.as_mut_ptr(), &mut size); // GAA_FLAG_INCLUDE_GATEWAYS
            if rc == 111 && buf.len() < 4 * 1024 * 1024 {
                continue;
            }
            break;
        }
        if rc != 0 {
            if rc == 232 {
                // ERROR_NO_DATA：没有网卡
                return Some(Vec::new());
            }
            return None;
        }
        let mut out = Vec::new();
        let mut cur = buf.as_ptr();
        while !cur.is_null() {
            // IP_ADAPTER_ADDRESSES_LH（x64）固定偏移
            let if_index = read_u32(cur, 4);
            let adapter_name = read_ptr(cur, 16);
            let if_type = read_u32(cur, 100);
            if if_type == 24 {
                // 跳过回环网卡（2.0.0 不列出）
                cur = read_ptr(cur, 8);
                continue;
            }
            let first_unicast = read_ptr(cur, 24);
            let first_dns = read_ptr(cur, 48);
            let desc = wide_ptr_string(read_ptr(cur, 64) as *const u16);
            let alias = wide_ptr_string(read_ptr(cur, 72) as *const u16);
            let flags = read_u32(cur, 92);
            let oper_status = read_u32(cur, 104);
            let first_gateway = read_ptr(cur, 208);
            let guid = cstr_to_string(adapter_name);

            let mut ipv4 = String::new();
            if !first_unicast.is_null() {
                let sa = read_ptr(first_unicast, 16);
                if let Some(ip) = sockaddr_to_ipv4(sa) {
                    ipv4 = ip;
                }
            }
            let mut gateway = String::new();
            if !first_gateway.is_null() {
                let sa = read_ptr(first_gateway, 16);
                if let Some(ip) = sockaddr_to_ipv4(sa) {
                    gateway = ip;
                }
            }
            let mut dns = Vec::new();
            let mut node = first_dns;
            while !node.is_null() {
                let sa = read_ptr(node, 16);
                if let Some(ip) = sockaddr_to_ipv4(sa) {
                    if !dns.contains(&ip) {
                        dns.push(ip);
                    }
                }
                node = read_ptr(node, 8);
            }

            let reg_sub = format!("{}{}", TCPIP_INTERFACES_KEY, guid);
            let manual_dns = read_reg_sz(0x8000_0002usize as Hkey, &reg_sub, "NameServer").unwrap_or_default();
            let dns_auto = manual_dns.trim().is_empty();

            let up = oper_status == 1;
            out.push(Adapter {
                alias,
                desc,
                guid,
                index: if_index,
                up,
                ipv4,
                gateway,
                dhcp: (flags & 0x4) != 0,
                dns_auto,
                dns,
            });
            cur = read_ptr(cur, 8);
        }
        Some(out)
    }
}

pub fn list_network_adapters() -> i32 {
    let adapters = match enumerate_adapters() {
        Some(v) => v,
        None => return fail(Status::Error, "枚举网卡失败"),
    };
    let mut json = String::from("[");
    for (i, a) in adapters.iter().enumerate() {
        if i > 0 {
            json.push(',');
        }
        let dns = a
            .dns
            .iter()
            .map(|d| format!("\"{}\"", json_escape(d)))
            .collect::<Vec<_>>()
            .join(",");
        json.push_str(&format!(
            "{{\"alias\":\"{}\",\"desc\":\"{}\",\"guid\":\"{}\",\"index\":{},\"up\":{},\"ipv4\":\"{}\",\"dhcp\":{},\"dnsAuto\":{},\"dns\":[{}]}}",
            json_escape(&a.alias),
            json_escape(&a.desc),
            json_escape(&a.guid),
            a.index,
            if a.up { "true" } else { "false" },
            json_escape(&a.ipv4),
            if a.dhcp { "true" } else { "false" },
            if a.dns_auto { "true" } else { "false" },
            dns
        ));
    }
    json.push(']');
    ADAPTERS_JSON.set(&json);
    ok(&format!("共读取到 {}块网卡", adapters.len()))
}

pub fn get_network_adapters_json() -> *const u8 {
    ADAPTERS_JSON.ptr()
}

fn is_ipv4(text: &str) -> bool {
    let parts: Vec<&str> = text.split('.').collect();
    if parts.len() != 4 {
        return false;
    }
    parts.iter().all(|p| {
        !p.is_empty() && p.len() <= 3 && p.bytes().all(|b| b.is_ascii_digit()) && p.parse::<u16>().map(|v| v <= 255).unwrap_or(false)
    })
}

pub fn set_adapter_dns(alias_ptr: *const u16, servers_ptr: *const u16) -> i32 {
    let alias = match unsafe { from_wide_ptr(alias_ptr) } {
        Some(a) if !a.trim().is_empty() => a,
        _ => return fail(Status::InvalidArgument, "没有指定网卡"),
    };
    if alias.contains('"') {
        return fail(Status::Error, "网卡名里有引号，无法安全写入");
    }
    let servers = unsafe { from_wide_ptr(servers_ptr) }.unwrap_or_default();
    let alias_arg = format!("name=\"{}\"", alias);
    let elevated = crate::sysinfo::is_elevated();
    let fail_for = |base: &str| -> i32 {
        if elevated {
            fail(Status::Error, base)
        } else {
            fail(Status::ElevationRequired, base)
        }
    };
    let dir = unsafe {
        let mut buf = [0u16; 260];
        let n = GetWindowsDirectoryW(buf.as_mut_ptr(), buf.len() as u32);
        if n == 0 || n as usize >= buf.len() {
            return fail(Status::Error, "读不到系统目录");
        }
        String::from_utf16_lossy(&buf[..n as usize])
    };
    let netsh = format!("{}\\System32\\netsh.exe", dir);

    let list: Vec<String> = servers
        .split(|c: char| c == ',' || c == ' ' || c == ';' || c == '\t' || c == '，')
        .map(|s| s.trim().to_string())
        .filter(|s| !s.is_empty())
        .collect();
    if list.is_empty() {
        // 改回自动获取
        match run_process(&netsh, &format!("interface ipv4 set dnsservers {} source=dhcp", alias_arg), 15000) {
            Some(0) => return ok("已把这块网卡的 DNS 改回自动获取"),
            Some(_) => return fail_for("把 DNS 改回自动获取失败"),
            None => return fail_for("把 DNS 改回自动获取失败"),
        }
    }
    for s in &list {
        if !is_ipv4(s) {
            return fail(Status::InvalidArgument, &format!("地址格式不对：{}", s));
        }
    }
    match run_process(
        &netsh,
        &format!("interface ipv4 set dnsservers {} static {} primary validate=no", alias_arg, list[0]),
        15000,
    ) {
        Some(0) => {}
        _ => return fail_for("写入首选 DNS 失败"),
    }
    for (i, s) in list.iter().enumerate().skip(1) {
        match run_process(
            &netsh,
            &format!("interface ipv4 add dnsservers {} {} index={} validate=no", alias_arg, s, i + 1),
            15000,
        ) {
            Some(0) => {}
            _ => return fail_for("写入备用 DNS 失败"),
        }
    }
    ok(&format!("已把这块网卡的 DNS 改成 {}", list.join(", ")))
}

// ───────────────────────── hosts ─────────────────────────

pub fn get_hosts_file() -> i32 {
    let path = hosts_path();
    match std::fs::read(&path) {
        Ok(bytes) => {
            if bytes.len() > 1024 * 1024 {
                return fail(Status::Error, "hosts 文件超过 1 MB，超出这一页能编辑的范围");
            }
            let text = String::from_utf8_lossy(&bytes).into_owned();
            HOSTS_TEXT.set(&text);
            ok("已读取 hosts 文件")
        }
        Err(_) => fail(Status::Error, "打开 hosts 文件失败"),
    }
}

pub fn get_hosts_text() -> *const u16 {
    HOSTS_TEXT.ptr()
}

pub fn set_hosts_file(text_ptr: *const u16) -> i32 {
    let text = match unsafe { from_wide_ptr(text_ptr) } {
        Some(t) => t,
        None => return fail(Status::InvalidArgument, "参数为空"),
    };
    if text.len() > 1024 * 1024 {
        return fail(Status::Error, "hosts 文件超过 1 MB，超出这一页能编辑的范围");
    }
    let path = hosts_path();
    let backup = format!("{}.yinglong.bak", path);
    if std::path::Path::new(&path).exists() {
        let _ = std::fs::copy(&path, &backup);
    }
    match std::fs::write(&path, text.as_bytes()) {
        Ok(()) => {
            flush_dns_native();
            ok("hosts 已保存，DNS 缓存也一并刷新了（备份在 hosts.yinglong.bak）")
        }
        Err(e) if e.kind() == std::io::ErrorKind::PermissionDenied => {
            fail(Status::ElevationRequired, "写 hosts 需要管理员权限")
        }
        Err(_) => fail(Status::Error, "写入 hosts 文件失败"),
    }
}

// ───────────────────────── 系统代理 ─────────────────────────

pub fn get_proxy_settings(enabled: *mut i32, server: *mut u16, server_chars: i32, bypass: *mut u16, bypass_chars: i32) -> i32 {
    if enabled.is_null() || server.is_null() || bypass.is_null() || server_chars <= 0 || bypass_chars <= 0 {
        return fail(Status::InvalidArgument, "参数为空");
    }
    let on = read_reg_dword(HKEY_CURRENT_USER, INTERNET_SETTINGS_KEY, "ProxyEnable").unwrap_or(0) != 0;
    let server_text = read_reg_sz(HKEY_CURRENT_USER, INTERNET_SETTINGS_KEY, "ProxyServer").unwrap_or_default();
    let bypass_text = read_reg_sz(HKEY_CURRENT_USER, INTERNET_SETTINGS_KEY, "ProxyOverride").unwrap_or_default();
    unsafe {
        *enabled = if on { 1 } else { 0 };
        write_wide_buf(server, server_chars, &server_text);
        write_wide_buf(bypass, bypass_chars, &bypass_text);
    }
    ok("已读取代理设置")
}

unsafe fn write_wide_buf(dst: *mut u16, chars: i32, text: &str) {
    let cap = chars.max(0) as usize;
    if cap == 0 {
        return;
    }
    let wide: Vec<u16> = text.encode_utf16().take(cap - 1).collect();
    for (i, c) in wide.iter().enumerate() {
        *dst.add(i) = *c;
    }
    *dst.add(wide.len()) = 0;
}

pub fn set_proxy_settings(enabled: i32, server_ptr: *const u16, bypass_ptr: *const u16) -> i32 {
    let server = unsafe { from_wide_ptr(server_ptr) }.unwrap_or_default();
    let bypass = unsafe { from_wide_ptr(bypass_ptr) }.unwrap_or_default();
    unsafe {
        let sub = to_wide(INTERNET_SETTINGS_KEY);
        let mut key: Hkey = ptr::null_mut();
        if RegOpenKeyExW(HKEY_CURRENT_USER, sub.as_ptr(), 0, KEY_SET_VALUE, &mut key) != ERROR_SUCCESS {
            return fail(Status::Error, "写入代理设置失败");
        }
        let on: u32 = if enabled != 0 { 1 } else { 0 };
        let v_enable = to_wide("ProxyEnable");
        let v_server = to_wide("ProxyServer");
        let v_bypass = to_wide("ProxyOverride");
        let mut failed = false;
        if RegSetValueExW(key, v_enable.as_ptr(), 0, REG_DWORD, &on as *const u32 as *const u8, 4) != ERROR_SUCCESS {
            failed = true;
        }
        let server_w = to_wide(&server);
        if RegSetValueExW(
            key,
            v_server.as_ptr(),
            0,
            REG_SZ,
            server_w.as_ptr() as *const u8,
            (server_w.len() * 2) as u32,
        ) != ERROR_SUCCESS
        {
            failed = true;
        }
        let bypass_w = to_wide(&bypass);
        if RegSetValueExW(
            key,
            v_bypass.as_ptr(),
            0,
            REG_SZ,
            bypass_w.as_ptr() as *const u8,
            (bypass_w.len() * 2) as u32,
        ) != ERROR_SUCCESS
        {
            failed = true;
        }
        RegCloseKey(key);
        if failed {
            return fail(Status::Error, "写入代理设置失败");
        }
        // 通知 WinINet 立刻刷新
        let _ = InternetSetOptionW(ptr::null_mut(), 39, ptr::null_mut(), 0); // INTERNET_OPTION_SETTINGS_CHANGED
        let _ = InternetSetOptionW(ptr::null_mut(), 37, ptr::null_mut(), 0); // INTERNET_OPTION_REFRESH
        ok(if enabled != 0 { "系统代理已打开" } else { "系统代理已关闭" })
    }
}

// ───────────────────────── 网络连通性检查 ─────────────────────────

struct NetReport {
    step: i32,
    adapter: String,
    ip: String,
    gateway: String,
    gw_ok: i32,
    dns_ok: i32,
    dns_ms: i32,
    net_ok: i32,
    proxy_on: i32,
    proxy_server: String,
    hosts: i32,
}

fn ping_host(ip: &str) -> bool {
    let cstr = match std::ffi::CString::new(ip) {
        Ok(c) => c,
        Err(_) => return false,
    };
    unsafe {
        let addr = inet_addr(cstr.as_ptr());
        if addr == u32::MAX {
            return false;
        }
        let handle = IcmpCreateFile();
        if handle == ptr::null_mut() || handle == (-1isize as Handle) {
            return false;
        }
        let mut request = [0u8; 32];
        let mut reply = [0u8; 256];
        let got = IcmpSendEcho(
            handle,
            addr,
            request.as_mut_ptr() as *mut c_void,
            request.len() as u16,
            ptr::null_mut(),
            reply.as_mut_ptr() as *mut c_void,
            reply.len() as u32,
            1200,
        );
        IcmpCloseHandle(handle);
        got > 0
    }
}

/// 解析域名，成功时返回耗时毫秒；失败返回 None。
fn resolve_domain(name: &str) -> Option<i32> {
    let cname = std::ffi::CString::new(name).ok()?;
    let started = std::time::Instant::now();
    unsafe {
        let mut res: *mut c_void = ptr::null_mut();
        let rc = getaddrinfo(cname.as_ptr(), ptr::null(), ptr::null(), &mut res);
        if rc != 0 || res.is_null() {
            return None;
        }
        freeaddrinfo(res);
        Some((started.elapsed().as_millis() as i32).max(1))
    }
}

/// 尝试 TCP 连接到 host:port（先解析），成功返回 true。
fn tcp_probe(host: &str, port: u16, timeout_ms: i32) -> bool {
    let chost = match std::ffi::CString::new(host) {
        Ok(c) => c,
        Err(_) => return false,
    };
    let cport = match std::ffi::CString::new(port.to_string()) {
        Ok(c) => c,
        Err(_) => return false,
    };
    unsafe {
        let hints = AddrInfoHints {
            flags: 0,
            family: AF_INET,
            socktype: SOCK_STREAM,
            protocol: IPPROTO_TCP,
            addrlen: 0,
            canonname: ptr::null_mut(),
            addr: ptr::null_mut(),
            next: ptr::null_mut(),
        };
        let mut res: *mut c_void = ptr::null_mut();
        if getaddrinfo(chost.as_ptr(), cport.as_ptr(), &hints, &mut res) != 0 || res.is_null() {
            return false;
        }
        // 用 getaddrinfo 结果的 ai_addr（x64 偏移：addrlen@16, canonname@24, addr@32, next@40）
        let ai_addr = ptr::read_unaligned((res as *const u8).add(32) as *const *const u8);
        let ai_addrlen = ptr::read_unaligned((res as *const u8).add(16) as *const usize);
        if ai_addr.is_null() || ai_addrlen == 0 {
            freeaddrinfo(res);
            return false;
        }
        let sockaddr_copy: Vec<u8> = std::slice::from_raw_parts(ai_addr, ai_addrlen).to_vec();
        freeaddrinfo(res);

        let s = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
        if s == INVALID_SOCKET {
            return false;
        }
        let mut nonblock: u32 = 1;
        ioctlsocket(s, FIONBIO, &mut nonblock);
        let mut ok = connect(s, sockaddr_copy.as_ptr(), sockaddr_copy.len() as i32) == 0;
        if !ok {
            let err = WSAGetLastError();
            if err == WSAEWOULDBLOCK {
                let mut write_set = FdSet { count: 1, array: [0usize; 64] };
                write_set.array[0] = s;
                let tv = TimeVal { tv_sec: timeout_ms / 1000, tv_usec: (timeout_ms % 1000) * 1000 };
                let n = select(0, ptr::null_mut(), &mut write_set, ptr::null_mut(), &tv);
                ok = n > 0 && write_set.count > 0;
            }
        }
        closesocket(s);
        ok
    }
}

fn tcp_probe_ip(ip: &str, port: u16, timeout_ms: i32) -> bool {
    unsafe {
        let s = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
        if s == INVALID_SOCKET {
            return false;
        }
        let addr = SockAddrIn { family: AF_INET as u16, port: htons(port), addr: 0, zero: [0; 8] };
        let mut addr = addr;
        let c = match std::ffi::CString::new(ip) {
            Ok(c) => c,
            Err(_) => {
                closesocket(s);
                return false;
            }
        };
        addr.addr = inet_addr(c.as_ptr());
        let mut nonblock: u32 = 1;
        ioctlsocket(s, FIONBIO, &mut nonblock);
        let mut ok = connect(s, &addr as *const SockAddrIn as *const u8, std::mem::size_of::<SockAddrIn>() as i32) == 0;
        if !ok {
            let err = WSAGetLastError();
            if err == WSAEWOULDBLOCK {
                let mut write_set = FdSet { count: 1, array: [0usize; 64] };
                write_set.array[0] = s;
                let tv = TimeVal { tv_sec: timeout_ms / 1000, tv_usec: (timeout_ms % 1000) * 1000 };
                let n = select(0, ptr::null_mut(), &mut write_set, ptr::null_mut(), &tv);
                ok = n > 0 && write_set.count > 0;
            }
        }
        closesocket(s);
        ok
    }
}

fn run_network_check_inner() -> Result<NetReport, &'static str> {
    unsafe {
        let mut wsa = WsaData { data: [0u8; 512] };
        if WSAStartup(0x0202, &mut wsa) != 0 {
            return Err("初始化网络接口失败");
        }
    }
    let adapters = enumerate_adapters().unwrap_or_default();
    let mut chosen: Option<&Adapter> = None;
    for a in &adapters {
        if a.up && !a.ipv4.is_empty() && !a.gateway.is_empty() {
            chosen = Some(a);
            break;
        }
    }
    if chosen.is_none() {
        for a in &adapters {
            if a.up && !a.ipv4.is_empty() {
                chosen = Some(a);
                break;
            }
        }
    }
    if chosen.is_none() {
        for a in &adapters {
            if a.up {
                chosen = Some(a);
                break;
            }
        }
    }

    let proxy_on = read_reg_dword(HKEY_CURRENT_USER, INTERNET_SETTINGS_KEY, "ProxyEnable").unwrap_or(0) != 0;
    let proxy_server = read_reg_sz(HKEY_CURRENT_USER, INTERNET_SETTINGS_KEY, "ProxyServer").unwrap_or_default();
    let hosts = std::fs::read(hosts_path())
        .map(|b| count_hosts_entries(&String::from_utf8_lossy(&b)))
        .unwrap_or(0);

    let mut report = NetReport {
        step: 1,
        adapter: String::new(),
        ip: String::new(),
        gateway: String::new(),
        gw_ok: -1,
        dns_ok: -1,
        dns_ms: 0,
        net_ok: -1,
        proxy_on: if proxy_on { 1 } else { 0 },
        proxy_server,
        hosts,
    };

    let adapter = match chosen {
        Some(a) => a,
        None => {
            unsafe {
                WSACleanup();
            }
            return Ok(report);
        }
    };
    report.adapter = adapter.alias.clone();
    report.ip = adapter.ipv4.clone();
    report.gateway = adapter.gateway.clone();

    let gw_ok = !adapter.gateway.is_empty() && ping_host(&adapter.gateway);
    report.gw_ok = if gw_ok { 1 } else { 0 };
    if !gw_ok {
        report.step = 2;
        unsafe {
            WSACleanup();
        }
        return Ok(report);
    }

    let dns = resolve_domain("www.baidu.com");
    report.dns_ok = if dns.is_some() { 1 } else { 0 };
    report.dns_ms = dns.unwrap_or(0);

    // 外网连接：优先走域名+80 端口，DNS 不行就直接测一个公网 IP 的 53 端口
    let net_ok = if report.dns_ok == 1 {
        tcp_probe("www.baidu.com", 80, 2500) || tcp_probe("www.baidu.com", 443, 2500)
    } else {
        tcp_probe_ip("223.5.5.5", 53, 2500) || tcp_probe_ip("1.1.1.1", 443, 1500)
    };
    report.net_ok = if net_ok { 1 } else { 0 };

    report.step = if report.dns_ok == 0 && report.net_ok == 0 {
        3
    } else if report.dns_ok == 0 {
        3
    } else if report.net_ok == 0 {
        4
    } else {
        0
    };

    unsafe {
        WSACleanup();
    }
    Ok(report)
}

fn report_headline(r: &NetReport) -> String {
    match r.step {
        1 => "电脑没连上网络".to_string(),
        2 => "连上路由器了，但出不了门".to_string(),
        3 => {
            if r.dns_ok == 0 && r.net_ok == 1 {
                "解析异常：域名无法解析，但外网仍可连通，建议刷新 DNS 缓存".to_string()
            } else {
                "网络不通：DNS 解析与外网连接均失败，请检查网卡与路由器".to_string()
            }
        }
        4 => "外网连接超时：DNS 正常但外部端口不通，检查防火墙、代理或网络策略".to_string(),
        _ => format!("网络正常：DNS 解析成功，外网连通（{} 毫秒）", r.dns_ms),
    }
}

fn netcheck_json_string(r: &NetReport) -> String {
    format!(
        "{{\"step\":{},\"adapter\":\"{}\",\"ip\":\"{}\",\"gateway\":\"{}\",\"gwOk\":{},\"dnsOk\":{},\"dnsMs\":{},\"netOk\":{},\"proxyOn\":{},\"proxyServer\":\"{}\",\"hosts\":{}}}",
        r.step,
        json_escape(&r.adapter),
        json_escape(&r.ip),
        json_escape(&r.gateway),
        r.gw_ok,
        r.dns_ok,
        r.dns_ms,
        r.net_ok,
        r.proxy_on,
        json_escape(&r.proxy_server),
        r.hosts
    )
}

pub fn run_network_check() -> i32 {
    match run_network_check_inner() {
        Ok(report) => {
            NETCHECK_JSON.set(&netcheck_json_string(&report));
            let headline = report_headline(&report);
            ok(&format!("网络排查完成：{}", headline))
        }
        Err(e) => {
            NETCHECK_JSON.set("{}");
            fail(Status::Error, e)
        }
    }
}

pub fn get_net_check_json() -> *const u8 {
    NETCHECK_JSON.ptr()
}

pub fn test_network() -> i32 {
    match run_network_check_inner() {
        Ok(report) => {
            NETCHECK_JSON.set(&netcheck_json_string(&report));
            let headline = report_headline(&report);
            if report.step == 0 {
                ok(&headline)
            } else {
                fail(Status::Error, &headline)
            }
        }
        Err(e) => {
            NETCHECK_JSON.set("{}");
            fail(Status::Error, e)
        }
    }
}

// ───────────────────────── 供体检模块复用的只读小查询 ─────────────────────────

/// DNS 统计：返回 (DNS 总条数, 配了 DNS 的在线网卡数, 是否存在在线网卡)。
pub(crate) fn health_dns_summary() -> (i32, i32, bool) {
    // 2.0.0 口径：在线网卡的 IPv4 + IPv6 DNS 条目都计入（不去重）
    unsafe {
        let mut size: u32 = 16 * 1024;
        let mut rc: u32;
        let mut buf: Vec<u8>;
        loop {
            buf = vec![0u8; size as usize];
            rc = GetAdaptersAddresses(0, 0x80, ptr::null_mut(), buf.as_mut_ptr(), &mut size);
            if rc == 111 && buf.len() < 4 * 1024 * 1024 {
                continue;
            }
            break;
        }
        if rc != 0 {
            return (0, 0, false);
        }
        let mut any_up = false;
        let mut total = 0i32;
        let mut with_dns = 0i32;
        let mut cur = buf.as_ptr();
        while !cur.is_null() {
            let oper_status = read_u32(cur, 104);
            let if_type = read_u32(cur, 100);
            if oper_status == 1 && if_type != 24 {
                any_up = true;
                let mut n = 0i32;
                let mut node = read_ptr(cur, 48);
                while !node.is_null() {
                    let sa = read_ptr(node, 16);
                    if !sa.is_null() {
                        let fam = ptr::read_unaligned(sa as *const u16);
                        if fam == AF_INET as u16 || fam == AF_INET6 as u16 {
                            n += 1;
                        }
                    }
                    node = read_ptr(node, 8);
                }
                total += n;
                if n > 0 {
                    with_dns += 1;
                }
            }
            cur = read_ptr(cur, 8);
        }
        (total, with_dns, any_up)
    }
}

/// 体检用快速网络探测：返回 (DNS 耗时毫秒, flag：bit0 DNS 通 / bit1 外网通)。
pub(crate) fn health_net_probe() -> (i32, i32) {
    unsafe {
        let mut wsa = WsaData { data: [0u8; 512] };
        if WSAStartup(0x0202, &mut wsa) != 0 {
            return (0, 0);
        }
    }
    let dns = resolve_domain("www.baidu.com");
    let dns_ok = dns.is_some();
    let dns_ms = dns.unwrap_or(0);
    let net_ok = if dns_ok {
        tcp_probe("www.baidu.com", 80, 2500) || tcp_probe("www.baidu.com", 443, 2500)
    } else {
        tcp_probe_ip("223.5.5.5", 53, 2500)
    };
    unsafe {
        WSACleanup();
    }
    let flag = (if dns_ok { 1 } else { 0 }) | (if net_ok { 2 } else { 0 });
    (dns_ms, flag)
}