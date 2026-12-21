using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace YingLong.Shell.Services;

/// <summary>
/// 官方 WinUI 3 主题资源统一入口（参照图吧工具箱的 ThemeColors 探针做法）。
/// 不再自行编写浅/深配色，而是让 XAML 原生的 ThemeResource 解析器读取
/// WinUI 3 自带的主题资源：浅色、深色、强调色、高对比均由系统主题决定。
/// </summary>
internal static class OfficialTheme
{
	private const string ProbeNamespace = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";

	private static readonly Dictionary<string, Border> BrushProbes = new Dictionary<string, Border>();

	private static readonly Dictionary<string, Border> ColorProbes = new Dictionary<string, Border>();

	private static readonly HashSet<string> MissingLogged = new HashSet<string>();

	/// <summary>
	/// 清理旧版 App.xbf 里遗留的卡片描边/卡片底色覆盖，避免它们盖住
	/// WinUI 3 官方 CardBackgroundFillColorDefaultBrush / CardStrokeColorDefaultBrush。
	/// 只在 App 初始化完成后调用一次。
	/// </summary>
	public static void RemoveLegacyAppOverrides()
	{
		try
		{
			if (Application.Current == null)
			{
				return;
			}
			ResourceDictionary resources = Application.Current.Resources;
			foreach (string themeKey in new[] { "Default", "Dark", "Light" })
			{
				if (resources.ThemeDictionaries.TryGetValue(themeKey, out object? value) && value is ResourceDictionary themeDict)
				{
					themeDict.Remove("CardBackgroundFillColorDefaultBrush");
					themeDict.Remove("CardStrokeColorDefaultBrush");
				}
			}
		}
		catch
		{
		}
	}

	public static Brush Brush(bool dark, string key, string? fallbackKey = null)
	{
		if (TryBrush(dark, key, out Brush? brush) && brush != null)
		{
			return brush;
		}
		if (!string.IsNullOrEmpty(fallbackKey) && TryBrush(dark, fallbackKey!, out brush) && brush != null)
		{
			return brush;
		}
		LogMissing(dark, key, fallbackKey);
		return new SolidColorBrush(Microsoft.UI.Colors.Transparent);
	}

	public static Color Color(bool dark, string key, string? fallbackKey = null)
	{
		if (TryColor(dark, key, out Color color))
		{
			return color;
		}
		if (!string.IsNullOrEmpty(fallbackKey) && TryColor(dark, fallbackKey!, out color))
		{
			return color;
		}
		LogMissing(dark, key, fallbackKey);
		return Microsoft.UI.Colors.Transparent;
	}

	private static bool TryBrush(bool dark, string key, out Brush? brush)
	{
		if (key.EndsWith("Brush", StringComparison.Ordinal))
		{
			if (TryBrushProbe(dark, key, out brush))
			{
				return true;
			}
		}
		if (TryColor(dark, key, out Color color))
		{
			brush = new SolidColorBrush(color);
			return true;
		}
		brush = null;
		return false;
	}

	private static bool TryColor(bool dark, string key, out Color color)
	{
		if (key.EndsWith("Brush", StringComparison.Ordinal))
		{
			if (TryBrushProbe(dark, key, out Brush? brush) && brush is SolidColorBrush solid)
			{
				color = solid.Color;
				return true;
			}
			color = default;
			return false;
		}
		return TryColorProbe(dark, key, out color);
	}

	private static bool TryBrushProbe(bool dark, string key, out Brush? brush)
	{
		try
		{
			string cacheKey = (dark ? "D|" : "L|") + key;
			if (!BrushProbes.TryGetValue(cacheKey, out Border? probe))
			{
				probe = (Border)XamlReader.Load(
					$"<Border xmlns='{ProbeNamespace}' Background='{{ThemeResource {key}}}' />");
				BrushProbes[cacheKey] = probe;
			}
			probe.RequestedTheme = dark ? ElementTheme.Dark : ElementTheme.Light;
			brush = probe.Background;
			return brush != null;
		}
		catch
		{
			brush = null;
			return false;
		}
	}

	private static bool TryColorProbe(bool dark, string key, out Color color)
	{
		try
		{
			string cacheKey = (dark ? "D|" : "L|") + key;
			if (!ColorProbes.TryGetValue(cacheKey, out Border? probe))
			{
				probe = (Border)XamlReader.Load(
					$"<Border xmlns='{ProbeNamespace}'><Border.Background><SolidColorBrush Color='{{ThemeResource {key}}}' /></Border.Background></Border>");
				ColorProbes[cacheKey] = probe;
			}
			probe.RequestedTheme = dark ? ElementTheme.Dark : ElementTheme.Light;
			if (probe.Background is SolidColorBrush solid)
			{
				color = solid.Color;
				return true;
			}
			color = default;
			return false;
		}
		catch
		{
			color = default;
			return false;
		}
	}

	private static void LogMissing(bool dark, string key, string? fallbackKey)
	{
		string marker = (dark ? "dark:" : "light:") + key + "|" + fallbackKey;
		if (!MissingLogged.Add(marker))
		{
			return;
		}
		try
		{
			string path = Path.Combine(Path.GetTempPath(), "yl-theme-missing.log");
			File.AppendAllText(path, DateTime.Now.ToString("s") + " " + marker + Environment.NewLine);
		}
		catch
		{
		}
	}
}