//! 返回码、最近一条文案（UTF-16）、最近一份 JSON（UTF-8）缓冲。
//! 缓冲归内核所有：指针在下一次同类调用之前有效，调用方只读。

use std::cell::RefCell;
use std::sync::Mutex;

#[repr(i32)]
#[derive(Clone, Copy, PartialEq, Eq, Debug)]
pub enum Status {
    Ok = 0,
    Error = 1,
    ElevationRequired = 2,
    Unsupported = 3,
    InvalidArgument = 4,
}

thread_local! {
    static LAST_MESSAGE: RefCell<Vec<u16>> = RefCell::new(vec![0u16]);
}

/// 写入最近一条文案（UTF-16，内核内重新编码）。
pub fn set_message(text: &str) {
    let wide: Vec<u16> = text.encode_utf16().chain(std::iter::once(0u16)).collect();
    LAST_MESSAGE.with(|cell| *cell.borrow_mut() = wide);
}

/// 取当前线程最近一条文案的 UTF-16 指针。
pub fn last_message_ptr() -> *const u16 {
    LAST_MESSAGE.with(|cell| cell.borrow().as_ptr())
}

/// 取当前线程最近一条文案的字符串副本（供组合多个步骤的内核函数使用）。
pub fn last_message_string() -> String {
    let wide = LAST_MESSAGE.with(|cell| cell.borrow().clone());
    let end = wide.iter().position(|&c| c == 0).unwrap_or(wide.len());
    String::from_utf16_lossy(&wide[..end])
}

static EMPTY_JSON: &[u8] = b"[]\0";

/// 一份内核持有的 UTF-8 JSON 缓冲；每个导出各用一个，互不覆盖。
pub struct JsonSlot {
    buf: Mutex<Vec<u8>>,
}

impl JsonSlot {
    pub const fn new() -> Self {
        JsonSlot { buf: Mutex::new(Vec::new()) }
    }

    pub fn set(&self, json: &str) -> *const u8 {
        let mut v = Vec::with_capacity(json.len() + 1);
        v.extend_from_slice(json.as_bytes());
        v.push(0);
        let mut guard = self.buf.lock().unwrap_or_else(|e| e.into_inner());
        *guard = v;
        guard.as_ptr()
    }

    pub fn ptr(&self) -> *const u8 {
        let guard = self.buf.lock().unwrap_or_else(|e| e.into_inner());
        if guard.is_empty() {
            EMPTY_JSON.as_ptr()
        } else {
            guard.as_ptr()
        }
    }
}

static JSON_BUF: JsonSlot = JsonSlot::new();

/// 写入默认 JSON 槽（电源方案用），返回指针。
pub fn set_json(json: &str) -> *const u8 {
    JSON_BUF.set(json)
}

/// 取默认 JSON 槽的指针；还没写过时返回 "[]"。
pub fn current_json_ptr() -> *const u8 {
    JSON_BUF.ptr()
}

/// 一份内核持有的 UTF-16 文本缓冲（hosts 等），指针在下一次写入前有效。
pub struct WideSlot {
    buf: Mutex<Vec<u16>>,
}

impl WideSlot {
    pub const fn new() -> Self {
        WideSlot { buf: Mutex::new(Vec::new()) }
    }

    pub fn set(&self, text: &str) {
        let wide: Vec<u16> = text.encode_utf16().chain(std::iter::once(0u16)).collect();
        let mut guard = self.buf.lock().unwrap_or_else(|e| e.into_inner());
        *guard = wide;
    }

    pub fn ptr(&self) -> *const u16 {
        let mut guard = self.buf.lock().unwrap_or_else(|e| e.into_inner());
        if guard.is_empty() {
            guard.push(0);
        }
        guard.as_ptr()
    }
}