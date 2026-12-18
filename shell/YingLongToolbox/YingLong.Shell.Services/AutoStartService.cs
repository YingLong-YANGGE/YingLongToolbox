using System;
using System.IO;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class AutoStartService
{
	private const string RunKeyPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string ValueName = "YingLongToolbox";

	private const string HiddenArgument = "--hidden";

	public static string ExecutablePath
	{
		get
		{
			string processPath = Environment.ProcessPath;
			if (!string.IsNullOrEmpty(processPath))
			{
				return processPath;
			}
			return string.Empty;
		}
	}

	public static bool IsEnabled()
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: false);
		return registryKey?.GetValue("YingLongToolbox") is string text && text.Length > 0;
	}

	public static string CurrentCommand()
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: false);
		return (registryKey?.GetValue("YingLongToolbox") as string) ?? string.Empty;
	}

	public static bool Matches(bool startHidden)
	{
		string text = CurrentCommand();
		if (text.Length == 0)
		{
			return false;
		}
		string b = BuildCommand(startHidden);
		return string.Equals(text, b, StringComparison.OrdinalIgnoreCase);
	}

	public static bool Apply(bool enabled, bool startHidden, string? path = null)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
			if (registryKey == null)
			{
				return false;
			}
			if (enabled)
			{
				string path2 = (string.IsNullOrEmpty(path) ? ExecutablePath : path);
				if (string.IsNullOrEmpty(path) && IsBuildOutputPath(path2) && TryParse(CurrentCommand(), out string path3, out bool _) && File.Exists(path3))
				{
					path2 = path3;
				}
				registryKey.SetValue("YingLongToolbox", BuildCommand(path2, startHidden), RegistryValueKind.String);
			}
			else if (registryKey.GetValue("YingLongToolbox") != null)
			{
				registryKey.DeleteValue("YingLongToolbox", throwOnMissingValue: false);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static void RefreshIfEnabled(bool startHidden)
	{
		if (!IsEnabled())
		{
			return;
		}
		string executablePath = ExecutablePath;
		if (executablePath.Length == 0 || IsBuildOutputPath(executablePath))
		{
			return;
		}
		if (TryParse(CurrentCommand(), out string path, out bool startHidden2) && File.Exists(path))
		{
			if (startHidden2 != startHidden)
			{
				Apply(enabled: true, startHidden, path);
			}
		}
		else
		{
			Apply(enabled: true, startHidden);
		}
	}

	private static bool IsBuildOutputPath(string path)
	{
		if (!path.Contains("\\bin\\x64\\", StringComparison.OrdinalIgnoreCase) && !path.Contains("\\bin\\Debug\\", StringComparison.OrdinalIgnoreCase) && !path.Contains("\\bin\\Release\\", StringComparison.OrdinalIgnoreCase))
		{
			return path.Contains("\\obj\\", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool TryParse(string command, out string path, out bool startHidden)
	{
		path = string.Empty;
		startHidden = false;
		if (string.IsNullOrWhiteSpace(command))
		{
			return false;
		}
		string text = command.Trim();
		if (text.StartsWith('"'))
		{
			int num = text.IndexOf('"', 1);
			if (num < 2)
			{
				return false;
			}
			path = text.Substring(1, num - 1);
			string text2 = text.Substring(num + 1);
			startHidden = text2.Contains("--hidden", StringComparison.OrdinalIgnoreCase);
			return true;
		}
		int num2 = text.IndexOf(" --", StringComparison.Ordinal);
		path = ((num2 > 0) ? text.Substring(0, num2).Trim() : text);
		startHidden = text.Contains("--hidden", StringComparison.OrdinalIgnoreCase);
		return path.Length > 0;
	}

	private static string BuildCommand(bool startHidden)
	{
		return BuildCommand(ExecutablePath, startHidden);
	}

	private static string BuildCommand(string path, bool startHidden)
	{
		string text = (path.Contains(' ') ? ("\"" + path + "\"") : path);
		if (!startHidden)
		{
			return text;
		}
		return text + " --hidden";
	}
}
