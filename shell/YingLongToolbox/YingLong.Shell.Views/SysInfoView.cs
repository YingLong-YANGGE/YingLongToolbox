using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.Win32;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using Windows.ApplicationModel.DataTransfer;
using Windows.Devices.Enumeration;
using Windows.Devices.Power;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class SysInfoView : UserControl, IComponentConnector
{
	private sealed class InfoRow
	{
		public string Label { get; init; } = string.Empty;

		public string Value { get; init; } = string.Empty;

		public double? Bar { get; init; }

		public string? Action { get; init; }

		public string? Cell { get; init; }
	}

	private struct MEMORYSTATUSEX
	{
		public uint dwLength;

		public uint dwMemoryLoad;

		public ulong ullTotalPhys;

		public ulong ullAvailPhys;

		public ulong ullTotalPageFile;

		public ulong ullAvailPageFile;

		public ulong ullTotalVirtual;

		public ulong ullAvailVirtual;

		public ulong ullAvailExtendedVirtual;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct DEVMODE
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmDeviceName;

		public short dmSpecVersion;

		public short dmDriverVersion;

		public short dmSize;

		public short dmDriverExtra;

		public int dmFields;

		public int dmPositionX;

		public int dmPositionY;

		public int dmDisplayOrientation;

		public int dmDisplayFixedOutput;

		public short dmColor;

		public short dmDuplex;

		public short dmYResolution;

		public short dmTTOption;

		public short dmCollate;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmFormName;

		public short dmLogPixels;

		public int dmBitsPerPel;

		public int dmPelsWidth;

		public int dmPelsHeight;

		public int dmDisplayFlags;

		public int dmDisplayFrequency;

		public int dmICMMethod;

		public int dmICMIntent;

		public int dmMediaType;

		public int dmDitherType;

		public int dmReserved1;

		public int dmReserved2;

		public int dmPanningWidth;

		public int dmPanningHeight;
	}

	private const string ReadPowerAction = "read-power";

	private readonly Dictionary<StackPanel, TextBlock> _summaryOf = new Dictionary<StackPanel, TextBlock>();

	private readonly Dictionary<string, TextBlock> _diskCells = new Dictionary<string, TextBlock>();

	private bool _readingPower;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel RowsPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock UpdatedText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	private TextBlock? _ownTitle;

	public SysInfoView()
	{
		InitializeComponent();
		Build();
		LoadDevicesAsync();
		Loaded += (object _, RoutedEventArgs _) => HideOwnTitle();
	}

	internal void HideOwnTitle()
	{
		if (_ownTitle != null)
		{
			_ownTitle.Visibility = Visibility.Collapsed;
			return;
		}
		_ownTitle = FindOwnTitle(this, Localization.T("硬件信息"));
		if (_ownTitle != null)
		{
			_ownTitle.Visibility = Visibility.Collapsed;
		}
	}

	private static TextBlock? FindOwnTitle(DependencyObject root, string text)
	{
		int count = VisualTreeHelper.GetChildrenCount(root);
		for (int i = 0; i < count; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(root, i);
			if (child is TextBlock textBlock && textBlock.FontSize >= 16.0 && textBlock.Text == text)
			{
				return textBlock;
			}
			TextBlock found = FindOwnTitle(child, text);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	private void Build()
	{
		RowsPanel.Children.Clear();
		AddCard("处理器", new InfoRow[5]
		{
			Row("型号", SystemInfoService.ProcessorName),
			Row("物理核心", SystemInfoService.ProcessorCoresText),
			Row("逻辑处理器", $"{Environment.ProcessorCount} 个"),
			Row("主频", SystemInfoService.ProcessorClockText),
			Row("架构", SystemInfoService.ArchitectureName)
		});
		(double TotalMb, double FreeMb) tuple = MemoryInfo();
		double item = tuple.TotalMb;
		double item2 = tuple.FreeMb;
		double value = ((item > 0.0) ? ((item - item2) * 100.0 / item) : 0.0);
		AddCard("内存", new InfoRow[3]
		{
			Row("总容量", $"{item / 1024.0:0.0} GB"),
			Row("已用", $"{value:0}% · {(item - item2) / 1024.0:0.0} GB", value),
			Row("可用", $"{item2 / 1024.0:0.0} GB")
		}, null, "memory");
		AddCard("显卡", new InfoRow[1] { Row("设备", "正在读取…") }, null, "gpu");
		InfoRow[] array = (from d in DriveInfo.GetDrives()
			where d.IsReady && d.DriveType == DriveType.Fixed
			select d).ToArray().Select((DriveInfo d) =>
		{
			double value2 = ((d.TotalSize > 0) ? ((double)(d.TotalSize - d.TotalFreeSpace) * 100.0 / (double)d.TotalSize) : 0.0);
			return Row(d.Name.TrimEnd('\\'), $"{value2:0}% · {(double)d.TotalSize / 1073741824.0:0} GB", value2);
		}).ToArray();
		AddCard("存储", (array.Length != 0) ? array : new InfoRow[1] { Row("磁盘", "未检测到固定磁盘") }, null, "storage");
		AddCard("磁盘健康", new InfoRow[1] { Row("磁盘", "正在读取…") }, null, "diskhealth");
		AddCard("内存条", new InfoRow[1] { Row("插槽", "正在读取…") }, null, "memorymodule");
		AddCard("显示器", DisplayRows());
		AddCard("电池", BatteryRows());
		AddCard("声卡", new InfoRow[1] { Row("设备", "正在读取…") }, null, "audio");
		AddCard("网卡", new InfoRow[1] { Row("设备", "正在读取…") }, null, "net");
		AddCard("主板与固件", new InfoRow[3]
		{
			Row("主板", ReadBios("BaseBoardProduct")),
			Row("BIOS 版本", ReadBios("BIOSVersion")),
			Row("固件模式", SystemInfoService.FirmwareName)
		});
		AddCard("系统", new InfoRow[3]
		{
			Row("操作系统", SystemInfoService.OperatingSystemName),
			Row("计算机名", SystemInfoService.MachineName),
			Row("运行时长", SystemInfoService.UptimeText)
		});
		UpdatedText.Text = $"读取于 {DateTime.Now:HH:mm:ss}";
	}

	private static InfoRow Row(string label, string value, double? bar = null)
	{
		return new InfoRow
		{
			Label = label,
			Value = value,
			Bar = bar
		};
	}

	private void AddCard(string title, InfoRow[] rows, double? bar = null, string? tag = null)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0
		};
		if (tag != null)
		{
			stackPanel.Tag = tag;
		}
		foreach (InfoRow r in rows)
		{
			stackPanel.Children.Add(BuildRow(r, bar, title));
		}
		TextBlock textBlock = new TextBlock
		{
			FontSize = 11.5,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		ApplySecondaryBrush(textBlock);
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		TextBlock item = new TextBlock
		{
			Text = title,
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		grid.Children.Add(item);
		Grid.SetColumn(textBlock, 1);
		grid.Children.Add(textBlock);
		RowsPanel.Children.Add(new Expander
		{
			Header = grid,
			Content = stackPanel,
			IsExpanded = false,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			HorizontalContentAlignment = HorizontalAlignment.Stretch,
			VerticalContentAlignment = VerticalAlignment.Top
		});
		_summaryOf[stackPanel] = textBlock;
		UpdateSummary(stackPanel, rows);
	}

	private void UpdateSummary(StackPanel panel, InfoRow[] rows)
	{
		if (_summaryOf.TryGetValue(panel, out TextBlock value) && rows.Length != 0)
		{
			value.Text = rows[0].Value;
		}
	}

	private static void ApplySecondaryBrush(TextBlock text)
	{
		if (Application.Current.Resources.TryGetValue("TextFillColorSecondaryBrush", out var value) && value is Brush foreground)
		{
			text.Foreground = foreground;
		}
	}

	private UIElement BuildRow(InfoRow r, double? cardBar, string title)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 14.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(110.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		TextBlock item = new TextBlock
		{
			Text = r.Label,
			FontSize = 12.5,
			Opacity = 0.72,
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock textBlock = new TextBlock
		{
			Text = r.Value,
			TextWrapping = TextWrapping.Wrap,
			IsTextSelectionEnabled = true
		};
		Grid.SetColumn(textBlock, 1);
		grid.Children.Add(item);
		grid.Children.Add(textBlock);
		if (r.Action != null && Application.Current.Resources.TryGetValue("AccentTextFillColorPrimaryBrush", out var value) && value is Brush foreground)
		{
			textBlock.Foreground = foreground;
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 5.0
		};
		stackPanel.Children.Add(grid);
		double? num = r.Bar ?? cardBar;
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			stackPanel.Children.Add(new ProgressBar
			{
				Minimum = 0.0,
				Maximum = 100.0,
				Value = Math.Clamp(valueOrDefault, 0.0, 100.0),
				Height = 4.0,
				IsHitTestVisible = false
			});
		}
		stackPanel.Tapped += async (object _, TappedRoutedEventArgs _) =>
		{
			if (r.Action == "read-power")
			{
				await ReadPowerHoursAsync();
			}
			else
			{
				CopyValue(title, r.Label, r.Value);
			}
		};
		string cell = r.Cell;
		if (cell != null)
		{
			_diskCells[cell] = textBlock;
		}
		return stackPanel;
	}

	private async Task ReadPowerHoursAsync()
	{
		if (_readingPower)
		{
			return;
		}
		_readingPower = true;
		UpdatedText.Text = Localization.T("正在申请管理员权限读取磁盘信息…");
		try
		{
			NativeResult nativeResult = await ElevationService.RunElevatedAsync("disk-health");
			if (!nativeResult.IsOk)
			{
				UpdatedText.Text = nativeResult.Message;
				return;
			}
			List<DiskHealthInfo> list = JsonSerializer.Deserialize<List<DiskHealthInfo>>(nativeResult.Message) ?? new List<DiskHealthInfo>();
			int num = 0;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				DiskHealthInfo diskHealthInfo = list[num2];
				int? powerOnHours = diskHealthInfo.PowerOnHours;
				if (powerOnHours.HasValue)
				{
					int valueOrDefault = powerOnHours.GetValueOrDefault();
					if (Fill($"power:{num2}", Localization.Fmt("{0} 小时", valueOrDefault)))
					{
						num++;
						goto IL_019c;
					}
				}
				if (!diskHealthInfo.PowerOnHours.HasValue)
				{
					Fill($"power:{num2}", Localization.T("硬盘不报这一项"));
				}
				goto IL_019c;
				IL_019c:
				powerOnHours = diskHealthInfo.Temperature;
				if (powerOnHours.HasValue)
				{
					int valueOrDefault2 = powerOnHours.GetValueOrDefault();
					Fill($"temp:{num2}", Localization.Fmt("{0} °C", valueOrDefault2));
				}
				powerOnHours = diskHealthInfo.Wear;
				if (powerOnHours.HasValue)
				{
					int valueOrDefault3 = powerOnHours.GetValueOrDefault();
					Fill($"wear:{num2}", $"{valueOrDefault3}%");
				}
			}
			UpdatedText.Text = ((num > 0) ? Localization.Fmt("已读到 {0} 块磁盘的通电时间", num) : Localization.T("这些硬盘不报通电时间，也没报温度和磨损"));
		}
		catch (JsonException)
		{
			UpdatedText.Text = Localization.T("管理员返回的磁盘信息读不懂，请重试");
		}
		catch (Exception ex2)
		{
			UpdatedText.Text = ex2.Message;
		}
		finally
		{
			_readingPower = false;
		}
	}

	private bool Fill(string key, string text)
	{
		if (!_diskCells.TryGetValue(key, out TextBlock value))
		{
			return false;
		}
		value.Text = text;
		return true;
	}

	private void CopyValue(string title, string label, string value)
	{
		try
		{
			DataPackage dataPackage = new DataPackage();
			dataPackage.SetText(label + ": " + value);
			Clipboard.SetContent(dataPackage);
			UpdatedText.Text = $"已复制「{title} · {label}」";
		}
		catch
		{
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

	private static (double TotalMb, double FreeMb) MemoryInfo()
	{
		MEMORYSTATUSEX buffer = new MEMORYSTATUSEX
		{
			dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>()
		};
		if (!GlobalMemoryStatusEx(ref buffer))
		{
			return (TotalMb: 0.0, FreeMb: 0.0);
		}
		return (TotalMb: (double)buffer.ullTotalPhys / 1048576.0, FreeMb: (double)buffer.ullAvailPhys / 1048576.0);
	}

	private static string ReadBios(string name)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\BIOS");
			object obj = registryKey?.GetValue(name);
			string result;
			if (obj is string[] value)
			{
				result = string.Join(" / ", value);
			}
			else
			{
				result = ((!(obj is string text) || string.IsNullOrWhiteSpace(text)) ? "未检测到" : text);
			}
			return result;
		}
		catch
		{
			return "未检测到";
		}
	}

	private static InfoRow[] DisplayRows()
	{
		List<InfoRow> list = new List<InfoRow>();
		try
		{
			DEVMODE devMode = new DEVMODE
			{
				dmSize = (short)Marshal.SizeOf<DEVMODE>()
			};
			if (EnumDisplaySettings(null, -1, ref devMode) && devMode.dmPelsWidth > 0)
			{
				list.Add(Row("分辨率", $"{devMode.dmPelsWidth} × {devMode.dmPelsHeight}"));
				list.Add(Row("刷新率", $"{devMode.dmDisplayFrequency} Hz"));
				list.Add(Row("色深", $"{devMode.dmBitsPerPel} 位"));
			}
		}
		catch
		{
		}
		if (list.Count <= 0)
		{
			return new InfoRow[1] { Row("显示器", "未检测到") };
		}
		return list.ToArray();
	}

	private static InfoRow[] BatteryRows()
	{
		try
		{
			BatteryReport report = Battery.AggregateBattery.GetReport();
			int? fullChargeCapacityInMilliwattHours = report.FullChargeCapacityInMilliwattHours;
			if (fullChargeCapacityInMilliwattHours.HasValue)
			{
				int valueOrDefault = fullChargeCapacityInMilliwattHours.GetValueOrDefault();
				if (valueOrDefault != 0)
				{
					int valueOrDefault2 = report.RemainingCapacityInMilliwattHours.GetValueOrDefault();
					double value = (double)valueOrDefault2 * 100.0 / (double)valueOrDefault;
					return new InfoRow[3]
					{
						Row("剩余电量", $"{value:0}% · {(double)valueOrDefault2 / 1000.0:0.0} Wh"),
						Row("满充容量", $"{(double)valueOrDefault / 1000.0:0.0} Wh"),
						Row("状态", report.Status.ToString())
					};
				}
			}
			return new InfoRow[1] { Row("电池", "未检测到电池（台式机）") };
		}
		catch
		{
			return new InfoRow[1] { Row("电池", "未检测到电池（台式机）") };
		}
	}

	private async Task LoadDevicesAsync()
	{
		await FillGpuAsync();
		await FillMemoryDetailAsync();
		await FillDisksAsync();
		await FillDiskHealthAsync();
		await FillMemoryModulesAsync();
		await FillDeviceCardAsync("audio", DeviceClass.AudioRender, "声卡");
		FillCard("net", NetNames(), "网卡");
	}

	private async Task FillGpuAsync()
	{
		IReadOnlyList<GpuInfo> readOnlyList = await HardwareProbe.GetGpusAsync();
		List<InfoRow> list = new List<InfoRow>();
		bool flag = readOnlyList.Count > 1;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			GpuInfo gpuInfo = readOnlyList[i];
			string label = (flag ? $"设备 {i + 1}" : "设备");
			string label2 = (flag ? $"显存 {i + 1}" : "显存");
			string label3 = (flag ? $"驱动版本 {i + 1}" : "驱动版本");
			string value = ((gpuInfo.Resolution == null) ? gpuInfo.Name : (gpuInfo.Name + " · " + gpuInfo.Resolution));
			list.Add(Row(label, value));
			ulong? videoMemoryBytes = gpuInfo.VideoMemoryBytes;
			string value2;
			if (videoMemoryBytes.HasValue)
			{
				ulong valueOrDefault = videoMemoryBytes.GetValueOrDefault();
				value2 = SystemInfoService.FormatSizeBytes(valueOrDefault);
			}
			else
			{
				value2 = "—";
			}
			list.Add(Row(label2, value2));
			list.Add(Row(label3, string.IsNullOrWhiteSpace(gpuInfo.DriverVersion) ? "—" : gpuInfo.DriverVersion));
		}
		FillRows("gpu", (list.Count > 0) ? list.ToArray() : new InfoRow[1] { Row("设备", "未检测到") }, "显卡");
	}

	private async Task FillMemoryDetailAsync()
	{
		MemoryDetail memoryDetail = await HardwareProbe.GetMemoryDetailAsync();
		if ((object)memoryDetail != null)
		{
			AppendRows("memory", new InfoRow[2]
			{
				Row("模组", $"{memoryDetail.ModuleCount} 条"),
				Row("频率", $"{memoryDetail.SpeedMhz:0} MHz")
			}, "内存");
		}
	}

	private async Task FillDisksAsync()
	{
		IReadOnlyList<DiskInfo> disks = await HardwareProbe.GetDisksAsync();
		if (disks.Count == 0)
		{
			return;
		}
		InfoRow[] rows = disks.Select((DiskInfo d, int i) =>
		{
			string label = ((disks.Count > 1) ? $"磁盘 {i + 1}" : "磁盘");
			ulong? sizeBytes = d.SizeBytes;
			string text;
			if (sizeBytes.HasValue)
			{
				ulong valueOrDefault = sizeBytes.GetValueOrDefault();
				text = SystemInfoService.FormatSizeBytes(valueOrDefault);
			}
			else
			{
				text = "—";
			}
			string text2 = text;
			return Row(label, d.Model + " · " + text2);
		}).ToArray();
		AppendRows("storage", rows, "存储");
	}

	private async Task FillDiskHealthAsync()
	{
		IReadOnlyList<DiskHealthInfo> readOnlyList = await HardwareProbe.GetDiskHealthAsync();
		if (readOnlyList.Count == 0)
		{
			FillRows("diskhealth", new InfoRow[1] { Row("磁盘", "未检测到") }, "磁盘健康");
			return;
		}
		List<InfoRow> list = new List<InfoRow>();
		_diskCells.Clear();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			DiskHealthInfo diskHealthInfo = readOnlyList[i];
			string text = ((readOnlyList.Count > 1) ? $" {i + 1}" : string.Empty);
			ulong? sizeBytes = diskHealthInfo.SizeBytes;
			string text2;
			if (sizeBytes.HasValue)
			{
				ulong valueOrDefault = sizeBytes.GetValueOrDefault();
				text2 = SystemInfoService.FormatSizeBytes(valueOrDefault);
			}
			else
			{
				text2 = "—";
			}
			string text3 = text2;
			list.Add(Row("磁盘" + text, diskHealthInfo.Model + " · " + text3));
			list.Add(Row("介质" + text, diskHealthInfo.MediaLabel));
			list.Add(Row("健康" + text, diskHealthInfo.HealthLabel));
			int? powerOnHours = diskHealthInfo.PowerOnHours;
			if (powerOnHours.HasValue)
			{
				int valueOrDefault2 = powerOnHours.GetValueOrDefault();
				list.Add(new InfoRow
				{
					Label = "通电" + text,
					Value = Localization.Fmt("{0} 小时", valueOrDefault2),
					Cell = $"power:{i}"
				});
			}
			else if (diskHealthInfo.NeedAdminForHours)
			{
				list.Add(new InfoRow
				{
					Label = "通电" + text,
					Value = Localization.T("点这里用管理员身份读取"),
					Action = "read-power",
					Cell = $"power:{i}"
				});
			}
			else
			{
				list.Add(new InfoRow
				{
					Label = "通电" + text,
					Value = Localization.T("硬盘不报这一项"),
					Cell = $"power:{i}"
				});
			}
			powerOnHours = diskHealthInfo.Temperature;
			if (powerOnHours.HasValue)
			{
				int valueOrDefault3 = powerOnHours.GetValueOrDefault();
				list.Add(new InfoRow
				{
					Label = "温度" + text,
					Value = Localization.Fmt("{0} °C", valueOrDefault3),
					Cell = $"temp:{i}"
				});
			}
			powerOnHours = diskHealthInfo.Wear;
			if (powerOnHours.HasValue)
			{
				int valueOrDefault4 = powerOnHours.GetValueOrDefault();
				list.Add(new InfoRow
				{
					Label = "磨损" + text,
					Value = $"{valueOrDefault4}%",
					Cell = $"wear:{i}"
				});
			}
		}
		FillRows("diskhealth", list.ToArray(), "磁盘健康");
	}

	private async Task FillMemoryModulesAsync()
	{
		IReadOnlyList<MemoryModuleInfo> readOnlyList = await HardwareProbe.GetMemoryModulesAsync();
		if (readOnlyList.Count == 0)
		{
			FillRows("memorymodule", new InfoRow[1] { Row("插槽", "未检测到") }, "内存条");
			return;
		}
		List<InfoRow> list = new List<InfoRow>();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			MemoryModuleInfo memoryModuleInfo = readOnlyList[i];
			string text = ((readOnlyList.Count > 1) ? $" {i + 1}" : string.Empty);
			string value = (string.IsNullOrWhiteSpace(memoryModuleInfo.FormName) ? memoryModuleInfo.TypeName : (memoryModuleInfo.TypeName + " · " + memoryModuleInfo.FormName));
			string value2 = (string.IsNullOrWhiteSpace(memoryModuleInfo.Bank) ? string.Empty : ("（" + memoryModuleInfo.Bank + "）"));
			list.Add(Row("插槽" + text, $"{memoryModuleInfo.Slot}{value2} · {(double)memoryModuleInfo.CapacityBytes / 1073741824.0:0} GB"));
			list.Add(Row("规格" + text, $"{value} · {memoryModuleInfo.SpeedMhz} MHz"));
			if (memoryModuleInfo.ConfiguredMhz != 0 && memoryModuleInfo.ConfiguredMhz != memoryModuleInfo.SpeedMhz)
			{
				list.Add(Row("实际频率", $"{memoryModuleInfo.ConfiguredMhz} MHz"));
			}
			string text2 = (memoryModuleInfo.Manufacturer + " " + memoryModuleInfo.PartNumber).Trim();
			if (text2.Length > 0)
			{
				list.Add(Row("料号" + text, text2));
			}
		}
		FillRows("memorymodule", list.ToArray(), "内存条");
	}

	private static string[] NetNames()
	{
		try
		{
			return (from n in NetworkInterface.GetAllNetworkInterfaces().Where((NetworkInterface n) =>
				{
					NetworkInterfaceType networkInterfaceType = n.NetworkInterfaceType;
					return networkInterfaceType == NetworkInterfaceType.Ethernet || networkInterfaceType == NetworkInterfaceType.Wireless80211 || networkInterfaceType == NetworkInterfaceType.GigabitEthernet;
				})
				select n.Description into n
				where !string.IsNullOrWhiteSpace(n)
				select n).Distinct().ToArray();
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	private async Task FillDeviceCardAsync(string tag, DeviceClass cls, string title)
	{
		string[] names;
		try
		{
			names = (from d in await DeviceInformation.FindAllAsync(cls)
				select d.Name into n
				where !string.IsNullOrWhiteSpace(n)
				select n).Distinct().ToArray();
		}
		catch
		{
			names = Array.Empty<string>();
		}
		FillCard(tag, names, title);
	}

	private void FillCard(string tag, string[] names, string title)
	{
		if (DispatcherQueue.HasThreadAccess)
		{
			Apply();
		}
		else
		{
			DispatcherQueue.TryEnqueue(Apply);
		}
		void Apply()
		{
			StackPanel stackPanel = (from e in RowsPanel.Children.OfType<Expander>()
				select e.Content as StackPanel).FirstOrDefault((StackPanel sp) => sp != null && sp.Tag as string == tag);
			if (!(stackPanel == null))
			{
				stackPanel.Children.Clear();
				InfoRow[] array = ((names.Length != 0) ? names.Select((string n, int i) => Row((i == 0) ? "设备" : $"设备 {i + 1}", n)).ToArray() : new InfoRow[1] { Row("设备", "未检测到") });
				InfoRow[] array2 = array;
				foreach (InfoRow r in array2)
				{
					stackPanel.Children.Add(BuildRow(r, null, title));
				}
				UpdateSummary(stackPanel, array);
			}
		}
	}

	private StackPanel? FindHost(string tag)
	{
		return (from e in RowsPanel.Children.OfType<Expander>()
			select e.Content as StackPanel).FirstOrDefault((StackPanel sp) => sp != null && sp.Tag as string == tag);
	}

	private void FillRows(string tag, InfoRow[] rows, string title)
	{
		StackPanel stackPanel = FindHost(tag);
		if ((object)stackPanel != null)
		{
			stackPanel.Children.Clear();
			foreach (InfoRow r in rows)
			{
				stackPanel.Children.Add(BuildRow(r, null, title));
			}
			UpdateSummary(stackPanel, rows);
		}
	}

	private void AppendRows(string tag, InfoRow[] rows, string title)
	{
		StackPanel stackPanel = FindHost(tag);
		if ((object)stackPanel != null)
		{
			bool flag = stackPanel.Children.Count == 0;
			foreach (InfoRow r in rows)
			{
				stackPanel.Children.Add(BuildRow(r, null, title));
			}
			if (flag)
			{
				UpdateSummary(stackPanel, rows);
			}
		}
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern bool EnumDisplaySettings(string? deviceName, int modeNum, ref DEVMODE devMode);

	private void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		Build();
		LoadDevicesAsync();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/SysInfoView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			RowsPanel = target.As<StackPanel>();
			break;
		case 3:
			target.As<Button>().Click += OnRefreshClick;
			break;
		case 4:
			UpdatedText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
