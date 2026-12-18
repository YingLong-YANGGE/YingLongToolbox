//! 块⑧a 计划任务：COM ITaskService 枚举 / 启停 / 立即运行。
//! JSON: [{"path","name","folder","trigger","author","last","next","result","state","enabled"}]

use crate::status::{set_message, JsonSlot, Status};
use crate::util::json_escape;
use std::ffi::c_void;
use std::ptr;

static TASKS_JSON: JsonSlot = JsonSlot::new();

const CLSID_TASK_SCHEDULER: [u8; 16] = [
    0x9f, 0x36, 0x87, 0x0f, 0xe5, 0xa4, 0xfc, 0x4c, 0xbd, 0x3e, 0x73, 0xe6, 0x15, 0x45, 0x72, 0xdd,
];
const IID_ITASK_SERVICE: [u8; 16] = [
    0xc7, 0xa4, 0xab, 0x2f, 0xa9, 0x4d, 0x13, 0x40, 0x96, 0x97, 0x20, 0xcc, 0x3f, 0xd4, 0x0f, 0x85,
];
const CLSCTX_ALL: u32 = 0x17;
const COINIT_MULTITHREADED: u32 = 0x0;
const RPC_E_CHANGED_MODE: i32 = 0x8001_0106u32 as i32;

#[link(name = "ole32")]
extern "system" {
    fn CoInitializeEx(reserved: *mut c_void, coinit: u32) -> i32;
    fn CoUninitialize();
    fn CoCreateInstance(rclsid: *const u8, outer: *mut c_void, ctx: u32, riid: *const u8, out: *mut *mut c_void) -> i32;
}

#[link(name = "oleaut32")]
extern "system" {
    fn SysAllocStringLen(src: *const u16, len: u32) -> *mut u16;
    fn SysFreeString(bstr: *mut u16);
}

#[link(name = "shlwapi")]
extern "system" {
    fn SHLoadIndirectString(src: *const u16, out: *mut u16, cch: u32, reserved: *mut c_void) -> i32;
}

/// 把任务作者里的资源引用（如 $(@%SystemRoot%\...\xxx.dll,-100)）解析成显示文字；解析不了就保留原文。
fn resolve_author(raw: &str) -> String {
    if raw.is_empty() || !raw.starts_with("$(") || !raw.ends_with(')') || raw.len() < 4 {
        return raw.to_string();
    }
    let inner = &raw[2..raw.len() - 1];
    if !inner.starts_with('@') {
        return raw.to_string();
    }
    let w: Vec<u16> = inner.encode_utf16().chain(std::iter::once(0)).collect();
    let mut out = vec![0u16; 512];
    unsafe {
        let hr = SHLoadIndirectString(w.as_ptr(), out.as_mut_ptr(), 512, ptr::null_mut());
        if hr >= 0 {
            if let Some(len) = out.iter().position(|&c| c == 0) {
                if len > 0 {
                    return String::from_utf16_lossy(&out[..len]);
                }
            }
        }
    }
    raw.to_string()
}

/// 按虚表槽位取函数指针（所有任务计划接口都是 IDispatch 双接口，前 7 槽固定）。
unsafe fn vfn<T: Copy>(obj: *mut c_void, slot: usize) -> T {
    let vt = *(obj as *mut *mut usize);
    let p = *vt.add(slot);
    std::mem::transmute_copy(&p)
}

unsafe fn release(obj: *mut c_void) {
    if !obj.is_null() {
        let f: extern "system" fn(*mut c_void) -> u32 = vfn(obj, 2);
        f(obj);
    }
}

fn make_bstr(s: &str) -> *mut u16 {
    let w: Vec<u16> = s.encode_utf16().collect();
    unsafe {
        if w.is_empty() {
            let empty = [0u16; 1];
            SysAllocStringLen(empty.as_ptr(), 0)
        } else {
            SysAllocStringLen(w.as_ptr(), w.len() as u32)
        }
    }
}

unsafe fn bstr_to_string(b: *mut u16) -> String {
    if b.is_null() {
        return String::new();
    }
    let bytes = *((b as *const u8).sub(4) as *const u32);
    let len = (bytes / 2) as usize;
    let s = String::from_utf16_lossy(std::slice::from_raw_parts(b, len));
    SysFreeString(b);
    s
}

unsafe fn get_bstr(obj: *mut c_void, slot: usize) -> String {
    let f: extern "system" fn(*mut c_void, *mut *mut u16) -> i32 = vfn(obj, slot);
    let mut out: *mut u16 = ptr::null_mut();
    let hr = f(obj, &mut out);
    if hr < 0 {
        return String::new();
    }
    bstr_to_string(out)
}

struct ComGuard {
    need_uninit: bool,
}

impl ComGuard {
    fn init() -> Result<Self, &'static str> {
        unsafe {
            let hr = CoInitializeEx(ptr::null_mut(), COINIT_MULTITHREADED);
            if hr < 0 {
                if hr == RPC_E_CHANGED_MODE {
                    return Ok(ComGuard { need_uninit: false });
                }
                return Err("初始化任务计划服务失败");
            }
            Ok(ComGuard { need_uninit: true })
        }
    }
}

impl Drop for ComGuard {
    fn drop(&mut self) {
        if self.need_uninit {
            unsafe { CoUninitialize() };
        }
    }
}

unsafe fn connect_service() -> Result<*mut c_void, &'static str> {
    let mut svc: *mut c_void = ptr::null_mut();
    let hr = CoCreateInstance(
        CLSID_TASK_SCHEDULER.as_ptr(),
        ptr::null_mut(),
        CLSCTX_ALL,
        IID_ITASK_SERVICE.as_ptr(),
        &mut svc,
    );
    if hr < 0 || svc.is_null() {
        return Err("初始化任务计划服务失败");
    }
    let connect: extern "system" fn(*mut c_void, *const u8, *const u8, *const u8, *const u8) -> i32 = vfn(svc, 10);
    let v = [0u8; 32];
    let hr2 = connect(svc, v.as_ptr(), v.as_ptr(), v.as_ptr(), v.as_ptr());
    if hr2 < 0 {
        release(svc);
        return Err("连接任务计划服务失败");
    }
    Ok(svc)
}

unsafe fn get_root_folder(svc: *mut c_void) -> Result<*mut c_void, &'static str> {
    let get_folder: extern "system" fn(*mut c_void, *const u16, *mut *mut c_void) -> i32 = vfn(svc, 7);
    let b = make_bstr("\\");
    let mut folder: *mut c_void = ptr::null_mut();
    let hr = get_folder(svc, b, &mut folder);
    SysFreeString(b);
    if hr < 0 || folder.is_null() {
        return Err("连接任务计划服务失败");
    }
    Ok(folder)
}

/// 按完整路径打开任务（支持子文件夹路径，如 \Microsoft\Windows\...）。
unsafe fn open_task_by_path(svc: *mut c_void, path: &str) -> Result<*mut c_void, i32> {
    let mut parts: Vec<&str> = path.split('\\').filter(|s| !s.is_empty()).collect();
    let task_name = match parts.pop() {
        Some(n) => n,
        None => return Err(0x8007_0002u32 as i32),
    };
    let mut cur = match get_root_folder(svc) {
        Ok(f) => f,
        Err(_) => return Err(0x8007_0002u32 as i32),
    };
    for part in parts {
        let get_folder: extern "system" fn(*mut c_void, *const u16, *mut *mut c_void) -> i32 = vfn(cur, 9);
        let b = make_bstr(part);
        let mut sub: *mut c_void = ptr::null_mut();
        let hr = get_folder(cur, b, &mut sub);
        SysFreeString(b);
        release(cur);
        if hr < 0 || sub.is_null() {
            return Err(if hr < 0 { hr } else { 0x8007_0002u32 as i32 });
        }
        cur = sub;
    }
    let get_task: extern "system" fn(*mut c_void, *const u16, *mut *mut c_void) -> i32 = vfn(cur, 13);
    let b = make_bstr(task_name);
    let mut task: *mut c_void = ptr::null_mut();
    let hr = get_task(cur, b, &mut task);
    SysFreeString(b);
    release(cur);
    if hr < 0 || task.is_null() {
        return Err(if hr < 0 { hr } else { 0x8007_0002u32 as i32 });
    }
    Ok(task)
}

fn variant_index(i: i32) -> [u8; 32] {
    let mut v = [0u8; 32];
    v[0..2].copy_from_slice(&3u16.to_le_bytes()); // VT_I4
    v[8..12].copy_from_slice(&i.to_le_bytes());
    v
}

fn date_to_string(date: f64) -> String {
    if !(date.is_finite()) || date < 36526.0 || date > 200000.0 {
        return String::new();
    }
    let total_secs = (date * 86400.0).round() as i64;
    let days = total_secs.div_euclid(86400);
    let sec = total_secs.rem_euclid(86400);
    // 1899-12-30 → 1970-01-01 相差 25569 天
    let z = days - 25569;
    let zz = z + 719468;
    let era = if zz >= 0 { zz } else { zz - 146096 } / 146097;
    let doe = zz - era * 146097;
    let yoe = (doe - doe / 1460 + doe / 36524 - doe / 146096) / 365;
    let y = yoe + era * 400;
    let doy = doe - (365 * yoe + yoe / 4 - yoe / 100);
    let mp = (5 * doy + 2) / 153;
    let d = doy - (153 * mp + 2) / 5 + 1;
    let m = if mp < 10 { mp + 3 } else { mp - 9 };
    let year = if m <= 2 { y + 1 } else { y };
    let hh = sec / 3600;
    let mm = (sec % 3600) / 60;
    format!("{:04}-{:02}-{:02} {:02}:{:02}", year, m, d, hh, mm)
}

fn xml_decode(s: &str) -> String {
    let mut out = String::with_capacity(s.len());
    let mut rest = s;
    while let Some(pos) = rest.find('&') {
        out.push_str(&rest[..pos]);
        rest = &rest[pos..];
        if let Some(end) = rest.find(';') {
            let ent = &rest[1..end];
            match ent {
                "amp" => out.push('&'),
                "lt" => out.push('<'),
                "gt" => out.push('>'),
                "quot" => out.push('"'),
                "apos" => out.push('\''),
                _ => {
                    if let Some(hex) = ent.strip_prefix("#x").or_else(|| ent.strip_prefix("#X")) {
                        if let Ok(c) = u32::from_str_radix(hex, 16) {
                            if let Some(ch) = char::from_u32(c) {
                                out.push(ch);
                            }
                        }
                    } else if let Some(dec) = ent.strip_prefix('#') {
                        if let Ok(c) = dec.parse::<u32>() {
                            if let Some(ch) = char::from_u32(c) {
                                out.push(ch);
                            }
                        }
                    } else {
                        out.push('&');
                        out.push_str(ent);
                        out.push(';');
                    }
                }
            }
            rest = &rest[end + 1..];
        } else {
            out.push_str(rest);
            break;
        }
    }
    out.push_str(rest);
    out
}

fn xml_field(xml: &str, tag: &str) -> String {
    let open = format!("<{}>", tag);
    let close = format!("</{}>", tag);
    if let Some(start) = xml.find(&open) {
        let from = start + open.len();
        if let Some(end_rel) = xml[from..].find(&close) {
            return xml_decode(&xml[from..from + end_rel]);
        }
    }
    let open_attr = format!("<{} ", tag);
    let close = format!("</{}>", tag);
    if let Some(start) = xml.find(&open_attr) {
        if let Some(gt) = xml[start..].find('>') {
            let from = start + gt + 1;
            if let Some(end_rel) = xml[from..].find(&close) {
                return xml_decode(&xml[from..from + end_rel]);
            }
        }
    }
    String::new()
}

fn trigger_label(xml: &str) -> String {
    let section = if let Some(start) = xml.find("<Triggers>") {
        let from = start + "<Triggers>".len();
        match xml[from..].find("</Triggers>") {
            Some(end) => &xml[from..from + end],
            None => &xml[from..],
        }
    } else {
        return String::new();
    };
    let mut labels: Vec<&str> = Vec::new();
    let mut i = 0usize;
    while let Some(rel) = section[i..].find('<') {
        let start = i + rel + 1;
        let rest = &section[start..];
        if rest.starts_with('/') {
            i = start;
            continue;
        }
        let end = rest
            .find(|c: char| c.is_whitespace() || c == '>' || c == '/')
            .unwrap_or(rest.len());
        let tag = &rest[..end];
        let label = if tag == "CalendarTrigger" {
            let after = &rest[end..];
            let close_pos = after.find("</CalendarTrigger>").unwrap_or(after.len());
            let inner = &after[..close_pos];
            if inner.contains("<ScheduleByDay") {
                "每天"
            } else if inner.contains("<ScheduleByWeek") {
                "每周"
            } else if inner.contains("<ScheduleByMonthDayOfWeek") {
                "每月某周"
            } else if inner.contains("<ScheduleByMonth") {
                "每月"
            } else {
                "其它"
            }
        } else if tag.ends_with("Trigger") {
            match tag {
                "BootTrigger" => "开机时",
                "LogonTrigger" => "登录时",
                "RegistrationTrigger" => "注册时",
                "TimeTrigger" => "一次",
                "IdleTrigger" => "空闲时",
                "EventTrigger" => "事件触发",
                "SessionStateChangeTrigger" => "会话变化",
                _ => "其它",
            }
        } else {
            ""
        };
        if !label.is_empty() && !labels.contains(&label) {
            labels.push(label);
        }
        i = start + end;
    }
    labels.join("、")
}

unsafe fn collect_folder_tasks(
    folder: *mut c_void,
    out: &mut Vec<String>,
    seen: &mut std::collections::HashSet<String>,
) {
    let get_tasks: extern "system" fn(*mut c_void, i32, *mut *mut c_void) -> i32 = vfn(folder, 14);
    let mut coll: *mut c_void = ptr::null_mut();
    let hrt = get_tasks(folder, 1, &mut coll);
    if hrt >= 0 && !coll.is_null() {
        let get_count: extern "system" fn(*mut c_void, *mut i32) -> i32 = vfn(coll, 7);
        let mut count: i32 = 0;
        let hrc = get_count(coll, &mut count);
        if hrc >= 0 {
            let get_item: extern "system" fn(*mut c_void, *const u8, *mut *mut c_void) -> i32 = vfn(coll, 8);
            for i in 0..count {
                let var = variant_index(i + 1);
                let mut task: *mut c_void = ptr::null_mut();
                let hri = get_item(coll, var.as_ptr(), &mut task);
                if hri < 0 || task.is_null() {
                    continue;
                }
                let path = get_bstr(task, 8);
                if path.is_empty() || seen.contains(&path) {
                    release(task);
                    continue;
                }
                seen.insert(path.clone());
                let name = get_bstr(task, 7);
                let state_f: extern "system" fn(*mut c_void, *mut i32) -> i32 = vfn(task, 9);
                let mut state: i32 = 0;
                state_f(task, &mut state);
                let enabled_f: extern "system" fn(*mut c_void, *mut i16) -> i32 = vfn(task, 10);
                let mut enabled: i16 = 0;
                enabled_f(task, &mut enabled);
                let last_f: extern "system" fn(*mut c_void, *mut f64) -> i32 = vfn(task, 15);
                let mut last: f64 = 0.0;
                last_f(task, &mut last);
                let result_f: extern "system" fn(*mut c_void, *mut i32) -> i32 = vfn(task, 16);
                let mut result: i32 = 0;
                result_f(task, &mut result);
                let next_f: extern "system" fn(*mut c_void, *mut f64) -> i32 = vfn(task, 18);
                let mut next: f64 = 0.0;
                next_f(task, &mut next);
                let xml = get_bstr(task, 20);
                let author = resolve_author(&xml_field(&xml, "Author"));
                let trigger = trigger_label(&xml);
                let folder_path = match path.rfind('\\') {
                    Some(0) => "\\".to_string(),
                    Some(idx) => path[..idx].to_string(),
                    None => "\\".to_string(),
                };
                out.push(format!(
                    "{{\"path\":\"{}\",\"name\":\"{}\",\"folder\":\"{}\",\"trigger\":\"{}\",\"author\":\"{}\",\"last\":\"{}\",\"next\":\"{}\",\"result\":{},\"state\":{},\"enabled\":{}}}",
                    json_escape(&path),
                    json_escape(&name),
                    json_escape(&folder_path),
                    json_escape(&trigger),
                    json_escape(&author),
                    date_to_string(last),
                    date_to_string(next),
                    result,
                    state,
                    if enabled != 0 { "true" } else { "false" }
                ));
                release(task);
            }
        }
        release(coll);
    }
    // 子文件夹：ITaskFolder::GetFolders 槽位 19；ITaskFolderCollection get_Count 7 / get_Item 8
    let get_folders: extern "system" fn(*mut c_void, i32, *mut *mut c_void) -> i32 = vfn(folder, 10);
    let mut fcoll: *mut c_void = ptr::null_mut();
    if get_folders(folder, 1, &mut fcoll) >= 0 && !fcoll.is_null() {
        let get_count: extern "system" fn(*mut c_void, *mut i32) -> i32 = vfn(fcoll, 7);
        let mut count: i32 = 0;
        if get_count(fcoll, &mut count) >= 0 {
            let get_item: extern "system" fn(*mut c_void, *const u8, *mut *mut c_void) -> i32 = vfn(fcoll, 8);
            for i in 0..count {
                let var = variant_index(i + 1);
                let mut sub: *mut c_void = ptr::null_mut();
                if get_item(fcoll, var.as_ptr(), &mut sub) >= 0 && !sub.is_null() {
                    collect_folder_tasks(sub, out, seen);
                    release(sub);
                }
            }
        }
        release(fcoll);
    }
}

fn list_tasks_inner() -> Result<String, &'static str> {
    let _guard = ComGuard::init()?;
    unsafe {
        let svc = connect_service()?;
        let folder = match get_root_folder(svc) {
            Ok(f) => f,
            Err(e) => {
                release(svc);
                return Err(e);
            }
        };
        let mut out: Vec<String> = Vec::new();
        let mut seen = std::collections::HashSet::new();
        collect_folder_tasks(folder, &mut out, &mut seen);
        release(folder);
        release(svc);
        let mut json = String::from("[");
        json.push_str(&out.join(","));
        json.push(']');
        Ok(json)
    }
}

pub fn list_scheduled_tasks() -> i32 {
    match list_tasks_inner() {
        Ok(json) => {
            // 数一下条目数用于文案
            let count = json.matches("\"path\":").count();
            TASKS_JSON.set(&json);
            set_message(&format!("共读取到 {} 个计划任务", count));
            Status::Ok as i32
        }
        Err(e) => {
            TASKS_JSON.set("[]");
            set_message(e);
            Status::Error as i32
        }
    }
}

pub fn get_scheduled_tasks_json() -> *const u8 {
    TASKS_JSON.ptr()
}

/// 供启动项模块复用：按路径改任务启用状态，不改文案。
pub fn set_task_enabled_raw(path: &str, enabled: bool) -> Result<(), (Status, &'static str)> {
    if path.trim().is_empty() {
        return Err((Status::InvalidArgument, "计划任务路径为空"));
    }
    let _guard = ComGuard::init().map_err(|e| (Status::Error, e))?;
    unsafe {
        let svc = connect_service().map_err(|e| (Status::Error, e))?;
        let task = match open_task_by_path(svc, &path) {
            Ok(t) => t,
            Err(hr) => {
                release(svc);
                let code = hr as u32;
                if code == 0x8007_0002 {
                    return Err((Status::Error, "找不到这个计划任务"));
                }
                if code == 0x8007_0005 {
                    return Err((Status::ElevationRequired, "这个计划任务不让改，需要管理员权限；系统任务常常是这样"));
                }
                return Err((Status::Error, "修改计划任务状态失败"));
            }
        };
        release(svc);
        let put_enabled: extern "system" fn(*mut c_void, i16) -> i32 = vfn(task, 11);
        let hr2 = put_enabled(task, if enabled { -1 } else { 0 });
        release(task);
        if hr2 < 0 {
            let code = hr2 as u32;
            if code == 0x8007_0005 {
                return Err((Status::ElevationRequired, "这个计划任务不让改，需要管理员权限；系统任务常常是这样"));
            }
            return Err((Status::Error, "修改计划任务状态失败"));
        }
        Ok(())
    }
}

pub fn set_scheduled_task_enabled(path_ptr: *const u8, enabled: i32) -> i32 {
    if path_ptr.is_null() {
        set_message("计划任务路径为空");
        return Status::InvalidArgument as i32;
    }
    let path = unsafe { std::ffi::CStr::from_ptr(path_ptr as *const i8).to_string_lossy().into_owned() };
    let on = enabled != 0;
    match set_task_enabled_raw(&path, on) {
        Ok(()) => {
            set_message(if on { "已启用这个计划任务" } else { "已禁用这个计划任务，它不会再按计划自己跑" });
            Status::Ok as i32
        }
        Err((status, msg)) => {
            set_message(msg);
            status as i32
        }
    }
}

pub fn run_scheduled_task(path_ptr: *const u8) -> i32 {
    if path_ptr.is_null() {
        set_message("计划任务路径为空");
        return Status::InvalidArgument as i32;
    }
    let path = unsafe { std::ffi::CStr::from_ptr(path_ptr as *const i8).to_string_lossy().into_owned() };
    if path.trim().is_empty() {
        set_message("计划任务路径为空");
        return Status::InvalidArgument as i32;
    }
    let _guard = match ComGuard::init() {
        Ok(g) => g,
        Err(e) => {
            set_message(e);
            return Status::Error as i32;
        }
    };
    unsafe {
        let svc = match connect_service() {
            Ok(s) => s,
            Err(e) => {
                set_message(e);
                return Status::Error as i32;
            }
        };
        let task = match open_task_by_path(svc, &path) {
            Ok(t) => t,
            Err(hr) => {
                release(svc);
                let code = hr as u32;
                if code == 0x8007_0002 {
                    set_message("找不到这个计划任务");
                    return Status::Error as i32;
                }
                set_message("启动计划任务失败");
                return Status::Error as i32;
            }
        };
        release(svc);
        let run_f: extern "system" fn(*mut c_void, *const u8, *mut *mut c_void) -> i32 = vfn(task, 12);
        let var = [0u8; 32];
        let mut running: *mut c_void = ptr::null_mut();
        let hr2 = run_f(task, var.as_ptr(), &mut running);
        if !running.is_null() {
            release(running);
        }
        release(task);
        if hr2 < 0 {
            let code = hr2 as u32;
            if code == 0x8007_0005 {
                set_message("这个计划任务不让运行，需要管理员权限");
                return Status::ElevationRequired as i32;
            }
            set_message("启动计划任务失败");
            return Status::Error as i32;
        }
        set_message("已让这个计划任务立刻跑一次");
        Status::Ok as i32
    }
}
// ───────────────────────── 供启动项模块复用：开机/登录触发的任务 ─────────────────────────

pub struct StartupTask {
    pub path: String,
    pub name: String,
    pub command: String,
    pub enabled: bool,
}

pub fn command_from_xml(xml: &str) -> String {
    let scope = if let Some(pos) = xml.find("<Exec>") {
        let rest = &xml[pos..];
        match rest.find("</Exec>") {
            Some(end) => &rest[..end],
            None => rest,
        }
    } else {
        xml
    };
    let c = xml_field(scope, "Command");
    let args = xml_field(scope, "Arguments");
    if c.is_empty() {
        String::new()
    } else if args.is_empty() {
        c
    } else {
        format!("{} {}", c, args)
    }
}

unsafe fn collect_logon_tasks(folder: *mut c_void, out: &mut Vec<StartupTask>, depth: i32) {
    let get_tasks: extern "system" fn(*mut c_void, i32, *mut *mut c_void) -> i32 = vfn(folder, 14);
    let mut coll: *mut c_void = ptr::null_mut();
    let hrt = get_tasks(folder, 1, &mut coll);
    if hrt >= 0 && !coll.is_null() && depth <= 2 {
        let get_count: extern "system" fn(*mut c_void, *mut i32) -> i32 = vfn(coll, 7);
        let mut count: i32 = 0;
        if get_count(coll, &mut count) >= 0 {
            let get_item: extern "system" fn(*mut c_void, *const u8, *mut *mut c_void) -> i32 = vfn(coll, 8);
            for i in 0..count {
                let var = variant_index(i + 1);
                let mut task: *mut c_void = ptr::null_mut();
                if get_item(coll, var.as_ptr(), &mut task) < 0 || task.is_null() {
                    continue;
                }
                let xml = get_bstr(task, 20);
                if xml.contains("<LogonTrigger") || xml.contains("<BootTrigger") || xml.contains("<RegistrationTrigger") {
                    let path = get_bstr(task, 8);
                    let name = get_bstr(task, 7);
                    let enabled_f: extern "system" fn(*mut c_void, *mut i16) -> i32 = vfn(task, 10);
                    let mut enabled: i16 = 0;
                    enabled_f(task, &mut enabled);
                    let command = command_from_xml(&xml);
                    out.push(StartupTask { path, name, command, enabled: enabled != 0 });
                }
                release(task);
            }
        }
        release(coll);
    }
    let get_folders: extern "system" fn(*mut c_void, i32, *mut *mut c_void) -> i32 = vfn(folder, 10);
    let mut fcoll: *mut c_void = ptr::null_mut();
    if depth < 2 && get_folders(folder, 1, &mut fcoll) >= 0 && !fcoll.is_null() {
        let get_count: extern "system" fn(*mut c_void, *mut i32) -> i32 = vfn(fcoll, 7);
        let mut count: i32 = 0;
        if get_count(fcoll, &mut count) >= 0 {
            let get_item: extern "system" fn(*mut c_void, *const u8, *mut *mut c_void) -> i32 = vfn(fcoll, 8);
            for i in 0..count {
                let var = variant_index(i + 1);
                let mut sub: *mut c_void = ptr::null_mut();
                if get_item(fcoll, var.as_ptr(), &mut sub) >= 0 && !sub.is_null() {
                    collect_logon_tasks(sub, out, depth + 1);
                    release(sub);
                }
            }
        }
        release(fcoll);
    }
}

pub fn list_logon_startup_tasks() -> Result<Vec<StartupTask>, &'static str> {
    let _guard = ComGuard::init()?;
    unsafe {
        let svc = connect_service()?;
        let folder = match get_root_folder(svc) {
            Ok(f) => f,
            Err(e) => {
                release(svc);
                return Err(e);
            }
        };
        let mut out: Vec<StartupTask> = Vec::new();
        collect_logon_tasks(folder, &mut out, 0);
        release(folder);
        release(svc);
        Ok(out)
    }
}
