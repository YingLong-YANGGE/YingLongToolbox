using System;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

namespace YingLong.Service;

internal static class Maintenance
{
	internal sealed record Spec(bool Enabled, int Days, bool FlushDns, bool RepairIcons, DateTime? Last)
	{
		public bool HasAnyAction
		{
			get
			{
				if (!FlushDns)
				{
					return RepairIcons;
				}
				return true;
			}
		}
	}

	public sealed record Outcome(bool Ok, bool FlushDns, bool RepairIcons, string LastUtc, string Message);

	private static readonly TimeSpan TickInterval = TimeSpan.FromMinutes(30L);

	private static readonly TimeSpan FirstDelay = TimeSpan.FromSeconds(20L);

	private static Timer? _timer;

	private static string SettingsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox", "settings.json");

	public static void Start()
	{
		if (_timer == null)
		{
			_timer = new Timer((object? _) =>
			{
				Tick();
			}, null, FirstDelay, TickInterval);
			Log.Write("维护计时器已启动（功能层内）");
		}
	}

	public static void Stop()
	{
		_timer?.Dispose();
		_timer = null;
	}

	private static void Tick()
	{
		try
		{
			Spec spec = ReadSpec();
			if ((object)spec != null && spec.Enabled && spec.HasAnyAction && IsDue(spec))
			{
				Outcome outcome = RunNow();
				Log.Write("自动维护：" + outcome.Message);
			}
		}
		catch (Exception ex)
		{
			Log.Write("自动维护失败：" + ex.Message);
		}
	}

	private static bool IsDue(Spec spec)
	{
		if (!spec.Last.HasValue)
		{
			return true;
		}
		int days = ((spec.Days <= 0) ? 7 : spec.Days);
		return DateTime.UtcNow - spec.Last.Value >= TimeSpan.FromDays(days);
	}

	public static Outcome RunNow()
	{
		Spec spec = ReadSpec();
		if ((object)spec == null)
		{
			return new Outcome(Ok: false, FlushDns: false, RepairIcons: false, "", "读不到配置文件");
		}
		if (!spec.HasAnyAction)
		{
			return new Outcome(Ok: false, FlushDns: false, RepairIcons: false, "", "没有勾选任何维护项");
		}
		bool flag = spec.FlushDns && CoreLink.Execute("flush-dns").Status == 0;
		bool flag2 = spec.RepairIcons && CoreLink.Execute("repair-icons").Status == 0;
		DateTime utcNow = DateTime.UtcNow;
		WriteLastRun(utcNow);
		return new Outcome(Ok: true, flag, flag2, FormatUtc(utcNow), $"刷新DNS={flag} 修图标={flag2}");
	}

	internal static Spec? ReadSpec()
	{
		try
		{
			if (!File.Exists(SettingsPath))
			{
				return null;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(SettingsPath));
			JsonElement rootElement = jsonDocument.RootElement;
			return new Spec(Bool(rootElement, "MaintenanceEnabled", fallback: false), Int(rootElement, "MaintenanceIntervalDays", 7), Bool(rootElement, "MaintenanceFlushDns", fallback: true), Bool(rootElement, "MaintenanceRepairIcons", fallback: false), ParseUtc(String(rootElement, "LastMaintenanceUtc")));
		}
		catch (Exception ex)
		{
			Log.Write("读维护配置失败：" + ex.Message);
			return null;
		}
	}

	private static bool Bool(JsonElement root, string name, bool fallback)
	{
		if (!root.TryGetProperty(name, out var value) || (value.ValueKind != JsonValueKind.True && value.ValueKind != JsonValueKind.False))
		{
			return fallback;
		}
		return value.GetBoolean();
	}

	private static int Int(JsonElement root, string name, int fallback)
	{
		if (!root.TryGetProperty(name, out var value) || !value.TryGetInt32(out var value2))
		{
			return fallback;
		}
		return value2;
	}

	private static string String(JsonElement root, string name)
	{
		if (!root.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return string.Empty;
		}
		return value.GetString() ?? string.Empty;
	}

	private static DateTime? ParseUtc(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		if (!DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return result;
	}

	private static string FormatUtc(DateTime value)
	{
		return value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
	}

	private static void WriteLastRun(DateTime utc)
	{
		try
		{
			if (File.Exists(SettingsPath) && JsonNode.Parse(File.ReadAllText(SettingsPath)) is JsonObject jsonObject)
			{
				jsonObject["LastMaintenanceUtc"] = FormatUtc(utc);
				File.WriteAllText(SettingsPath, jsonObject.ToJsonString(new JsonSerializerOptions
				{
					WriteIndented = true
				}));
			}
		}
		catch (Exception ex)
		{
			Log.Write("写维护时间失败：" + ex.Message);
		}
	}
}
