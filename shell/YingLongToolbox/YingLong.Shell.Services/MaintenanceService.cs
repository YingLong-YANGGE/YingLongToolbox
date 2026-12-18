using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YingLong.Shell.Services;

internal static class MaintenanceService
{
	private static readonly TimeSpan TickInterval = TimeSpan.FromMinutes(30L);

	private static readonly TimeSpan WatchInterval = TimeSpan.FromMinutes(5L);

	private static Timer? _timer;

	private static Timer? _watch;

	private static string _lastSeenUtc = string.Empty;

	private static bool InServiceMode
	{
		get
		{
			if (ServiceLink.ServicePresent)
			{
				return ServiceLink.IsConnected;
			}
			return false;
		}
	}

	public static void Start()
	{
		if (_timer != null || _watch != null)
		{
			return;
		}
		_lastSeenUtc = ReadLastRunUtc();
		if (InServiceMode)
		{
			_watch = new Timer((object? _) =>
			{
				WatchServiceRun();
			}, null, WatchInterval, WatchInterval);
		}
		else
		{
			_timer = new Timer((object? _) =>
			{
				_ = TickAsync();
			}, null, TimeSpan.FromSeconds(30L), TickInterval);
		}
	}

	public static bool IsDue(AppSettings settings)
	{
		if (!settings.MaintenanceEnabled)
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(settings.LastMaintenanceUtc))
		{
			return true;
		}
		if (!DateTime.TryParse(settings.LastMaintenanceUtc, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return true;
		}
		int days = ((settings.MaintenanceIntervalDays <= 0) ? 7 : settings.MaintenanceIntervalDays);
		return DateTime.UtcNow - result >= TimeSpan.FromDays(days);
	}

	public static bool HasAnyAction(AppSettings settings)
	{
		if (!settings.MaintenanceFlushDns)
		{
			return settings.MaintenanceRepairIcons;
		}
		return true;
	}

	public static async Task<string> RunAsync(bool manual)
	{
		AppSettings settings = SettingsService.Current;
		if (!HasAnyAction(settings))
		{
			return Localization.T("没有勾选任何维护项，这次跳过");
		}
		if (InServiceMode)
		{
			MaintenanceReport maintenanceReport = await Task.Run(() => ServiceLink.RunMaintenance());
			if ((object)maintenanceReport != null)
			{
				if (maintenanceReport.LastUtc.Length > 0)
				{
					_lastSeenUtc = maintenanceReport.LastUtc;
					SettingsService.RefreshLastMaintenance(maintenanceReport.LastUtc);
				}
				if (!maintenanceReport.Ok)
				{
					return (maintenanceReport.Detail.Length > 0) ? maintenanceReport.Detail : Localization.T("功能层没能执行这次维护");
				}
				return Summarize(manual, maintenanceReport.FlushDns, maintenanceReport.RepairIcons, settings);
			}
		}
		List<string> done = new List<string>();
		if (settings.MaintenanceFlushDns)
		{
			NativeResult nativeResult = await Task.Run(() => NativeCore.Execute("flush-dns"));
			done.Add(Localization.T("刷新 DNS 缓存") + (nativeResult.IsOk ? "" : Localization.T("（失败）")));
		}
		if (settings.MaintenanceRepairIcons)
		{
			NativeResult nativeResult2 = await Task.Run(() => NativeCore.RepairShellIcons(shellIcons: true, trayIcons: true));
			done.Add(Localization.T("修复图标缓存") + (nativeResult2.IsOk ? "" : Localization.T("（失败）")));
		}
		SettingsService.MarkMaintenanceRan(DateTime.UtcNow);
		return Finish(manual, done);
	}

	private static string Summarize(bool manual, bool flushDns, bool repairIcons, AppSettings settings)
	{
		List<string> list = new List<string>();
		if (settings.MaintenanceFlushDns)
		{
			list.Add(Localization.T("刷新 DNS 缓存") + (flushDns ? "" : Localization.T("（失败）")));
		}
		if (settings.MaintenanceRepairIcons)
		{
			list.Add(Localization.T("修复图标缓存") + (repairIcons ? "" : Localization.T("（失败）")));
		}
		return Finish(manual, list);
	}

	private static string Finish(bool manual, List<string> done)
	{
		string text = string.Join(Localization.T("、"), done);
		return Localization.Fmt(manual ? "已手动维护：{0}" : "已自动维护：{0}", text);
	}

	private static async Task TickAsync()
	{
		try
		{
			AppSettings current = SettingsService.Current;
			if (IsDue(current) && HasAnyAction(current))
			{
				string text = await RunAsync(manual: false);
				TrayCoordinator.NotifyAny(Localization.T("自动维护"), text);
			}
		}
		catch
		{
		}
	}

	private static void WatchServiceRun()
	{
		try
		{
			string text = ReadLastRunUtc();
			if (text.Length != 0 && !string.Equals(text, _lastSeenUtc, StringComparison.Ordinal))
			{
				_lastSeenUtc = text;
				SettingsService.RefreshLastMaintenance(text);
				TrayCoordinator.NotifyAny(Localization.T("自动维护"), Localization.Fmt("维护已在后台完成（{0}）", DescribeUtc(text)));
			}
		}
		catch
		{
		}
	}

	public static string ReadLastRunUtc()
	{
		try
		{
			string filePath = SettingsService.FilePath;
			if (!File.Exists(filePath))
			{
				return string.Empty;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(filePath));
			JsonElement value;
			return (jsonDocument.RootElement.TryGetProperty("LastMaintenanceUtc", out value) && value.ValueKind == JsonValueKind.String) ? (value.GetString() ?? string.Empty) : string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static string DescribeUtc(string utc)
	{
		if (string.IsNullOrWhiteSpace(utc) || !DateTime.TryParse(utc, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return string.Empty;
		}
		return result.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
	}
}
