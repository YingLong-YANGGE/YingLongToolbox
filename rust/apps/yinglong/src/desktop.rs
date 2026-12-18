//! 块③ 桌面与工具：桌面图标显隐、外壳图标修复（图标缓存 / 托盘图标历史）、
//! 重启资源管理器、锁屏、任务管理器、设备管理器、系统设置页。
//! 文案对齐 _reference/core-strings.txt 与 2.0.0 的 NativeCore 调用约定。

use crate::status::{set_message, Status};
use crate::util::{format_win_error, from_wide_ptr, to_wide};
use std::ffi::c_void;
use std::ptr;
use std::time::Instant;

type Handle = *mut c_void;
type Bool = i32;
type Hkey = *mut c_void;

const HKEY_CURRENT_USER: Hkey = 0x8000_0001usize as Hkey;
const KEY_QUERY_VALUE: u32 = 0x0001;
const KEY_SET_VALUE: u32 = 0x0002;
const REG_DWORD: u32 = 4;
const ERROR_SUCCESS: i32 = 0;
const ERROR_FILE_NOT_FOUND: i32 = 2;

const PROCESS_TERMINATE: u32 = 0x0001;
const TH32CS_SNAPPROCESS: u32 = 0x0000_0002;
const INVALID_HANDLE_VALUE: Handle = -1isize as Handle;
const CREATE_NO_WINDOW: u32 = 0x0800_0000;
const SW_SHOWNORMAL: i32 = 1;
const SW_SHOW: i32 = 5;
const SW_HIDE: i32 = 0;

const ICON_CACHE_FILE: &str = "IconCache.db";
const EXPLORER_DIR: &str = "Microsoft\\Windows\\Explorer";
const DESKTOP_ADVANCED_KEY: &str = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced";
const TRAY_NOTIFY_KEYS: [&str; 2] = [
    "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\TrayNotify",
    "Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\TrayNotify",
];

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

#[link(name = "kernel32")]
extern "system" {
    fn GetLastError() -> u32;
    fn CloseHandle(h: Handle) -> Bool;
    fn GetWindowsDirectoryW(buf: *mut u16, size: u32) -> u32;
    fn GetSystemDirectoryW(buf: *mut u16, size: u32) -> u32;
    #[link_name = "CreateProcessW"]
    fn CreateProcessW_desktop(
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
    fn OpenProcess(access: u32, inherit: Bool, pid: u32) -> Handle;
    fn TerminateProcess(h: Handle, code: u32) -> Bool;
    fn CreateToolhelp32Snapshot(flags: u32, pid: u32) -> Handle;
    fn Process32FirstW(snap: Handle, entry: *mut ProcessEntry32W) -> Bool;
    fn Process32NextW(snap: Handle, entry: *mut ProcessEntry32W) -> Bool;
}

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
    fn RegDeleteValueW(key: Hkey, value: *const u16) -> i32;
    fn RegCloseKey(key: Hkey) -> i32;
}

#[link(name = "user32")]
extern "system" {
    fn LockWorkStation() -> Bool;
    fn FindWindowW(class: *const u16, title: *const u16) -> Handle;
    fn FindWindowExW(parent: Handle, after: Handle, class: *const u16, title: *const u16) -> Handle;
    fn ShowWindow(hwnd: Handle, cmd: i32) -> Bool;
}

#[link(name = "shell32")]
extern "system" {
    fn ShellExecuteW(
        hwnd: Handle,
        op: *const u16,
        file: *const u16,
        params: *const u16,
        dir: *const u16,
        show: i32,
    ) -> isize;
}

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

unsafe fn shell_open(file: &str, params: Option<&str>) -> bool {
    let f = to_wide(file);
    let p = params.map(to_wide);
    let r = ShellExecuteW(
        ptr::null_mut(),
        ptr::null(),
        f.as_ptr(),
        p.as_ref().map_or(ptr::null(), |v| v.as_ptr()),
        ptr::null(),
        SW_SHOWNORMAL,
    );
    r > 32
}

// ───────────────────────── 桌面图标显隐 ─────────────────────────

/// 0/1 = 隐藏/显示；负数 = 失败。
pub fn get_desktop_icons_visible() -> i32 {
    unsafe {
        let sub = to_wide(DESKTOP_ADVANCED_KEY);
        let mut key: Hkey = ptr::null_mut();
        if RegOpenKeyExW(HKEY_CURRENT_USER, sub.as_ptr(), 0, KEY_QUERY_VALUE, &mut key) != ERROR_SUCCESS {
            set_message("读取桌面图标设置失败");
            return -1;
        }
        let val = to_wide("HideIcons");
        let mut data: u32 = 0;
        let mut size = std::mem::size_of::<u32>() as u32;
        let mut kind: u32 = 0;
        let rc = RegQueryValueExW(
            key,
            val.as_ptr(),
            ptr::null_mut(),
            &mut kind,
            &mut data as *mut u32 as *mut u8,
            &mut size,
        );
        RegCloseKey(key);
        if rc == ERROR_FILE_NOT_FOUND {
            set_message("当前显示桌面图标");
            return 1;
        }
        if rc != ERROR_SUCCESS {
            set_message("读取桌面图标设置失败");
            return -1;
        }
        if data != 0 {
            set_message("当前隐藏桌面图标");
            0
        } else {
            set_message("当前显示桌面图标");
            1
        }
    }
}

/// 找到桌面图标列表视图（SysListView32）并立即显隐；找不到返回 false。
unsafe fn show_desktop_listview(show: bool) -> bool {
    let class_progman = to_wide("Progman");
    let class_defview = to_wide("SHELLDLL_DefView");
    let class_workerw = to_wide("WorkerW");
    let class_listview = to_wide("SysListView32");

    let mut defview = FindWindowExW(FindWindowW(class_progman.as_ptr(), ptr::null()), ptr::null_mut(), class_defview.as_ptr(), ptr::null());
    if defview.is_null() {
        // Win10/11 桌面挂在某个 WorkerW 下面
        let mut worker = ptr::null_mut();
        loop {
            worker = FindWindowExW(ptr::null_mut(), worker, class_workerw.as_ptr(), ptr::null());
            if worker.is_null() {
                break;
            }
            let candidate = FindWindowExW(worker, ptr::null_mut(), class_defview.as_ptr(), ptr::null());
            if !candidate.is_null() {
                defview = candidate;
                break;
            }
        }
    }
    if defview.is_null() {
        return false;
    }
    let listview = FindWindowExW(defview, ptr::null_mut(), class_listview.as_ptr(), ptr::null());
    if listview.is_null() {
        return false;
    }
    ShowWindow(listview, if show { SW_SHOW } else { SW_HIDE }) != 0
}

pub fn set_desktop_icons_visible(visible: i32) -> i32 {
    let show = visible != 0;
    unsafe {
        let sub = to_wide(DESKTOP_ADVANCED_KEY);
        let mut key: Hkey = ptr::null_mut();
        let mut disp: u32 = 0;
        if RegCreateKeyExW(
            HKEY_CURRENT_USER,
            sub.as_ptr(),
            0,
            ptr::null(),
            0,
            KEY_SET_VALUE,
            ptr::null_mut(),
            &mut key,
            &mut disp,
        ) != ERROR_SUCCESS
        {
            return fail(Status::Error, "打开桌面设置注册表项失败");
        }
        let val = to_wide("HideIcons");
        let data: u32 = if show { 0 } else { 1 };
        let rc = RegSetValueExW(key, val.as_ptr(), 0, REG_DWORD, &data as *const u32 as *const u8, 4);
        RegCloseKey(key);
        if rc != ERROR_SUCCESS {
            return fail(Status::Error, "写入桌面图标设置失败");
        }
        let refreshed = show_desktop_listview(show);
        if refreshed {
            ok(if show { "已显示桌面图标" } else { "已隐藏桌面图标" })
        } else {
            ok("设置已保存，但桌面图标视图未能立即刷新，重启资源管理器后生效")
        }
    }
}

// ───────────────────────── 资源管理器 / 图标缓存 ─────────────────────────

fn enum_explorer_pids() -> Vec<u32> {
    let mut pids = Vec::new();
    unsafe {
        let snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
        if snap == INVALID_HANDLE_VALUE || snap.is_null() {
            return pids;
        }
        let mut entry: ProcessEntry32W = std::mem::zeroed();
        entry.dw_size = std::mem::size_of::<ProcessEntry32W>() as u32;
        let mut more = Process32FirstW(snap, &mut entry) != 0;
        while more {
            let mut len = 0usize;
            while len < entry.sz_exe_file.len() && entry.sz_exe_file[len] != 0 {
                len += 1;
            }
            let name = String::from_utf16_lossy(&entry.sz_exe_file[..len]);
            if name.eq_ignore_ascii_case("explorer.exe") {
                pids.push(entry.th32_process_id);
            }
            more = Process32NextW(snap, &mut entry) != 0;
        }
        CloseHandle(snap);
    }
    pids
}

fn kill_explorers() -> bool {
    unsafe {
        for pid in enum_explorer_pids() {
            let h = OpenProcess(PROCESS_TERMINATE, 0, pid);
            if !h.is_null() {
                TerminateProcess(h, 1);
                CloseHandle(h);
            }
        }
    }
    // 最多等 3 秒，确认都退干净
    for _ in 0..30 {
        if enum_explorer_pids().is_empty() {
            return true;
        }
        std::thread::sleep(std::time::Duration::from_millis(100));
    }
    enum_explorer_pids().is_empty()
}

fn start_explorer() -> Result<(), &'static str> {
    unsafe {
        let mut dir = [0u16; 260];
        let n = GetWindowsDirectoryW(dir.as_mut_ptr(), dir.len() as u32);
        if n == 0 || n as usize >= dir.len() {
            return Err("读不到系统目录");
        }
        let dir_text = String::from_utf16_lossy(&dir[..n as usize]);
        let exe = format!("{}\\explorer.exe", dir_text);
        let mut cmd = to_wide(&format!("\"{}\"", exe));
        let mut si = [0u8; 104];
        let mut pi = [0usize; 4];
        si[0..4].copy_from_slice(&(104u32).to_le_bytes());
        if CreateProcessW_desktop(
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
            return Err("没能拉起资源管理器，请手动开一次");
        }
        CloseHandle(pi[0] as Handle);
        CloseHandle(pi[1] as Handle);
        Ok(())
    }
}

fn local_appdata() -> Option<String> {
    std::env::var("LOCALAPPDATA").ok().filter(|s| !s.is_empty())
}

fn delete_icon_cache_files() -> usize {
    let mut removed = 0usize;
    let base = match local_appdata() {
        Some(v) => v,
        None => return 0,
    };
    let direct = format!("{}\\{}", base, ICON_CACHE_FILE);
    if std::fs::remove_file(&direct).is_ok() {
        removed += 1;
    }
    let dir = format!("{}\\{}", base, EXPLORER_DIR);
    if let Ok(entries) = std::fs::read_dir(&dir) {
        for entry in entries.flatten() {
            let name = entry.file_name().to_string_lossy().to_ascii_lowercase();
            if (name.starts_with("iconcache_") || name.starts_with("thumbcache_")) && name.ends_with(".db") {
                if std::fs::remove_file(entry.path()).is_ok() {
                    removed += 1;
                }
            }
        }
    }
    removed
}

fn reset_tray_history() {
    unsafe {
        for path in TRAY_NOTIFY_KEYS {
            let sub = to_wide(path);
            let mut key: Hkey = ptr::null_mut();
            if RegOpenKeyExW(HKEY_CURRENT_USER, sub.as_ptr(), 0, KEY_SET_VALUE, &mut key) == ERROR_SUCCESS {
                for value in ["IconStreams", "PastIconsStream"] {
                    let v = to_wide(value);
                    RegDeleteValueW(key, v.as_ptr());
                }
                RegCloseKey(key);
            }
        }
    }
}

pub fn restart_explorer() -> i32 {
    if !kill_explorers() {
        return fail(Status::Error, "资源管理器没能正常结束，图标缓存可能没清干净，请稍后重试");
    }
    match start_explorer() {
        Ok(()) => ok("资源管理器已重启"),
        Err(_) => fail(Status::Error, "没能拉起资源管理器，请手动开一次"),
    }
}

pub fn repair_shell_icons(flags: i32) -> i32 {
    let flags = flags & 3;
    if flags == 0 {
        return fail(Status::InvalidArgument, "至少要勾选一项要修复的内容");
    }
    let started = Instant::now();
    let mut removed = 0usize;
    if flags & 1 != 0 {
        removed = delete_icon_cache_files();
    }
    if flags & 2 != 0 {
        reset_tray_history();
    }
    if !kill_explorers() {
        return fail(Status::Error, "资源管理器没能正常结束，图标缓存可能没清干净，请稍后重试");
    }
    // 杀进程前可能已锁定文件，杀掉后再清一次（只统计首次没删掉的）
    if flags & 1 != 0 {
        let extra = delete_icon_cache_files();
        removed += extra;
    }
    if flags & 2 != 0 {
        reset_tray_history();
    }
    let launch = start_explorer();
    let secs = format!("{:.1}", started.elapsed().as_secs_f64());
    if launch.is_err() {
        return fail(Status::Error, "图标缓存已清理，但资源管理器未能重新启动，请手动运行 explorer.exe");
    }
    let message = match flags {
        1 => format!("已清理 {} 个图标缓存文件并重新启动资源管理器，用时 {} 秒", removed, secs),
        2 => format!("托盘图标历史已重置并重新启动资源管理器，用时 {} 秒", secs),
        _ => format!("已清理 {} 个图标缓存文件，托盘图标历史已重置，资源管理器已重启，用时 {} 秒", removed, secs),
    };
    ok(&message)
}

// ───────────────────────── 锁屏 / 工具窗口 ─────────────────────────

pub fn lock_workstation() -> i32 {
    unsafe {
        if LockWorkStation() != 0 {
            ok("已锁定当前会话")
        } else {
            fail(Status::Error, &error_with_code("锁定工作站失败", GetLastError()))
        }
    }
}

pub fn open_task_manager() -> i32 {
    let exe = unsafe {
        let mut dir = [0u16; 260];
        let n = GetSystemDirectoryW(dir.as_mut_ptr(), dir.len() as u32);
        if n == 0 || n as usize >= dir.len() {
            return fail(Status::Error, "启动任务管理器失败");
        }
        format!("{}\\Taskmgr.exe", String::from_utf16_lossy(&dir[..n as usize]))
    };
    if unsafe { shell_open(&exe, None) } {
        if crate::sysinfo::is_elevated() {
            ok("已以管理员权限启动任务管理器")
        } else {
            ok("已启动任务管理器（非管理员上下文，部分功能受限）")
        }
    } else {
        fail(Status::Error, "启动任务管理器失败")
    }
}

pub fn open_device_manager() -> i32 {
    if unsafe { shell_open("mmc.exe", Some("devmgmt.msc")) } {
        ok("已打开设备管理器")
    } else {
        fail(Status::Error, "打开设备管理器失败")
    }
}

// ───────────────────────── 系统设置页 ─────────────────────────

pub fn open_settings_page(page: *const u16) -> i32 {
    let key = match unsafe { from_wide_ptr(page) } {
        Some(t) => t,
        None => return fail(Status::InvalidArgument, "没指定要打开的系统页面"),
    };
    let key = key.trim();
    if key.is_empty() {
        return fail(Status::InvalidArgument, "没指定要打开的系统页面");
    }
    let k = key.to_ascii_lowercase();
    let (ok_msg, launched) = match k.as_str() {
        "network" | "network-status" => ("已打开网络状态页", unsafe { shell_open("ms-settings:network-status", None) }),
        "about" => ("已打开系统信息页", unsafe { shell_open("ms-settings:about", None) }),
        "storage" | "storagesense" => ("已打开存储设置页", unsafe { shell_open("ms-settings:storagesense", None) }),
        "update" | "windowsupdate" => ("已打开 Windows 更新页", unsafe { shell_open("ms-settings:windowsupdate", None) }),
        "startup" | "startupapps" => ("已打开开机启动项设置页", unsafe { shell_open("ms-settings:startupapps", None) }),
        "env" => ("已打开环境变量编辑窗口", unsafe { shell_open("rundll32.exe", Some("sysdm.cpl,EditEnvironmentVariables")) }),
        _ => return fail(Status::InvalidArgument, "未知的系统页面标识"),
    };
    if launched {
        ok(ok_msg)
    } else {
        fail(Status::Error, "打开系统设置页失败")
    }
}