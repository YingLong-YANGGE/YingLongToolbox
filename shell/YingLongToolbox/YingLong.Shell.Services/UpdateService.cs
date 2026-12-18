using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class UpdateService
{
	private enum ServiceState
	{
		Unknown,
		Running,
		Stopped,
		Stopping,
		Starting
	}

	private const string PolicyKey = "SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate";

	private const string AuKey = "SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU";

	private const string ServicesKey = "SYSTEM\\CurrentControlSet\\Services";

	private static readonly (string Name, int Off, int On, bool DelayOn)[] Services = new (string, int, int, bool)[3]
	{
		("wuauserv", 4, 3, false),
		("UsoSvc", 4, 2, true),
		("WaaSMedicSvc", 4, 3, false)
	};

	private const string UxKey = "SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings";

	public const string ActionOff = "windows-update-off";

	public const string ActionOn = "windows-update-on";

	public const string ActionPauseMonth = "windows-update-pause-month";

	public const string ActionPauseYear = "windows-update-pause-year";

	public const string ActionPauseThreeYears = "windows-update-pause-3y";

	public const string ActionPauseClear = "windows-update-pause-clear";

	public const string ActionPauseAtPrefix = "windows-update-pause-at:";

	private static readonly string[] PauseValues = new string[5] { "PauseFeatureUpdatesStartTime", "PauseFeatureUpdatesEndTime", "PauseQualityUpdatesStartTime", "PauseQualityUpdatesEndTime", "PauseUpdatesExpiryTime" };

	private const string GuardTask = "\\YingLongToolbox-UpdateHold";

	public static int PauseDaysFor(string action)
	{
		return action switch
		{
			"windows-update-pause-month" => 30, 
			"windows-update-pause-year" => 365, 
			"windows-update-pause-3y" => 1095, 
			_ => 0, 
		};
	}

	public static string PauseActionFor(DateTime date)
	{
		return "windows-update-pause-at:" + date.ToString("yyyy-MM-dd");
	}

	public static UpdateState CurrentState()
	{
		try
		{
			bool flag = false;
			(string, int, int, bool)[] services = Services;
			for (int i = 0; i < services.Length; i++)
			{
				var (text, num, _, _) = services[i];
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text);
				if (registryKey?.GetValue("Start") is int num2 && num2 == num)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				return UpdateState.Off;
			}
			if (!PausedUntil().HasValue)
			{
				using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU");
				if (registryKey2?.GetValue("NoAutoUpdate") is int num3 && num3 == 1)
				{
					return UpdateState.Off;
				}
			}
			return (Query("wuauserv") != ServiceState.Running) ? UpdateState.ServiceDown : UpdateState.Default;
		}
		catch
		{
			return UpdateState.Default;
		}
	}

	public static bool IsStopped()
	{
		return CurrentState() == UpdateState.Off;
	}

	public static string ServiceStateText(string name)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + name);
			if (registryKey?.GetValue("Start") is int num && num == 4)
			{
				return "已禁用";
			}
		}
		catch
		{
		}
		return Query(name) switch
		{
			ServiceState.Running => "运行中", 
			ServiceState.Stopped => "已停止", 
			ServiceState.Stopping => "正在停止", 
			ServiceState.Starting => "正在启动", 
			_ => "读不到", 
		};
	}

	public static DateTime? PausedUntil()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings");
			if (!(registryKey?.GetValue("PauseUpdatesExpiryTime") is string s))
			{
				return null;
			}
			DateTime result;
			return (DateTime.TryParse(s, out result) && result > DateTime.Now) ? new DateTime?(result) : ((DateTime?)null);
		}
		catch
		{
			return null;
		}
	}

	public static NativeResult PauseUntil(DateTime untilLocal)
	{
		try
		{
			bool flag = IsPolicyOff();
			if (flag)
			{
				RestoreServices();
			}
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings", writable: true);
			if (registryKey == null)
			{
				return NativeResult.Failure("写不进更新暂停设置，可能被系统保护挡了");
			}
			string value = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
			string value2 = untilLocal.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
			registryKey.SetValue("PauseFeatureUpdatesStartTime", value, RegistryValueKind.String);
			registryKey.SetValue("PauseFeatureUpdatesEndTime", value2, RegistryValueKind.String);
			registryKey.SetValue("PauseQualityUpdatesStartTime", value, RegistryValueKind.String);
			registryKey.SetValue("PauseQualityUpdatesEndTime", value2, RegistryValueKind.String);
			registryKey.SetValue("PauseUpdatesExpiryTime", value2, RegistryValueKind.String);
			using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", writable: true))
			{
				registryKey2?.DeleteValue("NoAutoUpdate", throwOnMissingValue: false);
				registryKey2?.DeleteValue("NoAutoRebootWithLoggedOnUsers", throwOnMissingValue: false);
			}
			RemoveGuard();
			return new NativeResult(NativeStatus.Ok, flag ? "已切到暂停更新：原先停用的更新服务已恢复运行，暂停日期已写入" : "已暂停 Windows 更新");
		}
		catch (UnauthorizedAccessException)
		{
			return NativeResult.Failure("没有管理员权限，暂停更新没写进去");
		}
		catch (Exception ex2)
		{
			return NativeResult.Failure("暂停 Windows 更新失败：" + ex2.Message);
		}
	}

	public static bool IsPolicyOff()
	{
		try
		{
			(string, int, int, bool)[] services = Services;
			for (int i = 0; i < services.Length; i++)
			{
				var (text, num, _, _) = services[i];
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text);
				if (registryKey?.GetValue("Start") is int num2 && num2 == num)
				{
					return true;
				}
			}
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU");
			return registryKey2?.GetValue("NoAutoUpdate") is int num3 && num3 == 1;
		}
		catch
		{
			return false;
		}
	}

	public static NativeResult ClearPause()
	{
		try
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings", writable: true))
			{
				string[] pauseValues = PauseValues;
				foreach (string name in pauseValues)
				{
					registryKey?.DeleteValue(name, throwOnMissingValue: false);
				}
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", writable: true))
			{
				registryKey2?.DeleteValue("NoAutoUpdate", throwOnMissingValue: false);
				registryKey2?.DeleteValue("NoAutoRebootWithLoggedOnUsers", throwOnMissingValue: false);
			}
			return new NativeResult(NativeStatus.Ok, "已取消暂停");
		}
		catch (UnauthorizedAccessException)
		{
			return NativeResult.Failure("没有管理员权限，取消暂停没生效");
		}
		catch (Exception ex2)
		{
			return NativeResult.Failure("取消暂停失败：" + ex2.Message);
		}
	}

	public static NativeResult Stop()
	{
		try
		{
			using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", writable: true))
			{
				if (registryKey == null)
				{
					return NativeResult.Failure("写不进更新策略，可能被系统保护挡了");
				}
				registryKey.SetValue("NoAutoUpdate", 1, RegistryValueKind.DWord);
				registryKey.SetValue("NoAutoRebootWithLoggedOnUsers", 1, RegistryValueKind.DWord);
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings", writable: true))
			{
				string[] pauseValues = PauseValues;
				foreach (string name in pauseValues)
				{
					registryKey2?.DeleteValue(name, throwOnMissingValue: false);
				}
			}
			(string, int, int, bool)[] services = Services;
			for (int i = 0; i < services.Length; i++)
			{
				string item = services[i].Item1;
				ScArgs(new string[4] { "config", item, "start=", "disabled" }, 8000);
				using RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + item, writable: true);
				registryKey3?.SetValue("Start", 4, RegistryValueKind.DWord);
				registryKey3?.SetValue("DelayedAutostart", 0, RegistryValueKind.DWord);
			}
			bool flag = false;
			services = Services;
			for (int i = 0; i < services.Length; i++)
			{
				string item2 = services[i].Item1;
				for (int j = 0; j < 2; j++)
				{
					if (WaitSettled(item2, 15000) == ServiceState.Stopped)
					{
						break;
					}
					Sc("stop", item2, 8000);
					if (WaitSettled(item2, 20000) == ServiceState.Stopped)
					{
						break;
					}
					if (j == 1)
					{
						flag = true;
					}
				}
			}
			services = Services;
			for (int i = 0; i < services.Length; i++)
			{
				var (text, num, _, _) = services[i];
				using RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text);
				if (registryKey4?.GetValue("Start") is int num2 && num2 != num)
				{
					using RegistryKey registryKey5 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text, writable: true);
					registryKey5?.SetValue("Start", num, RegistryValueKind.DWord);
				}
			}
			services = Services;
			for (int i = 0; i < services.Length; i++)
			{
				if (Query(services[i].Item1) != ServiceState.Stopped)
				{
					flag = true;
				}
			}
			EnsureGuard();
			return new NativeResult(NativeStatus.Ok, flag ? "已彻底暂停 Windows 更新：策略和启动类型都写好了，还有服务没收尾，等它停完或重启后彻底安静" : "已彻底暂停 Windows 更新：三个更新服务都真的停了、也设成禁用，重启后不会自己回来；要补丁时切回「默认」");
		}
		catch (UnauthorizedAccessException)
		{
			return NativeResult.Failure("没有管理员权限，Windows 更新没动");
		}
		catch (Exception ex2)
		{
			return NativeResult.Failure("停用 Windows 更新失败：" + ex2.Message);
		}
	}

	public static NativeResult Resume()
	{
		try
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings", writable: true))
			{
				string[] pauseValues = PauseValues;
				foreach (string name in pauseValues)
				{
					registryKey?.DeleteValue(name, throwOnMissingValue: false);
				}
			}
			NativeResult result;
			switch (RestoreServices())
			{
			case ServiceState.Running:
				result = new NativeResult(NativeStatus.Ok, "已恢复 Windows 更新：策略清掉，更新服务已经跑起来了");
				break;
			case ServiceState.Stopping:
			case ServiceState.Starting:
				result = new NativeResult(NativeStatus.Ok, "已恢复 Windows 更新：启动类型改回默认了；更新服务还卡在「正在停止」，等它停完或重启就会自己起来");
				break;
			default:
				result = NativeResult.Failure("恢复 Windows 更新失败：启动类型已改回默认，但更新服务没能启动，重启一次再说");
				break;
			}
			return result;
		}
		catch (UnauthorizedAccessException)
		{
			return NativeResult.Failure("没有管理员权限，Windows 更新没动");
		}
		catch (Exception ex2)
		{
			return NativeResult.Failure("恢复 Windows 更新失败：" + ex2.Message);
		}
	}

	private static ServiceState RestoreServices()
	{
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", writable: true))
		{
			registryKey?.DeleteValue("NoAutoUpdate", throwOnMissingValue: false);
			registryKey?.DeleteValue("NoAutoRebootWithLoggedOnUsers", throwOnMissingValue: false);
		}
		using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", writable: true))
		{
			if (registryKey2 != null && registryKey2.ValueCount == 0 && registryKey2.SubKeyCount == 0)
			{
				Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", throwOnMissingSubKey: false);
			}
		}
		(string, int, int, bool)[] services = Services;
		for (int i = 0; i < services.Length; i++)
		{
			var (text, _, num, flag) = services[i];
			ScArgs(new string[4]
			{
				"config",
				text,
				"start=",
				flag ? "delayed-auto" : ((num == 3) ? "demand" : "auto")
			}, 8000);
			using RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text, writable: true);
			registryKey3?.SetValue("Start", num, RegistryValueKind.DWord);
			registryKey3?.SetValue("DelayedAutostart", flag ? 1 : 0, RegistryValueKind.DWord);
		}
		ServiceState serviceState = WaitSettled("wuauserv", 30000);
		if (serviceState == ServiceState.Stopped)
		{
			Sc("start", "wuauserv", 8000);
			serviceState = WaitSettled("wuauserv", 20000);
		}
		if (Query("UsoSvc") != ServiceState.Running)
		{
			Sc("start", "UsoSvc", 8000);
		}
		RemoveGuard();
		return serviceState;
	}

	private static ServiceState WaitSettled(string name, int maxMs)
	{
		long num = Environment.TickCount64 + maxMs;
		ServiceState serviceState = Query(name);
		while ((serviceState == ServiceState.Unknown || serviceState == ServiceState.Stopping || serviceState == ServiceState.Starting) && Environment.TickCount64 < num)
		{
			Thread.Sleep(1500);
			serviceState = Query(name);
		}
		return serviceState;
	}

	private static void Sc(string verb, string name, int waitMs)
	{
		ScArgs(new string[2] { verb, name }, waitMs);
	}

	private static void ScArgs(string[] args, int waitMs)
	{
		RunTool("sc.exe", args, waitMs);
	}

	private static void EnsureGuard()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "YingLongToolbox", "update-hold.cmd");
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			List<string> list = new List<string> { "@echo off" };
			list.AddRange(Services.Select(((string Name, int Off, int On, bool DelayOn) s) => "sc stop " + s.Name));
			list.AddRange(Services.Select(((string Name, int Off, int On, bool DelayOn) s) => "sc config " + s.Name + " start= disabled"));
			list.AddRange(Services.Select(((string Name, int Off, int On, bool DelayOn) s) => "reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + s.Name + "\" /v DelayedAutostart /t REG_DWORD /d 0 /f"));
			list.AddRange(Services.Select(((string Name, int Off, int On, bool DelayOn) s) => "reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + s.Name + "\" /v Start /t REG_DWORD /d 4 /f"));
			File.WriteAllLines(text, list);
		}
		catch
		{
			return;
		}
		RunTool("schtasks.exe", new string[12]
		{
			"/create",
			"/tn",
			"\\YingLongToolbox-UpdateHold",
			"/tr",
			"\"" + text + "\"",
			"/sc",
			"onstart",
			"/ru",
			"SYSTEM",
			"/rl",
			"HIGHEST",
			"/f"
		}, 15000);
	}

	private static void RemoveGuard()
	{
		RunTool("schtasks.exe", new string[4] { "/delete", "/tn", "\\YingLongToolbox-UpdateHold", "/f" }, 10000);
		try
		{
			File.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "YingLongToolbox", "update-hold.cmd"));
		}
		catch
		{
		}
	}

	private static void RunTool(string tool, string[] args, int waitMs)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(tool)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			};
			foreach (string item in args)
			{
				processStartInfo.ArgumentList.Add(item);
			}
			using Process process = Process.Start(processStartInfo);
			process?.WaitForExit(waitMs);
		}
		catch
		{
		}
	}

	private static ServiceState Query(string name)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo("sc.exe")
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				ArgumentList = { "query", name }
			});
			if (process == null)
			{
				return ServiceState.Unknown;
			}
			string input = process.StandardOutput.ReadToEnd();
			process.WaitForExit(4000);
			Match match = Regex.Match(input, "STATE\\s*:\\s*\\d+\\s+(\\w+)");
			if (!match.Success)
			{
				return ServiceState.Unknown;
			}
			return match.Groups[1].Value.ToUpperInvariant() switch
			{
				"RUNNING" => ServiceState.Running, 
				"STOPPED" => ServiceState.Stopped, 
				"STOP_PENDING" => ServiceState.Stopping, 
				"START_PENDING" => ServiceState.Starting, 
				_ => ServiceState.Unknown, 
			};
		}
		catch
		{
			return ServiceState.Unknown;
		}
	}
}
