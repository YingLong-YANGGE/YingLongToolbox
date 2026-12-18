using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using YingLong.Shell.Models;

namespace YingLong.Shell.Services;

internal static class NativeCore
{
	private const string Library = "YingLong.Core.dll";

	static NativeCore()
	{
		string? error = KernelSignature.Verify();
		if (error != null)
		{
			throw new InvalidOperationException(error);
		}
	}

	public static bool IsElevated => YL_IsElevated() == 1;

	public static int FirmwareType => YL_GetFirmwareType();

	public static string KernelVersion
	{
		get
		{
			int num = YL_GetVersion();
			return $"{num / 100}.{num % 100:00}";
		}
	}

	private static string LastMessage => Marshal.PtrToStringUni(YL_GetLastMessage()) ?? string.Empty;

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetVersion();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_IsElevated();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetFirmwareType();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetLastMessage();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_Shutdown();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_Restart();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_AdvancedRestart();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_OpenFirmwareSettings();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_Hibernate();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_Sleep();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetDesktopIconsVisible();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetDesktopIconsVisible(int visible);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_RepairShellIcons(int flags);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_LockWorkstation();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_OpenTaskManager();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_OpenDeviceManager();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_FlushDnsCache();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ResetNetworkStack();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_EnableTimeSync();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetTimeSyncStart(int start);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TestNetwork();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
	private static extern int YL_OpenSettingsPage([MarshalAs(UnmanagedType.LPWStr)] string page);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetMemoryInfo(out ulong totalBytes, out ulong availableBytes);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetUptimeSeconds(out ulong seconds);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ListStartupItems();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetStartupItemsJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetStartupItemEnabled([MarshalAs(UnmanagedType.LPUTF8Str)] string itemId, int enabled);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_RunHealthCheck();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetHealthJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_AutoRepairHealth(int flags);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetAutoRepairJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_RepairUpdateComponents();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ListTweaks();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetTweaksJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetTweak([MarshalAs(UnmanagedType.LPUTF8Str)] string id, int on);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_RestartExplorer();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ListServices();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetServicesJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetServiceStart([MarshalAs(UnmanagedType.LPUTF8Str)] string name, int startType);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ControlService([MarshalAs(UnmanagedType.LPUTF8Str)] string name, int start);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_RunNetworkCheck();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ListProcesses();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetProcessesJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_KillProcess(uint pid);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ListScheduledTasks();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetScheduledTasksJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetScheduledTaskEnabled([MarshalAs(UnmanagedType.LPUTF8Str)] string path, int enabled);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_RunScheduledTask([MarshalAs(UnmanagedType.LPUTF8Str)] string path);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ListNetworkAdapters();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetNetworkAdaptersJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetAdapterDns([MarshalAs(UnmanagedType.LPWStr)] string alias, [MarshalAs(UnmanagedType.LPWStr)] string servers);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetHostsFile();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetHostsText();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetHostsFile([MarshalAs(UnmanagedType.LPWStr)] string text);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetProxySettings(out int enabled, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder server, int serverChars, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder bypass, int bypassChars);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetProxySettings(int enabled, [MarshalAs(UnmanagedType.LPWStr)] string server, [MarshalAs(UnmanagedType.LPWStr)] string bypass);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetNetCheckJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ListPowerSchemes();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetPowerSchemesJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
	private static extern int YL_SetActivePowerScheme([MarshalAs(UnmanagedType.LPWStr)] string guid);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetPowerTimeouts(out uint acVideo, out uint dcVideo, out uint acSleep, out uint dcSleep);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetPowerTimeouts(uint acVideo, uint dcVideo, uint acSleep, uint dcSleep);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetBatteryInfo(out int present, out int percent, out int acOnline, out int charging, out uint designedMwh, out uint fullMwh, out uint remainMwh, out uint cycleCount);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TrayAddIcon(int id, [MarshalAs(UnmanagedType.LPWStr)] string tip);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TrayAddIconEx(int id, [MarshalAs(UnmanagedType.LPWStr)] string tip, [MarshalAs(UnmanagedType.LPWStr)] string? iconPath);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TrayAddIconHidden(int id, [MarshalAs(UnmanagedType.LPWStr)] string tip, [MarshalAs(UnmanagedType.LPWStr)] string? iconPath);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TrayRemoveIcon(int id);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TrayRemoveAll();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TraySetCallback(nint callback);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TraySetTip(int id, [MarshalAs(UnmanagedType.LPWStr)] string tip);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_TrayNotify(int id, [MarshalAs(UnmanagedType.LPWStr)] string title, [MarshalAs(UnmanagedType.LPWStr)] string text, int kind, [MarshalAs(UnmanagedType.LPWStr)] string? actionIconPath);

	public static NativeResult TrayAddIcon(int id, string tip)
	{
		return Wrap(YL_TrayAddIcon(id, tip));
	}

	public static NativeResult TrayAddIcon(int id, string tip, string? iconPath)
	{
		return Wrap(YL_TrayAddIconEx(id, tip, iconPath));
	}

	public static NativeResult TrayAddIconHidden(int id, string tip, string? iconPath)
	{
		return Wrap(YL_TrayAddIconHidden(id, tip, iconPath));
	}

	public static NativeResult TrayRemoveIcon(int id)
	{
		return Wrap(YL_TrayRemoveIcon(id));
	}

	public static NativeResult TrayRemoveAll()
	{
		return Wrap(YL_TrayRemoveAll());
	}

	public static NativeResult TraySetCallback(nint callback)
	{
		return Wrap(YL_TraySetCallback(callback));
	}

	public static NativeResult TraySetTip(int id, string tip)
	{
		return Wrap(YL_TraySetTip(id, tip));
	}

	public static NativeResult TrayNotify(int id, string title, string text, int kind, string? actionIconPath)
	{
		return Wrap(YL_TrayNotify(id, title, text, kind, actionIconPath));
	}

	private static NativeResult Wrap(int status)
	{
		return new NativeResult((NativeStatus)status, LastMessage);
	}

	public static NativeResult Execute(string key)
	{
		return key switch
		{
			"shutdown" => Wrap(YL_Shutdown()), 
			"restart" => Wrap(YL_Restart()), 
			"advanced-restart" => Wrap(YL_AdvancedRestart()), 
			"firmware" => Wrap(YL_OpenFirmwareSettings()), 
			"hibernate" => Wrap(YL_Hibernate()), 
			"sleep" => Wrap(YL_Sleep()), 
			"repair-icons" => RepairShellIcons(shellIcons: true, trayIcons: true), 
			"restart-explorer" => RestartExplorer(), 
			"lock" => Wrap(YL_LockWorkstation()), 
			"taskmgr" => Wrap(YL_OpenTaskManager()), 
			"devices" => Wrap(YL_OpenDeviceManager()), 
			"flush-dns" => Wrap(YL_FlushDnsCache()), 
			"reset-network" => Wrap(YL_ResetNetworkStack()), 
			"net-diag" => Wrap(YL_TestNetwork()), 
			_ => new NativeResult(NativeStatus.InvalidArgument, "未知的操作：" + key), 
		};
	}

	public static (NativeResult Result, string Json) RunHealthCheck()
	{
		int status = YL_RunHealthCheck();
		return new ValueTuple<NativeResult, string>(item2: Marshal.PtrToStringUTF8(YL_GetHealthJson()) ?? "{\"items\":[]}", item1: Wrap(status));
	}

	public static (NativeResult Result, List<AutoRepairStep> Steps) AutoRepairHealth(int flags)
	{
		int status;
		try
		{
			status = YL_AutoRepairHealth(flags);
		}
		catch (Exception ex)
		{
			return (Result: NativeResult.Failure("调用内核失败：" + ex.Message), Steps: new List<AutoRepairStep>());
		}
		string json = Marshal.PtrToStringUTF8(YL_GetAutoRepairJson()) ?? "[]";
		List<AutoRepairStep> steps;
		try
		{
			steps = JsonSerializer.Deserialize<List<AutoRepairStep>>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			}) ?? new List<AutoRepairStep>();
		}
		catch (JsonException)
		{
			steps = new List<AutoRepairStep>();
		}
		return (Result: Wrap(status), Steps: steps);
	}

	public static NativeResult RepairUpdateComponents()
	{
		try
		{
			return Wrap(YL_RepairUpdateComponents());
		}
		catch (Exception ex)
		{
			return NativeResult.Failure("调用内核失败：" + ex.Message);
		}
	}

	public static (NativeResult Result, string Json) ReadStartupItems()
	{
		int status = YL_ListStartupItems();
		return new ValueTuple<NativeResult, string>(item2: Marshal.PtrToStringUTF8(YL_GetStartupItemsJson()) ?? "[]", item1: Wrap(status));
	}

	public static NativeResult SetStartupItemEnabled(string itemId, bool enabled)
	{
		return Wrap(YL_SetStartupItemEnabled(itemId, enabled ? 1 : 0));
	}

	public static (NativeResult Result, string Json) ReadTweaks()
	{
		int status = YL_ListTweaks();
		return new ValueTuple<NativeResult, string>(item2: Marshal.PtrToStringUTF8(YL_GetTweaksJson()) ?? "[]", item1: Wrap(status));
	}

	public static NativeResult SetTweak(string id, bool on)
	{
		return Wrap(YL_SetTweak(id, on ? 1 : 0));
	}

	public static NativeResult RestartExplorer()
	{
		return Wrap(YL_RestartExplorer());
	}

	public static (NativeResult Result, List<ServiceEntry> Items) ReadServices()
	{
		int status = YL_ListServices();
		string json = Marshal.PtrToStringUTF8(YL_GetServicesJson()) ?? "[]";
		List<ServiceEntry> item;
		try
		{
			item = JsonSerializer.Deserialize<List<ServiceEntry>>(json) ?? new List<ServiceEntry>();
		}
		catch (JsonException)
		{
			item = new List<ServiceEntry>();
		}
		return (Result: Wrap(status), Items: item);
	}

	public static NativeResult SetServiceStart(string name, int startType)
	{
		return Wrap(YL_SetServiceStart(name, startType));
	}

	public static NativeResult ControlService(string name, bool start)
	{
		return Wrap(YL_ControlService(name, start ? 1 : 0));
	}

	public static (NativeResult Result, List<ProcessEntry> Items) ReadProcesses()
	{
		int status = YL_ListProcesses();
		string json = Marshal.PtrToStringUTF8(YL_GetProcessesJson()) ?? "[]";
		List<ProcessEntry> item;
		try
		{
			item = JsonSerializer.Deserialize<List<ProcessEntry>>(json) ?? new List<ProcessEntry>();
		}
		catch (JsonException)
		{
			item = new List<ProcessEntry>();
		}
		return (Result: Wrap(status), Items: item);
	}

	public static NativeResult KillProcess(uint pid)
	{
		return Wrap(YL_KillProcess(pid));
	}

	public static (NativeResult Result, string Json) LoadScheduledTasks()
	{
		int status = YL_ListScheduledTasks();
		return new ValueTuple<NativeResult, string>(item2: Marshal.PtrToStringUTF8(YL_GetScheduledTasksJson()) ?? "[]", item1: Wrap(status));
	}

	public static NativeResult SetScheduledTaskEnabled(string path, bool enabled)
	{
		return Wrap(YL_SetScheduledTaskEnabled(path, enabled ? 1 : 0));
	}

	public static NativeResult RunScheduledTask(string path)
	{
		return Wrap(YL_RunScheduledTask(path));
	}

	public static (NativeResult Result, string Json) LoadNetworkAdapters()
	{
		int status = YL_ListNetworkAdapters();
		return new ValueTuple<NativeResult, string>(item2: Marshal.PtrToStringUTF8(YL_GetNetworkAdaptersJson()) ?? "[]", item1: Wrap(status));
	}

	public static NativeResult SetAdapterDns(string alias, string servers)
	{
		return Wrap(YL_SetAdapterDns(alias, servers));
	}

	public static (NativeResult Result, string Text) LoadHosts()
	{
		int status = YL_GetHostsFile();
		return new ValueTuple<NativeResult, string>(item2: Marshal.PtrToStringUni(YL_GetHostsText()) ?? string.Empty, item1: Wrap(status));
	}

	public static NativeResult SaveHosts(string text)
	{
		return Wrap(YL_SetHostsFile(text));
	}

	public static (NativeResult Result, bool Enabled, string Server, string Bypass) LoadProxy()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		StringBuilder stringBuilder2 = new StringBuilder(1024);
		int enabled;
		return (Result: Wrap(YL_GetProxySettings(out enabled, stringBuilder, stringBuilder.Capacity, stringBuilder2, stringBuilder2.Capacity)), Enabled: enabled != 0, Server: stringBuilder.ToString(), Bypass: stringBuilder2.ToString());
	}

	public static NativeResult SaveProxy(bool enabled, string server, string bypass)
	{
		return Wrap(YL_SetProxySettings(enabled ? 1 : 0, server, bypass));
	}

	public static NativeResult ExecuteExtended(string key)
	{
		if (key.StartsWith("service-start:", StringComparison.OrdinalIgnoreCase))
		{
			return ControlService(key.Substring("service-start:".Length), start: true);
		}
		if (key.StartsWith("service-stop:", StringComparison.OrdinalIgnoreCase))
		{
			return ControlService(key.Substring("service-stop:".Length), start: false);
		}
		if (key.StartsWith("service-start-type:", StringComparison.OrdinalIgnoreCase))
		{
			string text = key.Substring("service-start-type:".Length);
			int num = text.LastIndexOf('=');
			if (num <= 0 || !int.TryParse(text.Substring(num + 1), out var result))
			{
				return new NativeResult(NativeStatus.InvalidArgument, "未知的操作：" + key);
			}
			return SetServiceStart(text.Substring(0, num), result);
		}
		if (key.StartsWith("kill-process:", StringComparison.OrdinalIgnoreCase))
		{
			if (!uint.TryParse(key.Substring("kill-process:".Length), out var result2))
			{
				return new NativeResult(NativeStatus.InvalidArgument, "未知的操作：" + key);
			}
			return KillProcess(result2);
		}
		if (key.StartsWith("sched-on:", StringComparison.OrdinalIgnoreCase))
		{
			return SetScheduledTaskEnabled(key.Substring("sched-on:".Length), enabled: true);
		}
		if (key.StartsWith("sched-off:", StringComparison.OrdinalIgnoreCase))
		{
			return SetScheduledTaskEnabled(key.Substring("sched-off:".Length), enabled: false);
		}
		if (key.StartsWith("sched-run:", StringComparison.OrdinalIgnoreCase))
		{
			return RunScheduledTask(key.Substring("sched-run:".Length));
		}
		if (key.StartsWith("dns-set:", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = key.Substring("dns-set:".Length);
			int num2 = text2.LastIndexOf('|');
			if (num2 <= 0)
			{
				return new NativeResult(NativeStatus.InvalidArgument, "未知的操作：" + key);
			}
			return SetAdapterDns(text2.Substring(0, num2), text2.Substring(num2 + 1));
		}
		if (key.Equals("hosts-save", StringComparison.OrdinalIgnoreCase))
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox", "hosts.new");
			try
			{
				if (!File.Exists(path))
				{
					return NativeResult.Failure(Localization.T("没有找到待写入的 hosts 内容"));
				}
				return SaveHosts(File.ReadAllText(path, Encoding.UTF8));
			}
			catch (Exception ex)
			{
				return NativeResult.Failure(Localization.Fmt("读取待写入内容失败：{0}", ex.Message));
			}
		}
		if (key.StartsWith("restore-delete:", StringComparison.OrdinalIgnoreCase) && int.TryParse(key.Substring("restore-delete:".Length), out var result3))
		{
			return RestorePointService.DeleteDirect(result3);
		}
		return Execute(key);
	}

	public static (NativeResult Result, string Json) RunNetworkCheck()
	{
		int status = YL_RunNetworkCheck();
		return new ValueTuple<NativeResult, string>(item2: Marshal.PtrToStringUTF8(YL_GetNetCheckJson()) ?? "{}", item1: Wrap(status));
	}

	public static NativeResult OpenSettingsPage(string page)
	{
		return Wrap(YL_OpenSettingsPage(page));
	}

	public static (ulong Total, ulong Available)? TryGetMemory()
	{
		if (YL_GetMemoryInfo(out var totalBytes, out var availableBytes) != 0)
		{
			return null;
		}
		return (totalBytes, availableBytes);
	}

	public static TimeSpan? TryGetUptime()
	{
		if (YL_GetUptimeSeconds(out var seconds) != 0 || seconds == 0L)
		{
			return null;
		}
		return TimeSpan.FromSeconds(seconds);
	}

	public static NativeResult SetDesktopIconsVisible(bool visible)
	{
		return Wrap(YL_SetDesktopIconsVisible(visible ? 1 : 0));
	}

	public static bool TryGetDesktopIconsVisible(out bool visible)
	{
		int num = YL_GetDesktopIconsVisible();
		visible = num > 0;
		return num >= 0;
	}

	public static NativeResult RepairShellIcons(bool shellIcons, bool trayIcons)
	{
		return Wrap(YL_RepairShellIcons((shellIcons ? 1 : 0) | (trayIcons ? 2 : 0)));
	}

	public static BatterySnapshot? TryGetBattery()
	{
		try
		{
			if (YL_GetBatteryInfo(out var present, out var percent, out var acOnline, out var charging, out var designedMwh, out var fullMwh, out var remainMwh, out var cycleCount) != 0)
			{
				return null;
			}
			return new BatterySnapshot(present != 0, percent, acOnline != 0, charging != 0, designedMwh, fullMwh, remainMwh, cycleCount);
		}
		catch
		{
			return null;
		}
	}

	public static IReadOnlyList<PowerScheme> ReadPowerSchemes()
	{
		try
		{
			YL_ListPowerSchemes();
			string text = Marshal.PtrToStringUTF8(YL_GetPowerSchemesJson());
			if (string.IsNullOrWhiteSpace(text))
			{
				return Array.Empty<PowerScheme>();
			}
			IReadOnlyList<PowerScheme> readOnlyList = JsonSerializer.Deserialize<List<PowerScheme>>(text, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			return readOnlyList ?? Array.Empty<PowerScheme>();
		}
		catch
		{
			return Array.Empty<PowerScheme>();
		}
	}

	public static (uint AcVideo, uint DcVideo, uint AcSleep, uint DcSleep)? TryGetPowerTimeouts()
	{
		try
		{
			if (YL_GetPowerTimeouts(out var acVideo, out var dcVideo, out var acSleep, out var dcSleep) != 0)
			{
				return null;
			}
			return (acVideo, dcVideo, acSleep, dcSleep);
		}
		catch
		{
			return null;
		}
	}

	public static NativeResult EnableTimeSync()
	{
		try
		{
			return Wrap(YL_EnableTimeSync());
		}
		catch (Exception ex)
		{
			return NativeResult.Failure("调用内核失败：" + ex.Message);
		}
	}

	public static NativeResult SetTimeSyncStart(int start)
	{
		try
		{
			return Wrap(YL_SetTimeSyncStart(start));
		}
		catch (Exception ex)
		{
			return NativeResult.Failure("调用内核失败：" + ex.Message);
		}
	}

	public static NativeResult SetPowerScheme(string guid)
	{
		try
		{
			return Wrap(YL_SetActivePowerScheme(guid));
		}
		catch (Exception ex)
		{
			return NativeResult.Failure("调用内核失败：" + ex.Message);
		}
	}

	public static NativeResult SetPowerTimeouts(uint acVideo, uint dcVideo, uint acSleep, uint dcSleep)
	{
		try
		{
			return Wrap(YL_SetPowerTimeouts(acVideo, dcVideo, acSleep, dcSleep));
		}
		catch (Exception ex)
		{
			return NativeResult.Failure("调用内核失败：" + ex.Message);
		}
	}
}
