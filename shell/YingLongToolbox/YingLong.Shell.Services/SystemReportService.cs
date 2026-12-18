using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YingLong.Shell.Models;

namespace YingLong.Shell.Services;

internal static class SystemReportService
{
	public static async Task<(bool Ok, string Message, string Path)> ExportAsync(string appVersion)
	{
		string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
		if (string.IsNullOrWhiteSpace(desktop) || !Directory.Exists(desktop))
		{
			desktop = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Desktop");
		}
		if (!Directory.Exists(desktop))
		{
			return (Ok: false, Message: "找不到桌面文件夹，无法导出报告", Path: string.Empty);
		}
		string fileName = $"应龙工具箱-系统报告-{DateTime.Now:yyyyMMdd-HHmmss}.md";
		string path = Path.Combine(desktop, fileName);
		string markdown;
		try
		{
			markdown = await BuildAsync(appVersion);
		}
		catch (Exception ex)
		{
			return (Ok: false, Message: "生成报告失败：" + ex.Message, Path: string.Empty);
		}
		try
		{
			File.WriteAllText(path, markdown, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			return (Ok: true, Message: "系统报告已导出到桌面：" + fileName, Path: path);
		}
		catch (Exception ex)
		{
			return (Ok: false, Message: "写不进桌面：" + ex.Message, Path: string.Empty);
		}
	}

	private static async Task<string> BuildAsync(string appVersion)
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("# 应龙工具箱系统体检报告");
		sb.AppendLine();
		sb.AppendLine($"- 生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
		sb.AppendLine($"- 应龙工具箱版本：{(string.IsNullOrWhiteSpace(appVersion) ? "2.2.0" : appVersion)}");
		sb.AppendLine();
		sb.AppendLine("## 系统概况");
		sb.AppendLine();
		sb.AppendLine($"- 计算机名：{SystemInfoService.MachineName}");
		try
		{
			sb.AppendLine($"- 操作系统：{SystemInfoService.OperatingSystemName}（{SystemInfoService.ArchitectureName}）");
			sb.AppendLine($"- 固件：{SystemInfoService.FirmwareName}");
			sb.AppendLine($"- 已运行：{SystemInfoService.UptimeText}");
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 系统概况读取失败：{ex.Message}");
		}
		sb.AppendLine();

		await AppendCpuMemoryAsync(sb);
		await AppendGpusAsync(sb);
		await AppendDisksAsync(sb);
		await AppendNetworkAsync(sb);
		AppendPowerBattery(sb);
		AppendWindowsUpdate(sb);
		AppendStartup(sb);
		AppendProcesses(sb);
		await AppendDiagAsync(sb);
		await AppendHealthAsync(sb);
		return sb.ToString();
	}

	private static string Safe(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return "—";
		}
		return text.Replace("\r", " ").Replace("\n", " ").Replace("|", "\\|").Trim();
	}

	private static string Size(ulong bytes)
	{
		return SystemInfoService.FormatSizeBytes(bytes);
	}

	private static async Task AppendCpuMemoryAsync(StringBuilder sb)
	{
		sb.AppendLine("## 处理器与内存");
		sb.AppendLine();
		try
		{
			sb.AppendLine($"- 处理器：{Safe(SystemInfoService.ProcessorName)}");
			sb.AppendLine($"- 核心 / 线程：{Safe(SystemInfoService.ProcessorCoresText)}");
			sb.AppendLine($"- 主频：{Safe(SystemInfoService.ProcessorClockText)}");
			MemoryDetail? detail = null;
			try
			{
				detail = await HardwareProbe.GetMemoryDetailAsync();
			}
			catch
			{
			}
			if (detail != null)
			{
				sb.AppendLine($"- 内存总量：{Size(detail.TotalBytes)}（{detail.ModuleCount} 条）");
			}
			else
			{
				(ulong Total, ulong Available)? memory = NativeCore.TryGetMemory();
				if (memory.HasValue)
				{
					sb.AppendLine($"- 内存总量：{Size(memory.Value.Total)}（当前可用 {Size(memory.Value.Available)}）");
				}
			}
			IReadOnlyList<MemoryModuleInfo> modules = await HardwareProbe.GetMemoryModulesAsync();
			if (modules.Count > 0)
			{
				sb.AppendLine();
				sb.AppendLine("| 插槽 | 容量 | 标称频率 | 运行频率 | 厂商 | 型号 | 类型 |");
				sb.AppendLine("| --- | --- | --- | --- | --- | --- | --- |");
				foreach (MemoryModuleInfo m in modules)
				{
					sb.AppendLine($"| {Safe(m.Slot)} | {Size(m.CapacityBytes)} | {m.SpeedMhz} MHz | {m.ConfiguredMhz} MHz | {Safe(m.Manufacturer)} | {Safe(m.PartNumber)} | {Safe(m.TypeName)} |");
				}
			}
			else
			{
				sb.AppendLine("- 内存条明细：读不到（可能受权限限制）");
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static async Task AppendGpusAsync(StringBuilder sb)
	{
		sb.AppendLine("## 显卡");
		sb.AppendLine();
		try
		{
			IReadOnlyList<GpuInfo> gpus = await HardwareProbe.GetGpusAsync();
			if (gpus.Count == 0)
			{
				sb.AppendLine("- 没有读到显卡信息");
			}
			foreach (GpuInfo gpu in gpus)
			{
				string vram = (gpu.VideoMemoryBytes.HasValue && gpu.VideoMemoryBytes.Value > 0) ? Size(gpu.VideoMemoryBytes.Value) : "—";
				sb.AppendLine($"- {Safe(gpu.Name)} · 显存 {vram} · 驱动 {Safe(gpu.DriverVersion)} · 分辨率 {Safe(gpu.Resolution)}");
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static async Task AppendDisksAsync(StringBuilder sb)
	{
		sb.AppendLine("## 磁盘");
		sb.AppendLine();
		try
		{
			IReadOnlyList<DiskInfo> disks = await HardwareProbe.GetDisksAsync();
			IReadOnlyList<DiskHealthInfo> health = new List<DiskHealthInfo>();
			try
			{
				health = await HardwareProbe.GetDiskHealthAsync();
			}
			catch
			{
			}
			if (disks.Count == 0 && health.Count == 0)
			{
				sb.AppendLine("- 没有读到磁盘信息");
			}
			for (int i = 0; i < disks.Count; i++)
			{
				DiskInfo disk = disks[i];
				string capacity = disk.SizeBytes.HasValue ? Size(disk.SizeBytes.Value) : "—";
				sb.AppendLine($"### 磁盘 {i}：{Safe(disk.Model)}");
				sb.AppendLine();
				sb.AppendLine($"- 容量：{capacity} · 接口：{Safe(disk.InterfaceType)}");
				DiskHealthInfo? match = health.FirstOrDefault((DiskHealthInfo h) => string.Equals(h.Model, disk.Model, StringComparison.OrdinalIgnoreCase)) ?? ((i < health.Count) ? health[i] : null);
				if (match != null)
				{
					string hours = match.PowerOnHours.HasValue ? $"{match.PowerOnHours} 小时" : (match.NeedAdminForHours ? "需要管理员权限" : "—");
					string temp = match.Temperature.HasValue ? $"{match.Temperature} °C" : "—";
					string wear = match.Wear.HasValue ? $"{match.Wear}%" : "—";
					sb.AppendLine($"- 健康：{Safe(match.HealthLabel)} · 媒体：{Safe(match.MediaLabel)} · 固件：{Safe(match.Firmware)}");
					sb.AppendLine($"- 通电时间：{hours} · 温度：{temp} · 磨损：{wear}");
				}
				sb.AppendLine();
			}
			foreach (DiskHealthInfo unmatched in health.Where((DiskHealthInfo h) => !disks.Any((DiskInfo d) => string.Equals(d.Model, h.Model, StringComparison.OrdinalIgnoreCase))))
			{
				sb.AppendLine($"- {Safe(unmatched.Model)} · 健康 {Safe(unmatched.HealthLabel)} · 固件 {Safe(unmatched.Firmware)}");
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static async Task AppendNetworkAsync(StringBuilder sb)
	{
		sb.AppendLine("## 网络");
		sb.AppendLine();
		try
		{
			var (result, adapters) = await NetworkPlusService.LoadAdaptersAsync();
			if (!result.IsOk)
			{
				sb.AppendLine($"- 读取网卡失败：{result.Message}");
			}
			else if (adapters.Count == 0)
			{
				sb.AppendLine("- 没有读到网卡");
			}
			else
			{
				foreach (NetworkAdapterInfo adapter in adapters)
				{
					string state = adapter.Up ? "已连接" : "未连接";
					string ipv4 = string.IsNullOrWhiteSpace(adapter.Ipv4) ? "没有 IPv4" : adapter.Ipv4;
					string dnsMode = adapter.DnsAuto ? "自动获取 DNS" : "手动指定 DNS";
					string dns = adapter.Dns.Count == 0 ? "未设置" : string.Join(" / ", adapter.Dns);
					sb.AppendLine($"- **{Safe(adapter.Alias)}**（{state}）· {Safe(adapter.Description)}");
					sb.AppendLine($"  - IPv4：{Safe(ipv4)} · {dnsMode}：{Safe(dns)}");
				}
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static void AppendPowerBattery(StringBuilder sb)
	{
		sb.AppendLine("## 电源与电池");
		sb.AppendLine();
		try
		{
			PowerScheme? active = PowerService.Schemes().FirstOrDefault((PowerScheme scheme) => scheme.Active);
			sb.AppendLine($"- 当前电源方案：{Safe(active?.Name)}");
			(uint, uint, uint, uint)? timeouts = PowerService.Timeouts();
			if (timeouts.HasValue)
			{
				(uint acVideo, uint dcVideo, uint acSleep, uint dcSleep) = timeouts.Value;
				sb.AppendLine($"- 关屏超时：插电 {(acVideo == 0 ? "从不" : (acVideo / 60) + " 分钟")} / 电池 {(dcVideo == 0 ? "从不" : (dcVideo / 60) + " 分钟")}");
				sb.AppendLine($"- 睡眠超时：插电 {(acSleep == 0 ? "从不" : (acSleep / 60) + " 分钟")} / 电池 {(dcSleep == 0 ? "从不" : (dcSleep / 60) + " 分钟")}");
			}
			BatterySnapshot? battery = NativeCore.TryGetBattery();
			if (battery == null)
			{
				sb.AppendLine("- 电池：读取失败或这台机器没有电池");
			}
			else if (!battery.Present)
			{
				sb.AppendLine("- 电池：台式机，没有电池");
			}
			else
			{
				double health = (battery.DesignedMwh > 0) ? (100.0 * battery.FullMwh / battery.DesignedMwh) : 0.0;
				sb.AppendLine($"- 电池：健康度 {health:0}%（满充 {battery.FullMwh} mWh / 设计 {battery.DesignedMwh} mWh），循环 {battery.CycleCount} 次，当前 {battery.Percent}%");
				sb.AppendLine($"- 电源状态：{(battery.AcOnline ? "已接电源" : "使用电池")} · {(battery.Charging ? "正在充电" : "未充电")}");
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static void AppendWindowsUpdate(StringBuilder sb)
	{
		sb.AppendLine("## Windows 更新");
		sb.AppendLine();
		try
		{
			UpdateState state = UpdateService.CurrentState();
			DateTime? paused = UpdateService.PausedUntil();
			string stateText = state == UpdateState.Off ? "已彻底暂停（更新服务禁用）" : (paused.HasValue ? $"已暂停到 {paused.Value:yyyy/M/d}" : (state == UpdateState.ServiceDown ? "启动类型已恢复，更新服务还没起来" : "默认（按系统设置）"));
			sb.AppendLine($"- 更新状态：{stateText}");
			sb.AppendLine($"- wuauserv：{Safe(Localization.T(UpdateService.ServiceStateText("wuauserv")))} · UsoSvc：{Safe(Localization.T(UpdateService.ServiceStateText("UsoSvc")))} · WaaSMedicSvc：{Safe(Localization.T(UpdateService.ServiceStateText("WaaSMedicSvc")))}");
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static void AppendStartup(StringBuilder sb)
	{
		sb.AppendLine("## 开机启动项");
		sb.AppendLine();
		try
		{
			var (result, items) = StartupService.List();
			if (!result.IsOk)
			{
				sb.AppendLine($"- 读取失败：{result.Message}");
				sb.AppendLine();
				return;
			}
			int enabled = items.Count((StartupItem item) => item.Enabled);
			sb.AppendLine($"共 {items.Count} 项，已启用 {enabled} 项。");
			sb.AppendLine();
			if (items.Count > 0)
			{
				sb.AppendLine("| 名称 | 状态 | 来源 | 命令 |");
				sb.AppendLine("| --- | --- | --- | --- |");
				foreach (StartupItem item in items)
				{
					string cmd = item.Command.Length > 120 ? item.Command.Substring(0, 120) + "…" : item.Command;
					sb.AppendLine($"| {Safe(item.Name)} | {(item.Enabled ? "已启用" : "未启用")} | {Safe(item.Source)} | {Safe(cmd)} |");
				}
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static void AppendProcesses(StringBuilder sb)
	{
		sb.AppendLine("## 进程统计");
		sb.AppendLine();
		try
		{
			var (result, items) = NativeCore.ReadProcesses();
			if (!result.IsOk)
			{
				sb.AppendLine($"- 读取失败：{result.Message}");
			}
			else
			{
				int windows = items.Count((ProcessEntry p) => p.HasWindow);
				int listening = items.Count((ProcessEntry p) => p.Listens);
				sb.AppendLine($"- 进程总数：{items.Count} · 带窗口：{windows} · 监听端口：{listening}");
				sb.AppendLine("- 占用内存前 8：");
				foreach (ProcessEntry p in items.OrderByDescending((ProcessEntry p) => p.MemoryBytes).Take(8))
				{
					sb.AppendLine($"  - {Safe(p.Name)}（PID {p.Pid}）：{p.MemoryText}");
				}
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static async Task AppendDiagAsync(StringBuilder sb)
	{
		sb.AppendLine("## 最近错误事件");
		sb.AppendLine();
		try
		{
			var (events, summary, error) = await DiagService.LoadAsync();
			if (!string.IsNullOrWhiteSpace(error))
			{
				sb.AppendLine($"- 日志查询提示：{error}");
			}
			sb.AppendLine($"- 错误/严重事件：{events.Count} 条 · 崩溃转储：{summary.MinidumpCount} 个 · 应用崩溃记录：{summary.WerCount} 条");
			if (events.Count > 0)
			{
				sb.AppendLine();
				sb.AppendLine("| 时间 | 通道 | 级别 | 来源 | ID | 摘要 |");
				sb.AppendLine("| --- | --- | --- | --- | --- | --- |");
				foreach (DiagEvent ev in events.Take(20))
				{
					string msg = ev.Message.Length > 100 ? ev.Message.Substring(0, 100) + "…" : ev.Message;
					sb.AppendLine($"| {ev.Time:yyyy-MM-dd HH:mm:ss} | {Safe(ev.Channel)} | {Safe(ev.Level)} | {Safe(ev.Provider)} | {ev.Id} | {Safe(msg)} |");
				}
				if (events.Count > 20)
				{
					sb.AppendLine();
					sb.AppendLine($"（只列出最近 20 条，共 {events.Count} 条）");
				}
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}

	private static async Task AppendHealthAsync(StringBuilder sb)
	{
		sb.AppendLine("## 完整体检结果");
		sb.AppendLine();
		try
		{
			IReadOnlyList<HealthItem> items = await HealthService.RunAsync();
			sb.AppendLine("| 项目 | 状态 | 当前值 | 说明 |");
			sb.AppendLine("| --- | --- | --- | --- |");
			foreach (HealthItem item in items)
			{
				string state = item.State switch
				{
					HealthState.Ok => "正常", 
					HealthState.Warn => "注意", 
					HealthState.Bad => "异常", 
					_ => "未知", 
				};
				sb.AppendLine($"| {Safe(item.Title)} | {state} | {Safe(item.Value)} | {Safe(item.Note)} |");
			}
		}
		catch (Exception ex)
		{
			sb.AppendLine($"- 读取失败：{ex.Message}");
		}
		sb.AppendLine();
	}
}