//! 通用小工具：宽字符串、JSON 转义、系统错误文本。

use std::ffi::c_void;

/// UTF-8 &str -> 以 0 结尾的 UTF-16。
pub fn to_wide(s: &str) -> Vec<u16> {
    s.encode_utf16().chain(std::iter::once(0u16)).collect()
}

/// 读内核持有的宽字符串指针（以 0 结尾）；空指针返回 None。
pub unsafe fn from_wide_ptr(p: *const u16) -> Option<String> {
    if p.is_null() {
        return None;
    }
    let mut len = 0usize;
    while *p.add(len) != 0 {
        len += 1;
    }
    Some(String::from_utf16_lossy(std::slice::from_raw_parts(p, len)))
}

/// JSON 字符串转义（不含两侧引号）。
pub fn json_escape(s: &str) -> String {
    let mut out = String::with_capacity(s.len() + 8);
    for ch in s.chars() {
        match ch {
            '"' => out.push_str("\\\""),
            '\\' => out.push_str("\\\\"),
            '\n' => out.push_str("\\n"),
            '\r' => out.push_str("\\r"),
            '\t' => out.push_str("\\t"),
            c if (c as u32) < 0x20 => out.push_str(&format!("\\u{:04x}", c as u32)),
            c => out.push(c),
        }
    }
    out
}

#[link(name = "kernel32")]
extern "system" {
    fn FormatMessageW(
        flags: u32,
        source: *const c_void,
        message_id: u32,
        language_id: u32,
        buffer: *mut *mut u16,
        size: u32,
        arguments: *const *const u16,
    ) -> u32;
    fn LocalFree(mem: *mut c_void) -> *mut c_void;
}

const FORMAT_MESSAGE_ALLOCATE_BUFFER: u32 = 0x0000_0100;
const FORMAT_MESSAGE_IGNORE_INSERTS: u32 = 0x0000_0200;
const FORMAT_MESSAGE_FROM_SYSTEM: u32 = 0x0000_1000;

/// 系统错误码对应的说明文本（去掉尾部空白）；查不到时返回 "未知错误"。
pub fn format_win_error(code: u32) -> String {
    unsafe {
        let mut buf: *mut u16 = std::ptr::null_mut();
        let n = FormatMessageW(
            FORMAT_MESSAGE_ALLOCATE_BUFFER | FORMAT_MESSAGE_FROM_SYSTEM | FORMAT_MESSAGE_IGNORE_INSERTS,
            std::ptr::null(),
            code,
            0,
            &mut buf,
            0,
            std::ptr::null(),
        );
        if n == 0 || buf.is_null() {
            return "未知错误".to_string();
        }
        let mut len = 0usize;
        while *buf.add(len) != 0 {
            len += 1;
        }
        let text = String::from_utf16_lossy(std::slice::from_raw_parts(buf, len));
        LocalFree(buf as *mut c_void);
        text.trim().to_string()
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn escape_basic() {
        assert_eq!(json_escape("a\"b\\c\n"), "a\\\"b\\\\c\\n");
    }

    #[test]
    fn wide_roundtrip() {
        let w = to_wide("平衡");
        let s = unsafe { from_wide_ptr(w.as_ptr()) }.unwrap();
        assert_eq!(s, "平衡");
    }
}