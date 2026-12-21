using System;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class ThemeService
{
	public static Windows.UI.Color AccentColor(bool light)
	{
		string text = SettingsService.AccentColor.TrimStart('#');
		byte r = 217, g = 178, b = 108;
		if (text.Length == 6 && byte.TryParse(text.Substring(0, 2), System.Globalization.NumberStyles.HexNumber, null, out byte pr) && byte.TryParse(text.Substring(2, 2), System.Globalization.NumberStyles.HexNumber, null, out byte pg) && byte.TryParse(text.Substring(4, 2), System.Globalization.NumberStyles.HexNumber, null, out byte pb))
		{
			r = pr;
			g = pg;
			b = pb;
		}
		if (light)
		{
			r = (byte)Math.Round(r * 0.78);
			g = (byte)Math.Round(g * 0.78);
			b = (byte)Math.Round(b * 0.78);
		}
		return Windows.UI.Color.FromArgb(255, r, g, b);
	}

	public static Microsoft.UI.Xaml.Media.SolidColorBrush AccentBrush(bool light)
	{
		return new Microsoft.UI.Xaml.Media.SolidColorBrush(AccentColor(light));
	}

	public static bool IsLight(string? theme = null)
	{
		string text = theme ?? SettingsService.Current.Theme;
		if (!(text == "light"))
		{
			if (text == "dark")
			{
				return false;
			}
			return SystemUsesLight();
		}
		return true;
	}

	public static ElementTheme Element(string? theme = null)
	{
		string text = theme ?? SettingsService.Current.Theme;
		if (!(text == "light"))
		{
			if (text == "dark")
			{
				return ElementTheme.Dark;
			}
			return ElementTheme.Default;
		}
		return ElementTheme.Light;
	}

	public static string BrandGlyphFileName(bool light)
	{
		return light ? "app-icon-glyph-black.png" : "app-icon-glyph-white.png";
	}

	public static Uri BrandGlyphUri(bool light)
	{
		return new Uri("ms-appx:///Assets/" + BrandGlyphFileName(light));
	}

	public static string BrandGlyphFilePath(bool light)
	{
		return Path.Combine(AppContext.BaseDirectory, "Assets", BrandGlyphFileName(light));
	}

	private static bool SystemUsesLight()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
			return registryKey?.GetValue("AppsUseLightTheme") is int num && num != 0;
		}
		catch
		{
			return false;
		}
	}
}
