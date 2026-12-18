using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class TrayIconAssets
{
	private static readonly string Root = Path.Combine(AppContext.BaseDirectory, "Assets", "tray");

	private static readonly Color AutoLight = Color.FromArgb(27, 27, 31);

	private static readonly Color AutoDark = Color.White;

	private static bool? _lightTaskbar;

	public static bool LightTaskbar
	{
		get
		{
			bool valueOrDefault = _lightTaskbar == true;
			if (!_lightTaskbar.HasValue)
			{
				valueOrDefault = ReadSystemUsesLightTheme();
				_lightTaskbar = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	public static Color CurrentColor
	{
		get
		{
			AppSettings current = SettingsService.Current;
			if (current.TrayIconCustomColor && TryParseColor(current.TrayIconColor, out var color))
			{
				return EnsureVisible(color, LightTaskbar);
			}
			if (!LightTaskbar)
			{
				return AutoDark;
			}
			return AutoLight;
		}
	}

	public static string? AppIconPath => PathFor("app");

	public static void RefreshTheme()
	{
		_lightTaskbar = ReadSystemUsesLightTheme();
	}

	public static string? PathFor(string key)
	{
		if (!string.Equals(key, "app", StringComparison.OrdinalIgnoreCase))
		{
			string text = TrayIconFactory.Ensure(key, CurrentColor);
			if (text != null)
			{
				return text;
			}
		}
		string text2 = Path.Combine(Path.Combine(Root, LightTaskbar ? "light" : "dark"), key + ".ico");
		if (File.Exists(text2))
		{
			return text2;
		}
		string text3 = Path.Combine(Root, key + ".ico");
		if (!File.Exists(text3))
		{
			return null;
		}
		return text3;
	}

	private static Color EnsureVisible(Color color, bool lightTaskbar)
	{
		double val = (lightTaskbar ? 0.87 : 0.014);
		Color color2 = (lightTaskbar ? Color.FromArgb(255, 0, 0, 0) : Color.FromArgb(255, 255, 255));
		Color color3 = color;
		for (int i = 0; i < 12; i++)
		{
			double val2 = RelativeLuminance(color3);
			if ((Math.Max(val2, val) + 0.05) / (Math.Min(val2, val) + 0.05) >= 3.0)
			{
				break;
			}
			color3 = Color.FromArgb(255, (byte)((color3.R * 3 + color2.R) / 4), (byte)((color3.G * 3 + color2.G) / 4), (byte)((color3.B * 3 + color2.B) / 4));
		}
		return color3;
	}

	private static double RelativeLuminance(Color c)
	{
		return 0.2126 * Ch(c.R) + 0.7152 * Ch(c.G) + 0.0722 * Ch(c.B);
		static double Ch(byte v)
		{
			double num = (double)(int)v / 255.0;
			if (!(num <= 0.03928))
			{
				return Math.Pow((num + 0.055) / 1.055, 2.4);
			}
			return num / 12.92;
		}
	}

	public static bool TryParseColor(string? text, out Color color)
	{
		color = AutoDark;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = text.Trim().TrimStart('#');
		if (text2.Length != 6 || !int.TryParse(text2, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		color = Color.FromArgb(255, (result >> 16) & 0xFF, (result >> 8) & 0xFF, result & 0xFF);
		return true;
	}

	public static string FormatColor(Color color)
	{
		return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
	}

	private static bool ReadSystemUsesLightTheme()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
			if (registryKey?.GetValue("SystemUsesLightTheme") is int num)
			{
				return num != 0;
			}
		}
		catch
		{
		}
		return false;
	}
}
