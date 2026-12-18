//! 基础系统信息：提权状态、固件类型、运行时长、物理内存。
//! 全部直连 kernel32 / advapi32，不依赖第三方 crate。

use std::ffi::c_void;

type Handle = *mut c_void;
type Bool = i32;

#[repr(C)]
struct MemoryStatusEx {
    dw_length: u32,
    dw_memory_load: u32,
    ull_total_phys: u64,
    ull_avail_phys: u64,
    ull_total_page_file: u64,
    ull_avail_page_file: u64,
    ull_total_virtual: u64,
    ull_avail_virtual: u64,
    ull_avail_extended_virtual: u64,
}

#[repr(C)]
struct TokenElevation {
    token_is_elevated: u32,
}

#[link(name = "kernel32")]
extern "system" {
    fn GetCurrentProcess() -> Handle;
    fn GetTickCount64() -> u64;
    fn GetFirmwareType(firmware_type: *mut i32) -> Bool;
    fn GlobalMemoryStatusEx(buffer: *mut MemoryStatusEx) -> Bool;
    fn CloseHandle(handle: Handle) -> Bool;
}

#[link(name = "advapi32")]
extern "system" {
    fn OpenProcessToken(process: Handle, access: u32, token: *mut Handle) -> Bool;
    fn GetTokenInformation(
        token: Handle,
        class: u32,
        info: *mut c_void,
        len: u32,
        returned: *mut u32,
    ) -> Bool;
}

const TOKEN_QUERY: u32 = 0x0008;
const TOKEN_ELEVATION_CLASS: u32 = 20;

pub fn is_elevated() -> bool {
    unsafe {
        let mut token: Handle = std::ptr::null_mut();
        if OpenProcessToken(GetCurrentProcess(), TOKEN_QUERY, &mut token) == 0 {
            return false;
        }
        let mut elevation = TokenElevation { token_is_elevated: 0 };
        let mut returned = 0u32;
        let ok = GetTokenInformation(
            token,
            TOKEN_ELEVATION_CLASS,
            &mut elevation as *mut _ as *mut c_void,
            std::mem::size_of::<TokenElevation>() as u32,
            &mut returned,
        );
        CloseHandle(token);
        ok != 0 && elevation.token_is_elevated != 0
    }
}

pub fn firmware_type() -> i32 {
    let mut kind = 0i32;
    if raw_firmware_type(&mut kind) {
        kind
    } else {
        0
    }
}

/// 裸调 GetFirmwareType：成功返回 true 并写回 kind（1=BIOS 2=UEFI）。
pub fn raw_firmware_type(kind: *mut i32) -> bool {
    unsafe { GetFirmwareType(kind) != 0 }
}

pub fn uptime_seconds() -> u64 {
    unsafe { GetTickCount64() / 1000 }
}

/// 返回 (物理内存总量, 可用物理内存)，单位字节。
pub fn memory_info() -> Option<(u64, u64)> {
    unsafe {
        let mut st: MemoryStatusEx = std::mem::zeroed();
        st.dw_length = std::mem::size_of::<MemoryStatusEx>() as u32;
        if GlobalMemoryStatusEx(&mut st) != 0 {
            Some((st.ull_total_phys, st.ull_avail_phys))
        } else {
            None
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn memory_is_positive() {
        let (t, a) = memory_info().expect("memory");
        assert!(t > 0 && a > 0 && a <= t);
    }

    #[test]
    fn uptime_is_positive() {
        assert!(uptime_seconds() > 0);
    }

    #[test]
    fn firmware_known() {
        assert!(matches!(firmware_type(), 1 | 2 | 3 | 4));
    }
}