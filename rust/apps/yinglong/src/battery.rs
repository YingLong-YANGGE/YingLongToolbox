//! 块⑨ 电池：存在性、电量、外接电源、充电状态、设计/满充/剩余容量、循环次数。
//! 数据来源：GetSystemPowerStatus（电量/电源状态）+ SetupDi 枚举电池接口 +
//! IOCTL_BATTERY_QUERY_TAG / IOCTL_BATTERY_QUERY_INFORMATION / IOCTL_BATTERY_QUERY_STATUS。

use crate::status::{set_message, Status};
use crate::util::from_wide_ptr;
use std::ffi::c_void;
use std::ptr;

type Handle = *mut c_void;
type Bool = i32;

const DIGCF_PRESENT: u32 = 0x0000_0002;
const DIGCF_DEVICEINTERFACE: u32 = 0x0000_0010;
const GENERIC_READ: u32 = 0x8000_0000;
const FILE_SHARE_READ: u32 = 0x1;
const FILE_SHARE_WRITE: u32 = 0x2;
const OPEN_EXISTING: u32 = 3;
const INVALID_HANDLE_VALUE: Handle = -1isize as Handle;

const IOCTL_BATTERY_QUERY_TAG: u32 = 0x0029_4040;
const IOCTL_BATTERY_QUERY_INFORMATION: u32 = 0x0029_4044;
const IOCTL_BATTERY_QUERY_STATUS: u32 = 0x0029_404C;

// {72631e54-78a4-11d0-bcf7-00aa00b7b32a}
const GUID_DEVINTERFACE_BATTERY: [u8; 16] = [
    0x54, 0x1e, 0x63, 0x72, 0xa4, 0x78, 0xd0, 0x11, 0xbc, 0xf7, 0x00, 0xaa, 0x00, 0xb7, 0xb3, 0x2a,
];

#[repr(C)]
struct SystemPowerStatus {
    ac_line_status: u8,
    battery_flag: u8,
    battery_life_percent: u8,
    system_status_flag: u8,
    battery_life_time: u32,
    battery_full_life_time: u32,
}

#[repr(C)]
struct SpDeviceInterfaceData {
    cb_size: u32,
    interface_class_guid: [u8; 16],
    flags: u32,
    reserved: usize,
}

#[link(name = "kernel32")]
extern "system" {
    fn GetSystemPowerStatus(status: *mut SystemPowerStatus) -> Bool;
    fn CreateFileW(
        name: *const u16,
        access: u32,
        share: u32,
        sa: *mut c_void,
        disposition: u32,
        flags: u32,
        template: Handle,
    ) -> Handle;
    fn DeviceIoControl(
        device: Handle,
        code: u32,
        in_buf: *mut c_void,
        in_size: u32,
        out_buf: *mut c_void,
        out_size: u32,
        returned: *mut u32,
        overlapped: *mut c_void,
    ) -> Bool;
    fn CloseHandle(h: Handle) -> Bool;
}

#[link(name = "setupapi")]
extern "system" {
    fn SetupDiGetClassDevsW(guid: *const u8, enumerator: *const u16, parent: Handle, flags: u32) -> Handle;
    fn SetupDiEnumDeviceInterfaces(
        set: Handle,
        dev_info: *mut c_void,
        guid: *const u8,
        index: u32,
        data: *mut SpDeviceInterfaceData,
    ) -> Bool;
    fn SetupDiGetDeviceInterfaceDetailW(
        set: Handle,
        data: *mut SpDeviceInterfaceData,
        detail: *mut c_void,
        detail_size: u32,
        needed: *mut u32,
        dev_info: *mut c_void,
    ) -> Bool;
    fn SetupDiDestroyDeviceInfoList(set: Handle) -> Bool;
}

#[derive(Clone, Copy, Default, Debug)]
pub struct BatteryInfo {
    pub present: bool,
    pub percent: i32,
    pub ac_online: bool,
    pub charging: bool,
    pub designed_mwh: u32,
    pub full_mwh: u32,
    pub remain_mwh: u32,
    pub cycle_count: u32,
}

#[repr(C)]
#[derive(Clone, Copy, Default)]
struct BatteryInformation {
    capabilities: u32,
    technology: u8,
    reserved: [u8; 3],
    chemistry: [u8; 4],
    designed_capacity: u32,
    full_charged_capacity: u32,
    default_alert1: u32,
    default_alert2: u32,
    critical_bias: u32,
    cycle_count: u32,
}

#[repr(C)]
#[derive(Clone, Copy, Default)]
struct BatteryWaitStatus {
    battery_tag: u32,
    timeout: u32,
    power_state: u32,
    low_capacity: u32,
    high_capacity: u32,
}

#[repr(C)]
#[derive(Clone, Copy, Default)]
struct BatteryStatus {
    power_state: u32,
    capacity: u32,
    voltage: u32,
    rate: i32,
}

unsafe fn query_first_battery() -> Option<(u32, u32, u32)> {
    // 返回 (设计容量 mWh, 满充容量 mWh, 循环次数)
    let set = SetupDiGetClassDevsW(
        GUID_DEVINTERFACE_BATTERY.as_ptr(),
        ptr::null(),
        ptr::null_mut(),
        DIGCF_PRESENT | DIGCF_DEVICEINTERFACE,
    );
    if set == INVALID_HANDLE_VALUE || set.is_null() {
        return None;
    }
    let mut result: Option<(u32, u32, u32)> = None;
    let mut index = 0u32;
    loop {
        let mut data = SpDeviceInterfaceData {
            cb_size: std::mem::size_of::<SpDeviceInterfaceData>() as u32,
            interface_class_guid: [0u8; 16],
            flags: 0,
            reserved: 0,
        };
        if SetupDiEnumDeviceInterfaces(set, ptr::null_mut(), GUID_DEVINTERFACE_BATTERY.as_ptr(), index, &mut data) == 0 {
            break;
        }
        index += 1;
        let mut needed: u32 = 0;
        SetupDiGetDeviceInterfaceDetailW(set, &mut data, ptr::null_mut(), 0, &mut needed, ptr::null_mut());
        if needed == 0 {
            continue;
        }
        let mut detail = vec![0u8; needed as usize];
        // x64: cbSize = 8；DevicePath 从偏移 4 开始
        let cb: u32 = if cfg!(target_pointer_width = "64") { 8 } else { 6 };
        detail[0..4].copy_from_slice(&cb.to_le_bytes());
        if SetupDiGetDeviceInterfaceDetailW(
            set,
            &mut data,
            detail.as_mut_ptr() as *mut c_void,
            needed,
            ptr::null_mut(),
            ptr::null_mut(),
        ) == 0
        {
            continue;
        }
        let path_ptr = detail.as_ptr().add(4) as *const u16;
        // 确认以 0 结尾
        let handle = CreateFileW(
            path_ptr,
            GENERIC_READ,
            FILE_SHARE_READ | FILE_SHARE_WRITE,
            ptr::null_mut(),
            OPEN_EXISTING,
            0,
            ptr::null_mut(),
        );
        if handle == INVALID_HANDLE_VALUE || handle.is_null() {
            continue;
        }
        let mut tag: u32 = 0;
        let mut returned: u32 = 0;
        let mut timeout: u32 = 0;
        if DeviceIoControl(
            handle,
            IOCTL_BATTERY_QUERY_TAG,
            &mut timeout as *mut u32 as *mut c_void,
            4,
            &mut tag as *mut u32 as *mut c_void,
            4,
            &mut returned,
            ptr::null_mut(),
        ) != 0
        {
            #[repr(C)]
            struct QueryInfo {
                battery_tag: u32,
                level: u32,
                at_rate: i32,
            }
            let mut qi = QueryInfo { battery_tag: tag, level: 0, at_rate: 0 };
            let mut info = BatteryInformation::default();
            if DeviceIoControl(
                handle,
                IOCTL_BATTERY_QUERY_INFORMATION,
                &mut qi as *mut QueryInfo as *mut c_void,
                std::mem::size_of::<QueryInfo>() as u32,
                &mut info as *mut BatteryInformation as *mut c_void,
                std::mem::size_of::<BatteryInformation>() as u32,
                &mut returned,
                ptr::null_mut(),
            ) != 0
            {
                result = Some((info.designed_capacity, info.full_charged_capacity, info.cycle_count));
            }
            // 顺手取一次当前剩余容量缓存起来不需要，这里只用容量与循环
        }
        CloseHandle(handle);
        if result.is_some() {
            break;
        }
    }
    SetupDiDestroyDeviceInfoList(set);
    result
}

unsafe fn query_first_battery_status() -> Option<u32> {
    let set = SetupDiGetClassDevsW(
        GUID_DEVINTERFACE_BATTERY.as_ptr(),
        ptr::null(),
        ptr::null_mut(),
        DIGCF_PRESENT | DIGCF_DEVICEINTERFACE,
    );
    if set == INVALID_HANDLE_VALUE || set.is_null() {
        return None;
    }
    let mut result: Option<u32> = None;
    let mut index = 0u32;
    loop {
        let mut data = SpDeviceInterfaceData {
            cb_size: std::mem::size_of::<SpDeviceInterfaceData>() as u32,
            interface_class_guid: [0u8; 16],
            flags: 0,
            reserved: 0,
        };
        if SetupDiEnumDeviceInterfaces(set, ptr::null_mut(), GUID_DEVINTERFACE_BATTERY.as_ptr(), index, &mut data) == 0 {
            break;
        }
        index += 1;
        let mut needed: u32 = 0;
        SetupDiGetDeviceInterfaceDetailW(set, &mut data, ptr::null_mut(), 0, &mut needed, ptr::null_mut());
        if needed == 0 {
            continue;
        }
        let mut detail = vec![0u8; needed as usize];
        let cb: u32 = if cfg!(target_pointer_width = "64") { 8 } else { 6 };
        detail[0..4].copy_from_slice(&cb.to_le_bytes());
        if SetupDiGetDeviceInterfaceDetailW(
            set,
            &mut data,
            detail.as_mut_ptr() as *mut c_void,
            needed,
            ptr::null_mut(),
            ptr::null_mut(),
        ) == 0
        {
            continue;
        }
        let path_ptr = detail.as_ptr().add(4) as *const u16;
        let handle = CreateFileW(
            path_ptr,
            GENERIC_READ,
            FILE_SHARE_READ | FILE_SHARE_WRITE,
            ptr::null_mut(),
            OPEN_EXISTING,
            0,
            ptr::null_mut(),
        );
        if handle == INVALID_HANDLE_VALUE || handle.is_null() {
            continue;
        }
        let mut tag: u32 = 0;
        let mut returned: u32 = 0;
        let mut timeout: u32 = 0;
        if DeviceIoControl(
            handle,
            IOCTL_BATTERY_QUERY_TAG,
            &mut timeout as *mut u32 as *mut c_void,
            4,
            &mut tag as *mut u32 as *mut c_void,
            4,
            &mut returned,
            ptr::null_mut(),
        ) != 0
        {
            let mut wait = BatteryWaitStatus { battery_tag: tag, ..Default::default() };
            let mut status = BatteryStatus::default();
            if DeviceIoControl(
                handle,
                IOCTL_BATTERY_QUERY_STATUS,
                &mut wait as *mut BatteryWaitStatus as *mut c_void,
                std::mem::size_of::<BatteryWaitStatus>() as u32,
                &mut status as *mut BatteryStatus as *mut c_void,
                std::mem::size_of::<BatteryStatus>() as u32,
                &mut returned,
                ptr::null_mut(),
            ) != 0
            {
                result = Some(status.capacity);
            }
        }
        CloseHandle(handle);
        if result.is_some() {
            break;
        }
    }
    SetupDiDestroyDeviceInfoList(set);
    result
}

pub fn read_battery() -> Result<BatteryInfo, &'static str> {
    unsafe {
        let mut sps: SystemPowerStatus = std::mem::zeroed();
        if GetSystemPowerStatus(&mut sps) == 0 {
            return Err("读取系统电源状态失败");
        }
        let mut info = BatteryInfo::default();
        // BatteryFlag: 128 = 无系统电池；255 = 未知
        let no_battery = sps.battery_flag == 128 || sps.battery_flag == 255;
        info.present = !no_battery;
        info.ac_online = sps.ac_line_status == 1;
        info.charging = sps.battery_flag & 0x08 != 0 && info.present;
        info.percent = if sps.battery_life_percent == 255 { 0 } else { sps.battery_life_percent as i32 };
        if info.present {
            if let Some((designed, full, cycles)) = query_first_battery() {
                info.designed_mwh = designed;
                info.full_mwh = full;
                info.cycle_count = cycles;
            }
            if let Some(capacity) = query_first_battery_status() {
                info.remain_mwh = capacity;
            } else if info.full_mwh > 0 {
                info.remain_mwh = (info.full_mwh as u64 * info.percent as u64 / 100) as u32;
            }
        }
        Ok(info)
    }
}

pub fn get_battery_info(
    present: *mut i32,
    percent: *mut i32,
    ac_online: *mut i32,
    charging: *mut i32,
    designed_mwh: *mut u32,
    full_mwh: *mut u32,
    remain_mwh: *mut u32,
    cycle_count: *mut u32,
) -> i32 {
    if present.is_null()
        || percent.is_null()
        || ac_online.is_null()
        || charging.is_null()
        || designed_mwh.is_null()
        || full_mwh.is_null()
        || remain_mwh.is_null()
        || cycle_count.is_null()
    {
        set_message("参数为空");
        return Status::InvalidArgument as i32;
    }
    match read_battery() {
        Ok(b) => {
            unsafe {
                *present = if b.present { 1 } else { 0 };
                *percent = b.percent;
                *ac_online = if b.ac_online { 1 } else { 0 };
                *charging = if b.charging { 1 } else { 0 };
                *designed_mwh = b.designed_mwh;
                *full_mwh = b.full_mwh;
                *remain_mwh = b.remain_mwh;
                *cycle_count = b.cycle_count;
            }
            if b.present {
                set_message("电池信息已读取");
            } else {
                set_message("没有检测到电池");
            }
            Status::Ok as i32
        }
        Err(e) => {
            set_message(e);
            Status::Error as i32
        }
    }
}

// 保留给可能的调试
#[allow(dead_code)]
fn _unused(_p: *const u16) -> Option<String> {
    unsafe { from_wide_ptr(_p) }
}