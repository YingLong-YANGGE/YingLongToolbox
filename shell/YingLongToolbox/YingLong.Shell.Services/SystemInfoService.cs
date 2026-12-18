using System;
using System.Collections.Generic;
using System.IO;
using System.Management;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class SystemInfoService
{
	public static string OperatingSystemName
	{
		get
		{
			Version version = Environment.OSVersion.Version;
			string text = ReadRegistryValue("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", "ProductName") ?? "Windows";
			if (version.Build >= 22000 && text.Contains("Windows 10"))
			{
				text = text.Replace("Windows 10", "Windows 11");
			}
			return $"{text}   Build {version.Build}.{version.Revision}";
		}
	}

	public static string FirmwareName => NativeCore.FirmwareType switch
	{
		2 => "UEFI", 
		1 => "传统 BIOS（Legacy）", 
		_ => "未知", 
	};

	public static string ArchitectureName
	{
		get
		{
			Architecture oSArchitecture = RuntimeInformation.OSArchitecture;
			return oSArchitecture switch
			{
				Architecture.X64 => "x64", 
				Architecture.Arm64 => "ARM64", 
				Architecture.X86 => "x86", 
				_ => oSArchitecture.ToString(), 
			};
		}
	}

	public static string MachineName => Environment.MachineName;

	public static string ProcessorName
	{
		get
		{
			string text = ReadRegistryValue("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0", "ProcessorNameString");
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text.Trim();
			}
			return "未知处理器";
		}
	}

	public static string ProcessorCoresText
	{
		get
		{
			if (int.TryParse(ReadRegistryValue("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0", "NumberOfCores"), out var result) && result > 0)
			{
				return $"{result} 个";
			}
			return $"{Environment.ProcessorCount / 2} 个";
		}
	}

	public static string ProcessorClockText
	{
		get
		{
			int num = ((int.TryParse(ReadRegistryValue("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0", "MaxClockSpeed"), out var result) && result > 0) ? result : ReadWmiMaxClock());
			if (num <= 0)
			{
				return "—";
			}
			return $"{(double)num / 1000.0:0.0} GHz";
		}
	}

	public static string ProcessorText => $"{ProcessorName}（{Environment.ProcessorCount} 个逻辑处理器）";

	public static string MemoryText
	{
		get
		{
			(ulong, ulong)? tuple = NativeCore.TryGetMemory();
			if (tuple.HasValue)
			{
				(ulong, ulong) valueOrDefault = tuple.GetValueOrDefault();
				return $"{FormatSize(valueOrDefault.Item1 - valueOrDefault.Item2)} 已用 / 共 {FormatSize(valueOrDefault.Item1)}（可用 {FormatSize(valueOrDefault.Item2)}）";
			}
			return "—";
		}
	}

	public static string UptimeText
	{
		get
		{
			TimeSpan? timeSpan = NativeCore.TryGetUptime();
			if (timeSpan.HasValue)
			{
				TimeSpan valueOrDefault = timeSpan.GetValueOrDefault();
				int num = (int)valueOrDefault.TotalDays;
				int hours = valueOrDefault.Hours;
				int minutes = valueOrDefault.Minutes;
				if (num > 0)
				{
					return $"{num} 天 {hours} 小时 {minutes} 分";
				}
				return $"{hours} 小时 {minutes} 分";
			}
			return "—";
		}
	}

	public static string DrivesText
	{
		get
		{
			List<string> list = new List<string>();
			try
			{
				DriveInfo[] drives = DriveInfo.GetDrives();
				foreach (DriveInfo driveInfo in drives)
				{
					if (driveInfo.IsReady && driveInfo.DriveType == DriveType.Fixed)
					{
						long bytes = driveInfo.TotalSize - driveInfo.TotalFreeSpace;
						list.Add($"{driveInfo.Name.TrimEnd('\\')}  {FormatSize(bytes)} / {FormatSize(driveInfo.TotalSize)}，剩余 {FormatSize(driveInfo.TotalFreeSpace)}");
					}
				}
			}
			catch
			{
			}
			if (list.Count <= 0)
			{
				return "—";
			}
			return string.Join(Environment.NewLine, list);
		}
	}

	private static int ReadWmiMaxClock()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT MaxClockSpeed FROM Win32_Processor");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					object obj = item["MaxClockSpeed"];
					if (obj != null && int.TryParse(obj.ToString(), out var result) && result > 0)
					{
						return result;
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher)?.Dispose();
			}
		}
		catch
		{
		}
		return 0;
	}

	internal static string FormatSizeBytes(ulong bytes)
	{
		return FormatSize(bytes);
	}

	private static string FormatSize(ulong bytes)
	{
		if (bytes >= 1073741824)
		{
			return $"{(double)bytes / 1073741824.0:F1} GB";
		}
		return $"{(double)bytes / 1048576.0:F0} MB";
	}

	private static string FormatSize(long bytes)
	{
		if (bytes > 0)
		{
			return FormatSize((ulong)bytes);
		}
		return "0 GB";
	}

	private static string? ReadRegistryValue(string path, string name)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(path);
			return (registryKey?.GetValue(name))?.ToString();
		}
		catch
		{
			return null;
		}
	}
}
