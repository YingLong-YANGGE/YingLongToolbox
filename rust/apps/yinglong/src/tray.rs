//! 块⑩ 托盘：隐藏消息窗口 + Shell_NotifyIconW 图标 / 提示 / 通知 / 回调。

use crate::status::{set_message, Status};
use crate::util::to_wide;
use std::ffi::c_void;
use std::ptr;
use std::sync::atomic::{AtomicUsize, Ordering};
use std::sync::Mutex;

type Handle = *mut c_void;
type Bool = i32;

const WM_APP: u32 = 0x8000;
const TRAY_CALLBACK_MSG: u32 = WM_APP + 1;
const WM_LBUTTONUP: u32 = 0x0202;
const WM_LBUTTONDBLCLK: u32 = 0x0203;
const WM_RBUTTONUP: u32 = 0x0205;

const NIM_ADD: u32 = 0;
const NIM_MODIFY: u32 = 1;
const NIM_DELETE: u32 = 2;
const NIF_MESSAGE: u32 = 0x01;
const NIF_ICON: u32 = 0x02;
const NIF_TIP: u32 = 0x04;
const NIF_STATE: u32 = 0x08;
const NIF_INFO: u32 = 0x10;
const NIS_HIDDEN: u32 = 0x01;
const NIIF_INFO: u32 = 0x01;
const NIIF_ERROR: u32 = 0x03;
const NIIF_USER: u32 = 0x04;

static HWND: AtomicUsize = AtomicUsize::new(0);
static CALLBACK: AtomicUsize = AtomicUsize::new(0);
static ICON_IDS: Mutex<Vec<i32>> = Mutex::new(Vec::new());

#[repr(C)]
struct WndClassW {
    style: u32,
    wnd_proc: usize,
    cls_extra: i32,
    wnd_extra: i32,
    instance: usize,
    icon: usize,
    cursor: usize,
    background: usize,
    menu_name: *const u16,
    class_name: *const u16,
}

#[repr(C)]
struct NotifyIconDataW {
    cb_size: u32,
    hwnd: usize,
    uid: u32,
    uflags: u32,
    callback_message: u32,
    hicon: usize,
    sz_tip: [u16; 128],
    dw_state: u32,
    dw_state_mask: u32,
    sz_info: [u16; 256],
    u_version: u32,
    sz_info_title: [u16; 64],
    dw_info_flags: u32,
    guid_item: [u8; 16],
    h_balloon_icon: usize,
}

#[link(name = "kernel32")]
extern "system" {
    fn GetModuleHandleW(name: *const u16) -> Handle;
}

#[link(name = "user32")]
extern "system" {
    fn RegisterClassW(wc: *const WndClassW) -> u16;
    fn CreateWindowExW(
        ex_style: u32,
        class_name: *const u16,
        window_name: *const u16,
        style: u32,
        x: i32,
        y: i32,
        w: i32,
        h: i32,
        parent: Handle,
        menu: Handle,
        instance: Handle,
        param: *mut c_void,
    ) -> Handle;
    fn DefWindowProcW(hwnd: Handle, msg: u32, wparam: usize, lparam: isize) -> isize;
    fn LoadIconW(instance: Handle, icon: *const u16) -> Handle;
    fn IsWindow(hwnd: Handle) -> Bool;
}

#[link(name = "shell32")]
extern "system" {
    fn Shell_NotifyIconW(message: u32, data: *const NotifyIconDataW) -> Bool;
    fn ExtractIconW(instance: Handle, exe: *const u16, index: u32) -> Handle;
}

extern "system" fn tray_wnd_proc(hwnd: Handle, msg: u32, wparam: usize, lparam: isize) -> isize {
    if msg == TRAY_CALLBACK_MSG {
        let id = wparam as i32;
        let lo = (lparam as u32) & 0xFFFF;
        let evt = match lo {
            WM_LBUTTONUP => 1,
            WM_LBUTTONDBLCLK => 1,
            WM_RBUTTONUP => 2,
            _ => 0,
        };
        if evt != 0 {
            let cb = CALLBACK.load(Ordering::SeqCst);
            if cb != 0 {
                let f: extern "C" fn(i32, i32) = unsafe { std::mem::transmute(cb) };
                f(id, evt);
            }
        }
        return 0;
    }
    unsafe { DefWindowProcW(hwnd, msg, wparam, lparam) }
}

unsafe fn ensure_window() -> Option<usize> {
    let existing = HWND.load(Ordering::SeqCst);
    if existing != 0 && IsWindow(existing as Handle) != 0 {
        return Some(existing);
    }
    let hinst = GetModuleHandleW(ptr::null());
    let class = to_wide("YingLongTrayWindow");
    let wc = WndClassW {
        style: 0,
        wnd_proc: { let p: extern "system" fn(Handle, u32, usize, isize) -> isize = tray_wnd_proc; p as usize },
        cls_extra: 0,
        wnd_extra: 0,
        instance: hinst as usize,
        icon: 0,
        cursor: 0,
        background: 0,
        menu_name: ptr::null(),
        class_name: class.as_ptr(),
    };
    RegisterClassW(&wc);
    let title = to_wide("YingLongTray");
    let hwnd = CreateWindowExW(
        0,
        class.as_ptr(),
        title.as_ptr(),
        0,
        0,
        0,
        0,
        0,
        ptr::null_mut(),
        ptr::null_mut(),
        hinst,
        ptr::null_mut(),
    );
    if hwnd.is_null() {
        return None;
    }
    HWND.store(hwnd as usize, Ordering::SeqCst);
    Some(hwnd as usize)
}

unsafe fn load_tray_icon(icon_path: *const u16) -> Handle {
    if !icon_path.is_null() {
        let mut len = 0usize;
        while *icon_path.add(len) != 0 {
            len += 1;
        }
        if len > 0 {
            let hinst = GetModuleHandleW(ptr::null());
            let hicon = ExtractIconW(hinst, icon_path, 0);
            if !hicon.is_null() && hicon != (1usize as Handle) {
                return hicon;
            }
        }
    }
    LoadIconW(ptr::null_mut(), 32512usize as *const u16)
}

fn copy_wide(dst: &mut [u16], src: *const u16) {
    for v in dst.iter_mut() {
        *v = 0;
    }
    if src.is_null() {
        return;
    }
    unsafe {
        let max = dst.len().saturating_sub(1);
        let mut i = 0usize;
        while i < max {
            let c = *src.add(i);
            if c == 0 {
                break;
            }
            dst[i] = c;
            i += 1;
        }
    }
}

unsafe fn base_data(hwnd: usize, id: i32) -> NotifyIconDataW {
    NotifyIconDataW {
        cb_size: std::mem::size_of::<NotifyIconDataW>() as u32,
        hwnd,
        uid: id as u32,
        uflags: 0,
        callback_message: TRAY_CALLBACK_MSG,
        hicon: 0,
        sz_tip: [0u16; 128],
        dw_state: 0,
        dw_state_mask: 0,
        sz_info: [0u16; 256],
        u_version: 0,
        sz_info_title: [0u16; 64],
        dw_info_flags: 0,
        guid_item: [0u8; 16],
        h_balloon_icon: 0,
    }
}

fn add_icon_impl(id: i32, tip_ptr: *const u16, icon_path: *const u16, hidden: bool) -> i32 {
    unsafe {
        let exists = ICON_IDS.lock().map(|v| v.contains(&id)).unwrap_or(false);
        if exists {
            set_message("托盘图标已存在");
            return Status::Error as i32;
        }
        let hwnd = match ensure_window() {
            Some(h) => h,
            None => {
                set_message("创建托盘消息窗口失败");
                return Status::Error as i32;
            }
        };
        let mut data = base_data(hwnd, id);
        data.uflags = NIF_MESSAGE | NIF_ICON | NIF_TIP;
        if hidden {
            data.uflags |= NIF_STATE;
            data.dw_state = NIS_HIDDEN;
            data.dw_state_mask = NIS_HIDDEN;
        }
        data.hicon = load_tray_icon(icon_path) as usize;
        copy_wide(&mut data.sz_tip, tip_ptr);
        if Shell_NotifyIconW(NIM_ADD, &data) == 0 {
            set_message("添加托盘图标失败");
            return Status::Error as i32;
        }
        if let Ok(mut v) = ICON_IDS.lock() {
            v.push(id);
        }
        set_message("托盘图标已添加");
        Status::Ok as i32
    }
}

pub fn tray_add_icon(id: i32, tip_ptr: *const u16) -> i32 {
    add_icon_impl(id, tip_ptr, ptr::null(), false)
}

pub fn tray_add_icon_ex(id: i32, tip_ptr: *const u16, icon_path: *const u16) -> i32 {
    add_icon_impl(id, tip_ptr, icon_path, false)
}

pub fn tray_add_icon_hidden(id: i32, tip_ptr: *const u16, icon_path: *const u16) -> i32 {
    add_icon_impl(id, tip_ptr, icon_path, true)
}

pub fn tray_remove_icon(id: i32) -> i32 {
    unsafe {
        let present = ICON_IDS.lock().map(|v| v.contains(&id)).unwrap_or(false);
        if !present {
            set_message("托盘图标不存在");
            return Status::Error as i32;
        }
        let hwnd = HWND.load(Ordering::SeqCst);
        let data = base_data(hwnd, id);
        let ok = Shell_NotifyIconW(NIM_DELETE, &data) != 0;
        if let Ok(mut v) = ICON_IDS.lock() {
            v.retain(|&x| x != id);
        }
        if ok {
            set_message("托盘图标已移除");
            Status::Ok as i32
        } else {
            set_message("托盘图标不存在");
            Status::Error as i32
        }
    }
}

pub fn tray_remove_all() -> i32 {
    unsafe {
        let ids: Vec<i32> = ICON_IDS.lock().map(|v| v.clone()).unwrap_or_default();
        let hwnd = HWND.load(Ordering::SeqCst);
        for id in &ids {
            let data = base_data(hwnd, *id);
            Shell_NotifyIconW(NIM_DELETE, &data);
        }
        if let Ok(mut v) = ICON_IDS.lock() {
            v.clear();
        }
        set_message("托盘图标已全部移除");
        Status::Ok as i32
    }
}

pub fn tray_set_callback(cb: *mut c_void) -> i32 {
    CALLBACK.store(cb as usize, Ordering::SeqCst);
    set_message("托盘回调已更新");
    Status::Ok as i32
}

pub fn tray_set_tip(id: i32, tip_ptr: *const u16) -> i32 {
    unsafe {
        let present = ICON_IDS.lock().map(|v| v.contains(&id)).unwrap_or(false);
        if !present {
            set_message("托盘图标不存在");
            return Status::Error as i32;
        }
        let hwnd = HWND.load(Ordering::SeqCst);
        let mut data = base_data(hwnd, id);
        data.uflags = NIF_TIP;
        copy_wide(&mut data.sz_tip, tip_ptr);
        if Shell_NotifyIconW(NIM_MODIFY, &data) == 0 {
            set_message("托盘图标不存在");
            return Status::Error as i32;
        }
        set_message("提示文字已更新");
        Status::Ok as i32
    }
}

pub fn tray_notify(
    id: i32,
    title_ptr: *const u16,
    text_ptr: *const u16,
    kind: i32,
    action_icon_path: *const u16,
) -> i32 {
    unsafe {
        let present = ICON_IDS.lock().map(|v| v.contains(&id)).unwrap_or(false);
        if !present {
            set_message("托盘图标不存在");
            return Status::Error as i32;
        }
        let hwnd = HWND.load(Ordering::SeqCst);
        let mut data = base_data(hwnd, id);
        data.uflags = NIF_INFO;
        copy_wide(&mut data.sz_info, text_ptr);
        copy_wide(&mut data.sz_info_title, title_ptr);
        data.dw_info_flags = if kind == 2 { NIIF_ERROR } else { NIIF_INFO };
        if !action_icon_path.is_null() {
            let mut len = 0usize;
            while *action_icon_path.add(len) != 0 {
                len += 1;
            }
            if len > 0 {
                let hinst = GetModuleHandleW(ptr::null());
                let hicon = ExtractIconW(hinst, action_icon_path, 0);
                if !hicon.is_null() && hicon != (1usize as Handle) {
                    data.h_balloon_icon = hicon as usize;
                    data.dw_info_flags |= NIIF_USER;
                }
            }
        }
        if Shell_NotifyIconW(NIM_MODIFY, &data) == 0 {
            set_message("弹出托盘通知失败");
            return Status::Error as i32;
        }
        set_message("托盘通知已弹出");
        Status::Ok as i32
    }
}