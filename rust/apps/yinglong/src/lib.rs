//! 应龙工具箱内核 —— 冻结的 YL_* C 契约（71 个导出，cdecl，i32 状态码）。
//!
//! 返回码：0 Ok / 1 Error / 2 ElevationRequired / 3 Unsupported / 4 InvalidArgument
//! 文案：YL_GetLastMessage() -> UTF-16 指针（内核持有，调用方只读）
//! JSON：*const u8（UTF-8，内核持有）

mod battery;
mod desktop;
mod health;
mod net;
mod power;
mod procs;
mod repair;
mod services;
mod startup;
mod status;
mod sysinfo;
mod tasks;
mod tray;
mod tweaks;
mod util;

pub use status::{set_message, Status};

#[no_mangle]
pub extern "C" fn YL_GetVersion() -> i32 {
    100 // 契约版本 1.00
}

#[no_mangle]
pub extern "C" fn YL_GetLastMessage() -> *const u16 {
    status::last_message_ptr()
}

#[no_mangle]
pub extern "C" fn YL_IsElevated() -> i32 {
    sysinfo::is_elevated() as i32
}

#[no_mangle]
pub extern "C" fn YL_GetFirmwareType() -> i32 {
    sysinfo::firmware_type()
}

#[no_mangle]
pub extern "C" fn YL_GetUptimeSeconds(seconds: *mut u64) -> i32 {
    if seconds.is_null() {
        set_message("输出参数为空");
        return Status::InvalidArgument as i32;
    }
    unsafe {
        *seconds = sysinfo::uptime_seconds();
    }
    Status::Ok as i32
}

#[no_mangle]
pub extern "C" fn YL_GetMemoryInfo(total: *mut u64, available: *mut u64) -> i32 {
    if total.is_null() || available.is_null() {
        set_message("输出参数为空");
        return Status::InvalidArgument as i32;
    }
    match sysinfo::memory_info() {
        Some((t, a)) => {
            unsafe {
                *total = t;
                *available = a;
            }
            Status::Ok as i32
        }
        None => {
            set_message("读取内存信息失败");
            Status::Error as i32
        }
    }
}

// ───────────────────────── 块②：电源与固件 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_Shutdown() -> i32 {
    power::shutdown()
}

#[no_mangle]
pub extern "C" fn YL_Restart() -> i32 {
    power::restart()
}

#[no_mangle]
pub extern "C" fn YL_AdvancedRestart() -> i32 {
    power::advanced_restart()
}

#[no_mangle]
pub extern "C" fn YL_OpenFirmwareSettings() -> i32 {
    power::open_firmware_settings()
}

#[no_mangle]
pub extern "C" fn YL_Hibernate() -> i32 {
    power::hibernate()
}

#[no_mangle]
pub extern "C" fn YL_Sleep() -> i32 {
    power::sleep()
}

#[no_mangle]
pub extern "C" fn YL_ListPowerSchemes() -> i32 {
    power::list_power_schemes()
}

#[no_mangle]
pub extern "C" fn YL_GetPowerSchemesJson() -> *const u8 {
    power::get_power_schemes_json()
}

#[no_mangle]
pub extern "C" fn YL_SetActivePowerScheme(guid: *const u16) -> i32 {
    power::set_active_power_scheme(guid)
}

#[no_mangle]
pub extern "C" fn YL_GetPowerTimeouts(ac_video: *mut u32, dc_video: *mut u32, ac_sleep: *mut u32, dc_sleep: *mut u32) -> i32 {
    power::get_power_timeouts(ac_video, dc_video, ac_sleep, dc_sleep)
}

#[no_mangle]
pub extern "C" fn YL_SetPowerTimeouts(ac_video: u32, dc_video: u32, ac_sleep: u32, dc_sleep: u32) -> i32 {
    power::set_power_timeouts(ac_video, dc_video, ac_sleep, dc_sleep)
}

#[no_mangle]
pub extern "C" fn YL_EnableTimeSync() -> i32 {
    power::enable_time_sync()
}

#[no_mangle]
pub extern "C" fn YL_SetTimeSyncStart(start: i32) -> i32 {
    power::set_time_sync_start(start)
}

// ───────────────────────── 块③：桌面与工具 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_GetDesktopIconsVisible() -> i32 {
    desktop::get_desktop_icons_visible()
}

#[no_mangle]
pub extern "C" fn YL_SetDesktopIconsVisible(visible: i32) -> i32 {
    desktop::set_desktop_icons_visible(visible)
}

#[no_mangle]
pub extern "C" fn YL_RepairShellIcons(flags: i32) -> i32 {
    desktop::repair_shell_icons(flags)
}

#[no_mangle]
pub extern "C" fn YL_RestartExplorer() -> i32 {
    desktop::restart_explorer()
}

#[no_mangle]
pub extern "C" fn YL_LockWorkstation() -> i32 {
    desktop::lock_workstation()
}

#[no_mangle]
pub extern "C" fn YL_OpenTaskManager() -> i32 {
    desktop::open_task_manager()
}

#[no_mangle]
pub extern "C" fn YL_OpenDeviceManager() -> i32 {
    desktop::open_device_manager()
}

#[no_mangle]
pub extern "C" fn YL_OpenSettingsPage(page: *const u16) -> i32 {
    desktop::open_settings_page(page)
}

// ───────────────────────── 块④：网络 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_FlushDnsCache() -> i32 {
    net::flush_dns_cache()
}

#[no_mangle]
pub extern "C" fn YL_ResetNetworkStack() -> i32 {
    net::reset_network_stack()
}

#[no_mangle]
pub extern "C" fn YL_TestNetwork() -> i32 {
    net::test_network()
}

#[no_mangle]
pub extern "C" fn YL_RunNetworkCheck() -> i32 {
    net::run_network_check()
}

#[no_mangle]
pub extern "C" fn YL_GetNetCheckJson() -> *const u8 {
    net::get_net_check_json()
}

#[no_mangle]
pub extern "C" fn YL_ListNetworkAdapters() -> i32 {
    net::list_network_adapters()
}

#[no_mangle]
pub extern "C" fn YL_GetNetworkAdaptersJson() -> *const u8 {
    net::get_network_adapters_json()
}

#[no_mangle]
pub extern "C" fn YL_SetAdapterDns(alias: *const u16, servers: *const u16) -> i32 {
    net::set_adapter_dns(alias, servers)
}

#[no_mangle]
pub extern "C" fn YL_GetHostsFile() -> i32 {
    net::get_hosts_file()
}

#[no_mangle]
pub extern "C" fn YL_GetHostsText() -> *const u16 {
    net::get_hosts_text()
}

#[no_mangle]
pub extern "C" fn YL_SetHostsFile(text: *const u16) -> i32 {
    net::set_hosts_file(text)
}

#[no_mangle]
pub extern "C" fn YL_GetProxySettings(enabled: *mut i32, server: *mut u16, server_chars: i32, bypass: *mut u16, bypass_chars: i32) -> i32 {
    net::get_proxy_settings(enabled, server, server_chars, bypass, bypass_chars)
}

#[no_mangle]
pub extern "C" fn YL_SetProxySettings(enabled: i32, server: *const u16, bypass: *const u16) -> i32 {
    net::set_proxy_settings(enabled, server, bypass)
}

// ───────────────────────── 块⑤：体检与开关 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_RunHealthCheck() -> i32 {
    health::run_health_check()
}

#[no_mangle]
pub extern "C" fn YL_GetHealthJson() -> *const u8 {
    health::get_health_json()
}

#[no_mangle]
pub extern "C" fn YL_ListTweaks() -> i32 {
    tweaks::list_tweaks()
}

#[no_mangle]
pub extern "C" fn YL_GetTweaksJson() -> *const u8 {
    tweaks::get_tweaks_json()
}

#[no_mangle]
pub extern "C" fn YL_SetTweak(id: *const u8, enabled: i32) -> i32 {
    tweaks::set_tweak(id, enabled)
}

// ───────────────────────── 块⑨：电池 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_GetBatteryInfo(
    present: *mut i32,
    percent: *mut i32,
    ac_online: *mut i32,
    charging: *mut i32,
    designed_mwh: *mut u32,
    full_mwh: *mut u32,
    remain_mwh: *mut u32,
    cycle_count: *mut u32,
) -> i32 {
    battery::get_battery_info(
        present,
        percent,
        ac_online,
        charging,
        designed_mwh,
        full_mwh,
        remain_mwh,
        cycle_count,
    )
}
// ───────────────────────── 块⑥：服务 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_ListServices() -> i32 {
    services::list_services()
}

#[no_mangle]
pub extern "C" fn YL_GetServicesJson() -> *const u8 {
    services::get_services_json()
}

#[no_mangle]
pub extern "C" fn YL_SetServiceStart(name: *const u8, start_type: i32) -> i32 {
    services::set_service_start(name, start_type)
}

#[no_mangle]
pub extern "C" fn YL_ControlService(name: *const u8, start: i32) -> i32 {
    services::control_service(name, start)
}

// ───────────────────────── 块⑦：进程 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_ListProcesses() -> i32 {
    procs::list_processes()
}

#[no_mangle]
pub extern "C" fn YL_GetProcessesJson() -> *const u8 {
    procs::get_processes_json()
}

#[no_mangle]
pub extern "C" fn YL_KillProcess(pid: u32) -> i32 {
    procs::kill_process(pid)
}

// ───────────────────────── 块⑧：开机启动项与计划任务 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_ListStartupItems() -> i32 {
    startup::list_startup_items()
}

#[no_mangle]
pub extern "C" fn YL_GetStartupItemsJson() -> *const u8 {
    startup::get_startup_items_json()
}

#[no_mangle]
pub extern "C" fn YL_SetStartupItemEnabled(item_id: *const u8, enabled: i32) -> i32 {
    startup::set_startup_item_enabled(item_id, enabled)
}

#[no_mangle]
pub extern "C" fn YL_ListScheduledTasks() -> i32 {
    tasks::list_scheduled_tasks()
}

#[no_mangle]
pub extern "C" fn YL_GetScheduledTasksJson() -> *const u8 {
    tasks::get_scheduled_tasks_json()
}

#[no_mangle]
pub extern "C" fn YL_SetScheduledTaskEnabled(path: *const u8, enabled: i32) -> i32 {
    tasks::set_scheduled_task_enabled(path, enabled)
}

#[no_mangle]
pub extern "C" fn YL_RunScheduledTask(path: *const u8) -> i32 {
    tasks::run_scheduled_task(path)
}

// ───────────────────────── 2.1.1 新增：一键修复 / 更新组件修复 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_AutoRepairHealth(flags: i32) -> i32 {
    repair::auto_repair_health(flags)
}

#[no_mangle]
pub extern "C" fn YL_GetAutoRepairJson() -> *const u8 {
    repair::get_auto_repair_json()
}

#[no_mangle]
pub extern "C" fn YL_RepairUpdateComponents() -> i32 {
    repair::repair_update_components()
}

// ───────────────────────── 块⑩：托盘 ─────────────────────────

#[no_mangle]
pub extern "C" fn YL_TrayAddIcon(id: i32, tip: *const u16) -> i32 {
    tray::tray_add_icon(id, tip)
}

#[no_mangle]
pub extern "C" fn YL_TrayAddIconEx(id: i32, tip: *const u16, icon_path: *const u16) -> i32 {
    tray::tray_add_icon_ex(id, tip, icon_path)
}

#[no_mangle]
pub extern "C" fn YL_TrayAddIconHidden(id: i32, tip: *const u16, icon_path: *const u16) -> i32 {
    tray::tray_add_icon_hidden(id, tip, icon_path)
}

#[no_mangle]
pub extern "C" fn YL_TrayRemoveIcon(id: i32) -> i32 {
    tray::tray_remove_icon(id)
}

#[no_mangle]
pub extern "C" fn YL_TrayRemoveAll() -> i32 {
    tray::tray_remove_all()
}

#[no_mangle]
pub extern "C" fn YL_TraySetCallback(cb: *mut core::ffi::c_void) -> i32 {
    tray::tray_set_callback(cb)
}

#[no_mangle]
pub extern "C" fn YL_TraySetTip(id: i32, tip: *const u16) -> i32 {
    tray::tray_set_tip(id, tip)
}

#[no_mangle]
pub extern "C" fn YL_TrayNotify(
    id: i32,
    title: *const u16,
    text: *const u16,
    kind: i32,
    action_icon_path: *const u16,
) -> i32 {
    tray::tray_notify(id, title, text, kind, action_icon_path)
}