using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using YingLong.Shell.Models;

namespace YingLong.Shell.Services;

internal static class SettingsService
{
	internal static readonly string FolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox");

	internal static readonly string FilePath = Path.Combine(FolderPath, "settings.json");

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.Never
	};

	private static AppSettings? _cached;

	public static IReadOnlyList<ToolAction> TrayCandidates { get; } = ToolAction.Groups[0].Items.Concat(ToolAction.Groups[1].Items).ToList();

	public static IReadOnlyList<string> CandidateKeys { get; } = TrayCandidates.Select((ToolAction action) => action.Key).ToList();

	public static AppSettings Current => _cached ?? (_cached = Load());

	public static IReadOnlyList<ToolAction> VisibleActions => TrayCandidates.Where((ToolAction action) => IsVisibleInTray(action.Key)).ToList();

	public static bool IsVisibleInTray(string key)
	{
		if (Current.TrayActions.Count != 0)
		{
			return Current.TrayActions.Contains(key);
		}
		return true;
	}

	public static void SetTrayEnabled(bool enabled)
	{
		Current.TrayEnabled = enabled;
		Save();
	}

	public static void SetMaterial(string key)
	{
		Current.Material = key;
		Save();
	}

	public static void SetTheme(string theme)
	{
		Current.Theme = theme;
		Save();
	}

	public static string NavPlacement => NormalizeNavPlacement(Current.NavPlacement);

	public static string NormalizeNavPlacement(string? placement)
	{
		return placement switch
		{
			"top" => "top", 
			"menu" => "menu", 
			_ => "left", 
		};
	}

	public static void SetNavPlacement(string placement)
	{
		Current.NavPlacement = NormalizeNavPlacement(placement);
		Save();
	}

	public static string NavSize => NormalizeNavSize(Current.NavSize);

	public static string NormalizeNavSize(string? size)
	{
		return size switch
		{
			"large" => "large", 
			"custom" => "custom", 
			_ => "standard", 
		};
	}

	public static void SetNavSize(string size)
	{
		Current.NavSize = NormalizeNavSize(size);
		Save();
	}

	public static double NavCustomScale => NormalizeNavCustomScale(Current.NavCustomScale);

	public static double NormalizeNavCustomScale(double scale)
	{
		if (double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0.0)
		{
			return 1.3;
		}
		return Math.Clamp(Math.Round(scale * 100.0) / 100.0, 1.0, 2.5);
	}

	public static void SetNavCustomScale(double scale)
	{
		Current.NavCustomScale = NormalizeNavCustomScale(scale);
		Save();
	}

	public static void SetTint(bool useCustomTint, string tintColor, double tintOpacity, double luminosityOpacity)
	{
		Current.UseCustomTint = useCustomTint;
		Current.TintColor = tintColor;
		Current.TintOpacity = Math.Clamp(tintOpacity, 0.0, 1.0);
		Current.LuminosityOpacity = Math.Clamp(luminosityOpacity, 0.0, 1.0);
		Save();
	}

	public static void SetIntegrated(bool integrated)
	{
		Current.Integrated = integrated;
		Save();
	}

	public static void SetWindowScale(double scale)
	{
		Current.WindowScale = Math.Clamp(scale, 0.8, 1.3);
		Save();
	}

	public static void SetTypography(string fontFamily, string weightLevel)
	{
		Current.FontFamily = fontFamily ?? string.Empty;
		Current.FontWeightLevel = weightLevel;
		Save();
	}

	public static void SetAutoStart(bool enabled, bool startHidden)
	{
		Current.AutoStart = enabled;
		Current.StartHidden = startHidden;
		Save();
	}

	public static void SetLanguage(string code)
	{
		Current.Language = code;
		Save();
	}

	public static void SetTrayIconColor(bool useCustom, string color)
	{
		Current.TrayIconCustomColor = useCustom;
		if (!string.IsNullOrWhiteSpace(color))
		{
			Current.TrayIconColor = color;
		}
		Save();
	}

	public static void SetAutoRestorePoint(bool enabled)
	{
		Current.AutoRestorePoint = enabled;
		Save();
	}

	public static void SetMaintenance(bool enabled, int intervalDays, bool flushDns, bool repairIcons)
	{
		Current.MaintenanceEnabled = enabled;
		Current.MaintenanceIntervalDays = ((intervalDays <= 0) ? 7 : intervalDays);
		Current.MaintenanceFlushDns = flushDns;
		Current.MaintenanceRepairIcons = repairIcons;
		Save();
	}

	public static void MarkMaintenanceRan(DateTime utc)
	{
		Current.LastMaintenanceUtc = utc.ToString("o");
		Save();
	}

	public static void SetPaletteMemory(string query, string key)
	{
		Current.PaletteLastQuery = query ?? string.Empty;
		Current.PaletteLastKey = key ?? string.Empty;
		Save();
	}

	public static void SetHotkey(string actionKey, string? combo)
	{
		if (string.IsNullOrWhiteSpace(combo))
		{
			Current.Hotkeys.Remove(actionKey);
		}
		else
		{
			Current.Hotkeys[actionKey] = combo;
		}
		Save();
	}

	public static string GetHotkey(string actionKey)
	{
		if (!Current.Hotkeys.TryGetValue(actionKey, out string value))
		{
			return "";
		}
		return value;
	}

	public static void SetActionVisible(string key, bool visible)
	{
		List<string> trayActions = Current.TrayActions;
		if (trayActions.Count == 0)
		{
			trayActions.AddRange(CandidateKeys);
		}
		if (visible && !trayActions.Contains(key))
		{
			trayActions.Add(key);
		}
		else if (!visible)
		{
			trayActions.Remove(key);
		}
		Save();
	}

	public static string ExportTo(string path)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(path, JsonSerializer.Serialize(Current, JsonOptions));
			return string.Empty;
		}
		catch (Exception ex)
		{
			return "写不进这个位置：" + ex.Message;
		}
	}

	public static string ImportFrom(string path)
	{
		try
		{
			AppSettings appSettings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), JsonOptions);
			if (appSettings == null)
			{
				return "这个文件不是应龙工具箱的配置";
			}
			if (appSettings.Hotkeys == null)
			{
				appSettings.Hotkeys = new Dictionary<string, string>();
			}
			appSettings.TrayActions = (appSettings.TrayActions ?? new List<string>()).Where(CandidateKeys.Contains).Distinct().ToList();
			_cached = appSettings;
			Save();
			return string.Empty;
		}
		catch (Exception ex)
		{
			return "读不了这个文件：" + ex.Message;
		}
	}

	private static AppSettings Load()
	{
		try
		{
			if (File.Exists(FilePath))
			{
				AppSettings appSettings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath), JsonOptions);
				if (appSettings != null)
				{
					appSettings.TrayActions = appSettings.TrayActions.Where(CandidateKeys.Contains).Distinct().ToList();
					return appSettings;
				}
			}
		}
		catch
		{
		}
		return new AppSettings();
	}

	private static void Save()
	{
		try
		{
			Directory.CreateDirectory(FolderPath);
			MergeLastMaintenanceFromDisk();
			File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, JsonOptions));
		}
		catch
		{
		}
	}

	private static void MergeLastMaintenanceFromDisk()
	{
		try
		{
			if (!File.Exists(FilePath))
			{
				return;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(FilePath));
			if (jsonDocument.RootElement.TryGetProperty("LastMaintenanceUtc", out var value) && value.ValueKind == JsonValueKind.String)
			{
				string text = value.GetString() ?? string.Empty;
				if (text.Length > 0)
				{
					RefreshLastMaintenance(text);
				}
			}
		}
		catch
		{
		}
	}

	public static void RefreshLastMaintenance(string utc)
	{
		DateTime? dateTime = ParseUtc(utc);
		if (dateTime.HasValue)
		{
			DateTime? dateTime2 = ParseUtc(Current.LastMaintenanceUtc);
			if (!dateTime2.HasValue || dateTime.Value > dateTime2.Value)
			{
				Current.LastMaintenanceUtc = utc;
			}
		}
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
}
