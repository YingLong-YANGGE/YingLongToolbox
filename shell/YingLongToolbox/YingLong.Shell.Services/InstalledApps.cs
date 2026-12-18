using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class InstalledApps
{
	private const string UninstallKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall";

	private static readonly string[] PatchPrefixes = new string[4] { "KB", "Update for", "Security Update", "Hotfix" };

	public static IReadOnlyList<InstalledApp> Scan()
	{
		List<InstalledApp> list = new List<InstalledApp>();
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Collect(list, seen, RegistryHive.LocalMachine, RegistryView.Registry64, machineWide: true);
		Collect(list, seen, RegistryHive.LocalMachine, RegistryView.Registry32, machineWide: true);
		Collect(list, seen, RegistryHive.CurrentUser, RegistryView.Registry64, machineWide: false);
		return list.OrderBy((InstalledApp a) => a.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
	}

	private static void Collect(List<InstalledApp> list, HashSet<string> seen, RegistryHive hive, RegistryView view, bool machineWide)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, view);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall");
			if (registryKey2 == null)
			{
				return;
			}
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				try
				{
					using RegistryKey registryKey3 = registryKey2.OpenSubKey(name);
					if (registryKey3 != null && TryRead(registryKey3, machineWide, out InstalledApp app) && seen.Add(app.Name + "|" + app.Version))
					{
						list.Add(app);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static bool TryRead(RegistryKey sub, bool machineWide, out InstalledApp app)
	{
		app = null;
		string text = (sub.GetValue("DisplayName") as string)?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (sub.GetValue("SystemComponent") is int num && num == 1)
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(sub.GetValue("ParentKeyName") as string))
		{
			return false;
		}
		if (sub.GetValue("ReleaseType") is string { Length: >0 })
		{
			return false;
		}
		string[] patchPrefixes = PatchPrefixes;
		foreach (string value in patchPrefixes)
		{
			if (text.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		string version = (sub.GetValue("DisplayVersion") as string)?.Trim() ?? string.Empty;
		string publisher = (sub.GetValue("Publisher") as string)?.Trim() ?? string.Empty;
		string installDate = FormatDate(sub.GetValue("InstallDate") as string);
		long sizeKb = ((sub.GetValue("EstimatedSize") is int num2 && num2 > 0) ? num2 : 0);
		app = new InstalledApp(text, version, publisher, installDate, sizeKb, machineWide);
		return true;
	}

	private static string FormatDate(string? raw)
	{
		if (raw != null && raw.Length == 8 && DateTime.TryParseExact(raw, "yyyyMMdd", null, DateTimeStyles.None, out var result))
		{
			return result.ToString("yyyy-MM-dd");
		}
		return "—";
	}
}
