using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class HardwareProbe
{
	public static async Task<IReadOnlyList<GpuInfo>> GetGpusAsync()
	{
		List<GpuInfo> source = await RunWmi("Win32_VideoController", (ManagementObject o) =>
		{
			uint num = ToUInt(o["CurrentHorizontalResolution"]);
			uint num2 = ToUInt(o["CurrentVerticalResolution"]);
			string resolution = ((num != 0 && num2 != 0) ? $"{num} × {num2}" : null);
			object value = o["AdapterRAM"];
			return new GpuInfo(o["Name"]?.ToString() ?? "未检测到", ToULong(value), o["DriverVersion"]?.ToString(), resolution);
		});
		Dictionary<string, ulong> vram = QueryRegistryVram();
		return (from g in source
			where !string.IsNullOrWhiteSpace(g.Name)
			select g with
			{
				VideoMemoryBytes = PickVram(g, vram)
			} into g
			orderby g.VideoMemoryBytes.GetValueOrDefault() descending
			select g).ToArray();
	}

	private static ulong? PickVram(GpuInfo gpu, Dictionary<string, ulong> registry)
	{
		ulong num = gpu.VideoMemoryBytes.GetValueOrDefault();
		if (registry.TryGetValue(gpu.Name, out var value))
		{
			num = Math.Max(num, value);
		}
		else
		{
			foreach (KeyValuePair<string, ulong> item in registry)
			{
				if (item.Key.Contains(gpu.Name, StringComparison.OrdinalIgnoreCase) || gpu.Name.Contains(item.Key, StringComparison.OrdinalIgnoreCase))
				{
					num = Math.Max(num, item.Value);
				}
			}
		}
		if (num == 0)
		{
			return null;
		}
		return num;
	}

	private static Dictionary<string, ulong> QueryRegistryVram()
	{
		Dictionary<string, ulong> dictionary = new Dictionary<string, ulong>(StringComparer.OrdinalIgnoreCase);
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Class\\{4d36e968-e325-11ce-bfc1-08002be10318}");
			if (registryKey == null)
			{
				return dictionary;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(name);
				if (!(registryKey2?.GetValue("DriverDesc") is string text) || string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				object value = registryKey2.GetValue("HardwareInformation.qwMemorySize");
				ulong num3;
				if (!(value is byte[] array))
				{
					if (!(value is long num))
					{
						if (!(value is int num2) || num2 <= 0)
						{
							goto IL_00de;
						}
						num3 = (ulong)num2;
					}
					else
					{
						if (num <= 0)
						{
							goto IL_00de;
						}
						num3 = (ulong)num;
					}
				}
				else
				{
					if (array.Length < 8)
					{
						goto IL_00de;
					}
					num3 = BitConverter.ToUInt64(array, 0);
				}
				goto IL_00e2;
				IL_00e2:
				ulong num4 = num3;
				if (num4 != 0L)
				{
					dictionary[text] = (dictionary.TryGetValue(text, out var value2) ? Math.Max(value2, num4) : num4);
				}
				goto end_IL_0044;
				IL_00de:
				num3 = 0uL;
				goto IL_00e2;
				end_IL_0044:;
			}
		}
		catch
		{
		}
		return dictionary;
	}

	public static async Task<IReadOnlyList<DiskInfo>> GetDisksAsync()
	{
		return (await RunWmi("Win32_DiskDrive", (ManagementObject o) =>
		{
			ulong? num = ToULong(o["Size"]);
			return new DiskInfo(o["Model"]?.ToString() ?? "未检测到", (num > 0) ? num : ((ulong?)null), o["InterfaceType"]?.ToString());
		})).Where((DiskInfo d) =>
		{
			ulong? sizeBytes = d.SizeBytes;
			return sizeBytes.HasValue && sizeBytes.GetValueOrDefault() != 0;
		}).ToArray();
	}

	public static async Task<MemoryDetail?> GetMemoryDetailAsync()
	{
		var list = (await RunWmi("Win32_PhysicalMemory", (ManagementObject o) => new
		{
			Capacity = ToULong(o["Capacity"]).GetValueOrDefault(),
			Speed = ToUInt(o["Speed"])
		})).Where(m => m.Capacity != 0).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		ulong totalBytes = list.Aggregate(0uL, (sum, m) => sum + m.Capacity);
		double speedMhz = list.Average(m => (double)m.Speed);
		return new MemoryDetail(list.Count, totalBytes, speedMhz);
	}

	public static async Task<IReadOnlyList<MemoryModuleInfo>> GetMemoryModulesAsync()
	{
		return (await RunWmi("Win32_PhysicalMemory", (ManagementObject o) => new MemoryModuleInfo((o["DeviceLocator"]?.ToString() ?? "插槽").Trim(), Clean(o["BankLabel"]), ToULong(o["Capacity"]).GetValueOrDefault(), ToUInt(o["Speed"]), ToUInt(o["ConfiguredClockSpeed"]), Clean(o["Manufacturer"]), Clean(o["PartNumber"]), DdrName(ToUInt(o["SMBIOSMemoryType"])), FormName(ToUInt(o["FormFactor"]))))).Where((MemoryModuleInfo m) => m.CapacityBytes != 0).OrderBy((MemoryModuleInfo m) => m.Slot, StringComparer.OrdinalIgnoreCase).ToArray();
	}

	public static async Task<IReadOnlyList<DiskHealthInfo>> GetDiskHealthAsync()
	{
		var drives = await RunWmi("Win32_DiskDrive", (ManagementObject o) => (
			Index: ToUInt(o["Index"]),
			Model: Clean(o["Model"]),
			Size: ToULong(o["Size"]),
			Firmware: Clean(o["FirmwareRevision"]),
			Status: o["Status"]?.ToString()));
		var storage = await RunWmi("MSFT_PhysicalDisk", (ManagementObject o) => (
			Id: ToUInt(o["DeviceId"]),
			Media: ToUInt(o["MediaType"]),
			Health: ToUInt(o["HealthStatus"])), "root\\Microsoft\\Windows\\Storage");
		var source = await RunWmi("MSFT_StorageReliabilityCounter", (ManagementObject o) => (
			Id: ToUInt(o["DeviceId"]),
			Hours: ToULong(o["PowerOnHours"]),
			Temp: ToULong(o["Temperature"]),
			Wear: ToULong(o["Wear"])), "root\\Microsoft\\Windows\\Storage");
		List<DiskHealthInfo> list = new List<DiskHealthInfo>();
		foreach (var d in drives)
		{
			var anonFound = storage.Any(s => s.Id == d.Index);
			var anon = storage.FirstOrDefault(s => s.Id == d.Index);
			var anon2 = source.FirstOrDefault(r => r.Id == d.Index);
			string mediaLabel = anon.Media switch
			{
				3u => "机械硬盘",
				4u => "SSD",
				5u => "SCM",
				_ => "未知",
			};
			string healthLabel;
			if (anonFound)
			{
				healthLabel = anon.Health switch
				{
					0u => "正常",
					1u => "警告",
					2u => "故障",
					_ => "未知",
				};
			}
			else
			{
				healthLabel = (string.Equals(d.Status, "OK", StringComparison.OrdinalIgnoreCase) ? "正常" : "未知");
			}
			int? powerOnHours = ((anon2.Hours.HasValue && anon2.Hours.GetValueOrDefault() != 0) ? new int?((int)anon2.Hours.Value) : ((int?)null));
			int? temperature = ((anon2.Temp.HasValue && anon2.Temp.GetValueOrDefault() != 0 && anon2.Temp.Value <= 120) ? new int?((int)anon2.Temp.Value) : ((int?)null));
			int? wear = ((anon2.Wear.HasValue && anon2.Wear.Value <= 100) ? new int?((int)anon2.Wear.Value) : ((int?)null));
			string model = (string.IsNullOrWhiteSpace(d.Model) ? "未检测到" : d.Model);
			list.Add(new DiskHealthInfo(model, d.Size, mediaLabel, healthLabel, powerOnHours, temperature, wear, d.Firmware, !powerOnHours.HasValue && !NativeCore.IsElevated));
		}
		return list;
	}

	private static string Clean(object? value)
	{
		return (value?.ToString()?.Trim() ?? string.Empty).Trim('\0').Trim();
	}

	private static string DdrName(uint type)
	{
		return type switch
		{
			20u => "DDR", 
			21u => "DDR2", 
			22u => "DDR2 FB-DIMM", 
			24u => "DDR3", 
			26u => "DDR4", 
			27u => "LPDDR", 
			28u => "LPDDR2", 
			29u => "LPDDR3", 
			30u => "LPDDR4", 
			34u => "DDR5", 
			35u => "LPDDR5", 
			_ => "未知", 
		};
	}

	private static string FormName(uint form)
	{
		return form switch
		{
			8u => "DIMM", 
			12u => "SO-DIMM", 
			13u => "SRIMM", 
			_ => string.Empty, 
		};
	}

	private static Task<List<T>> RunWmi<T>(string className, Func<ManagementObject, T> map)
	{
		return RunWmi(className, map, "root\\cimv2");
	}

	private static async Task<List<T>> RunWmi<T>(string className, Func<ManagementObject, T> map, string scope)
	{
		List<T> result = new List<T>();
		try
		{
			await Task.Run(() =>
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(scope, "SELECT * FROM " + className);
				try
				{
					foreach (ManagementObject item in managementObjectSearcher.Get())
					{
						try
						{
							result.Add(map(item));
						}
						catch
						{
						}
					}
				}
				finally
				{
					((IDisposable)managementObjectSearcher)?.Dispose();
				}
			});
		}
		catch
		{
		}
		return result;
	}

	private static ulong? ToULong(object? value)
	{
		if (value == null || value == DBNull.Value)
		{
			return null;
		}
		try
		{
			return Convert.ToUInt64(value);
		}
		catch
		{
			return null;
		}
	}

	private static uint ToUInt(object? value)
	{
		ulong? num = ToULong(value);
		if (num.HasValue)
		{
			return (uint)Math.Min(num.Value, 4294967295uL);
		}
		return 0u;
	}
}
