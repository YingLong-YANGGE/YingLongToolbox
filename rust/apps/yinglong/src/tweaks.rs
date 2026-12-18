//! 块⑤ 开关（12 项）：常用设置 6 + 隐私与推荐 6。
//! on = 这个开关描述的「改动」处于生效状态（例如“关掉开始菜单的推荐”：注册表里推荐项=0 → on=true）。

use crate::status::{set_message, JsonSlot, Status};
use crate::util::to_wide;
use std::ffi::c_void;

type Hkey = *mut c_void;
const HKEY_CURRENT_USER: Hkey = 0x8000_0001usize as Hkey;
const KEY_QUERY_VALUE: u32 = 0x0001;
const KEY_SET_VALUE: u32 = 0x0002;
const REG_SZ: u32 = 1;
const REG_DWORD: u32 = 4;
const ERROR_FILE_NOT_FOUND: i32 = 2;

static TWEAKS_JSON: JsonSlot = JsonSlot::new();

#[link(name = "advapi32")]
extern "system" {
    fn RegCreateKeyExW(
        hkey: Hkey,
        subkey: *const u16,
        reserved: u32,
        class: *const u16,
        options: u32,
        sam: u32,
        sa: *mut c_void,
        result: *mut Hkey,
        disposition: *mut u32,
    ) -> i32;
    fn RegOpenKeyExW(hkey: Hkey, subkey: *const u16, options: u32, sam: u32, result: *mut Hkey) -> i32;
    fn RegQueryValueExW(
        hkey: Hkey,
        name: *const u16,
        reserved: *mut u32,
        ty: *mut u32,
        data: *mut u8,
        size: *mut u32,
    ) -> i32;
    fn RegSetValueExW(hkey: Hkey, name: *const u16, reserved: u32, ty: u32, data: *const u8, size: u32) -> i32;
    fn RegDeleteTreeW(hkey: Hkey, subkey: *const u16) -> i32;
    fn RegCloseKey(hkey: Hkey) -> i32;
}

unsafe fn read_dword(key: &str, name: &str) -> Option<u32> {
    let mut h: Hkey = std::ptr::null_mut();
    let k = to_wide(key);
    if RegOpenKeyExW(HKEY_CURRENT_USER, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) != 0 {
        return None;
    }
    let n = to_wide(name);
    let mut ty: u32 = 0;
    let mut data: u32 = 0;
    let mut size: u32 = 4;
    let rc = RegQueryValueExW(h, n.as_ptr(), std::ptr::null_mut(), &mut ty, &mut data as *mut u32 as *mut u8, &mut size);
    RegCloseKey(h);
    if rc == 0 && (ty == REG_DWORD || ty == 0) && size >= 4 {
        Some(data)
    } else {
        None
    }
}

unsafe fn write_dword(key: &str, name: &str, value: u32) -> bool {
    let mut h: Hkey = std::ptr::null_mut();
    let k = to_wide(key);
    let rc = RegCreateKeyExW(
        HKEY_CURRENT_USER,
        k.as_ptr(),
        0,
        std::ptr::null(),
        0,
        KEY_SET_VALUE | KEY_QUERY_VALUE,
        std::ptr::null_mut(),
        &mut h,
        std::ptr::null_mut(),
    );
    if rc != 0 {
        return false;
    }
    let n = to_wide(name);
    let bytes = value.to_le_bytes();
    let rc2 = RegSetValueExW(h, n.as_ptr(), 0, REG_DWORD, bytes.as_ptr(), 4);
    RegCloseKey(h);
    rc2 == 0
}

// Win11 26H2（build 26300.10253）2026-11 更新后，经典右键菜单要同时写两个 CLSID 键才生效。
const CLASSIC_MENU_CLSIDS: [&str; 2] = [
    "Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}",
    "Software\\Classes\\CLSID\\{51668040-5e31-4023-bbe3-149163bd80f1}",
];

unsafe fn classic_menu_key_open(clsids: &[&str; 2]) -> bool {
    for clsid in clsids {
        let mut h: Hkey = std::ptr::null_mut();
        let k = to_wide(&format!("{}\\InprocServer32", clsid));
        if RegOpenKeyExW(HKEY_CURRENT_USER, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) != 0 {
            return false;
        }
        RegCloseKey(h);
    }
    true
}

unsafe fn classic_menu_on() -> bool {
    // 读数：两个键任一存在就算开着（兼容旧版只写第一个键的状态）。
    for clsid in CLASSIC_MENU_CLSIDS {
        let mut h: Hkey = std::ptr::null_mut();
        let k = to_wide(&format!("{}\\InprocServer32", clsid));
        if RegOpenKeyExW(HKEY_CURRENT_USER, k.as_ptr(), 0, KEY_QUERY_VALUE, &mut h) == 0 {
            RegCloseKey(h);
            return true;
        }
    }
    false
}

unsafe fn set_classic_menu(on: bool) -> bool {
    if on {
        let empty: [u16; 1] = [0];
        for clsid in CLASSIC_MENU_CLSIDS {
            let mut h: Hkey = std::ptr::null_mut();
            let k = to_wide(&format!("{}\\InprocServer32", clsid));
            let rc = RegCreateKeyExW(
                HKEY_CURRENT_USER,
                k.as_ptr(),
                0,
                std::ptr::null(),
                0,
                KEY_SET_VALUE | KEY_QUERY_VALUE,
                std::ptr::null_mut(),
                &mut h,
                std::ptr::null_mut(),
            );
            if rc != 0 {
                return false;
            }
            let rc2 = RegSetValueExW(h, empty.as_ptr(), 0, REG_SZ, empty.as_ptr() as *const u8, 2);
            RegCloseKey(h);
            if rc2 != 0 {
                return false;
            }
        }
        classic_menu_key_open(&CLASSIC_MENU_CLSIDS)
    } else {
        for clsid in CLASSIC_MENU_CLSIDS {
            let k = to_wide(clsid);
            let rc = RegDeleteTreeW(HKEY_CURRENT_USER, k.as_ptr());
            if rc != 0 && rc != ERROR_FILE_NOT_FOUND {
                return false;
            }
        }
        !classic_menu_on()
    }
}

#[derive(Clone, Copy)]
enum Kind {
    Dword {
        key: &'static str,
        name: &'static str,
        on_val: u32,
        off_val: u32,
        default_val: u32,
    },
    ClassicMenu,
}

struct TweakDef {
    id: &'static str,
    group: &'static str,
    explorer: bool,
    kind: Kind,
}

const ADV: &str = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced";
const CDM: &str = "Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager";
const SEARCH: &str = "Software\\Microsoft\\Windows\\CurrentVersion\\Search";

const TWEAKS: [TweakDef; 12] = [
    TweakDef { id: "show-ext", group: "common", explorer: true, kind: Kind::Dword { key: ADV, name: "HideFileExt", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "show-hidden", group: "common", explorer: true, kind: Kind::Dword { key: ADV, name: "Hidden", on_val: 1, off_val: 2, default_val: 2 } },
    TweakDef { id: "taskbar-left", group: "common", explorer: true, kind: Kind::Dword { key: ADV, name: "TaskbarAl", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "win10-menu", group: "common", explorer: true, kind: Kind::ClassicMenu },
    TweakDef { id: "track-docs", group: "common", explorer: false, kind: Kind::Dword { key: ADV, name: "Start_TrackDocs", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "search-web", group: "common", explorer: true, kind: Kind::Dword { key: SEARCH, name: "BingSearchEnabled", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "start-suggest", group: "privacy", explorer: true, kind: Kind::Dword { key: CDM, name: "SubscribedContent-338388Enabled", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "start-subscribed", group: "privacy", explorer: false, kind: Kind::Dword { key: CDM, name: "SubscribedContent-338389Enabled", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "settings-suggest", group: "privacy", explorer: false, kind: Kind::Dword { key: CDM, name: "SubscribedContent-338393Enabled", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "welcome-experience", group: "privacy", explorer: false, kind: Kind::Dword { key: CDM, name: "SubscribedContent-310093Enabled", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "lock-ads", group: "privacy", explorer: false, kind: Kind::Dword { key: CDM, name: "RotatingLockScreenOverlayEnabled", on_val: 0, off_val: 1, default_val: 1 } },
    TweakDef { id: "explorer-sync-ads", group: "privacy", explorer: true, kind: Kind::Dword { key: ADV, name: "ShowSyncProviderNotifications", on_val: 0, off_val: 1, default_val: 1 } },
];

unsafe fn tweak_is_on(t: &TweakDef) -> bool {
    match t.kind {
        Kind::Dword { key, name, on_val, default_val, .. } => {
            let cur = read_dword(key, name).unwrap_or(default_val);
            cur == on_val
        }
        Kind::ClassicMenu => classic_menu_on(),
    }
}

pub fn list_tweaks() -> i32 {
    unsafe {
        let mut json = String::from("[");
        for (i, t) in TWEAKS.iter().enumerate() {
            if i > 0 {
                json.push(',');
            }
            json.push_str(&format!(
                "{{\"id\":\"{}\",\"group\":\"{}\",\"on\":{},\"explorer\":{}}}",
                t.id,
                t.group,
                if tweak_is_on(t) { "true" } else { "false" },
                if t.explorer { "true" } else { "false" }
            ));
        }
        json.push(']');
        TWEAKS_JSON.set(&json);
    }
    set_message("操作已完成");
    Status::Ok as i32
}

pub fn get_tweaks_json() -> *const u8 {
    TWEAKS_JSON.ptr()
}

pub fn set_tweak(id_ptr: *const u8, enabled: i32) -> i32 {
    if id_ptr.is_null() {
        set_message("不认识的开关");
        return Status::InvalidArgument as i32;
    }
    let id = unsafe { std::ffi::CStr::from_ptr(id_ptr as *const i8).to_string_lossy().into_owned() };
    let def = match TWEAKS.iter().find(|t| t.id == id.trim()) {
        Some(d) => d,
        None => {
            set_message("不认识的开关");
            return Status::InvalidArgument as i32;
        }
    };
    let on = enabled != 0;
    unsafe {
        match def.kind {
            Kind::ClassicMenu => {
                if !set_classic_menu(on) {
                    set_message("写不进注册表");
                    return Status::Error as i32;
                }
                if on {
                    set_message("已换回 Win10 右键菜单");
                } else {
                    set_message("已换回 Win11 右键菜单");
                }
            }
            Kind::Dword { key, name, on_val, off_val, .. } => {
                let val = if on { on_val } else { off_val };
                if !write_dword(key, name, val) || read_dword(key, name) != Some(val) {
                    set_message("写不进注册表");
                    return Status::Error as i32;
                }
                set_message(if on { "已打开" } else { "已关闭" });
            }
        }
    }
    Status::Ok as i32
}