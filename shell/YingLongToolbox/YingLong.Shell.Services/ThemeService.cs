using System;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class ThemeService
{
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
