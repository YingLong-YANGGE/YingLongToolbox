using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace YingLong.Shell.Services;

internal static class HealthService
{
	public static async Task<List<HealthItem>> RunAsync()
	{
		var (nativeResult, json) = await Task.Run((Func<(NativeResult, string)>)NativeCore.RunHealthCheck).ConfigureAwait(continueOnCapturedContext: false);
		if (!nativeResult.IsOk)
		{
			throw new InvalidOperationException(nativeResult.Message);
		}
		List<HealthItem> list = new List<HealthItem>();
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		foreach (JsonElement item in jsonDocument.RootElement.GetProperty("items").EnumerateArray())
		{
			string id = item.GetProperty("id").GetString() ?? string.Empty;
			HealthState @int = (HealthState)item.GetProperty("state").GetInt32();
			long int2 = item.GetProperty("n0").GetInt64();
			long int3 = item.GetProperty("n1").GetInt64();
			long int4 = item.GetProperty("n2").GetInt64();
			long int5 = item.GetProperty("flag").GetInt64();
			list.Add(Describe(id, @int, int2, int3, int4, int5));
		}
		return list;
	}

	private static HealthItem Describe(string id, HealthState state, long n0, long n1, long n2, long flag)
	{
		string text;
		string text2;
		string value5;
		switch (id)
		{
		case "disk":
			return new HealthItem(id, state, Localization.T("系统盘剩余空间"), Localization.Fmt("{0} 可用 / 共 {1}", Size(n0), Size(n1)), Note(state, "空间很紧，先腾出一些空间再装东西", "空间偏紧，留意大文件和安装包", "空间充足"), null);
		case "memory":
			return new HealthItem(id, state, Localization.T("内存占用"), (n1 > 0) ? Localization.Fmt("{0}% · {1} / {2}", (int)Math.Round(100.0 * (double)n0 / (double)n1), Size(n0), Size(n1)) : "—", Note(state, "占用过高，先看看谁在吃内存", "占用偏高，留意后台程序", "占用正常"), (state == HealthState.Bad || state == HealthState.Warn) ? "taskmgr" : null);
		case "pagefile":
		{
			string title = Localization.T("页面文件");
			string value4;
			if (state == HealthState.Bad)
			{
				value4 = Localization.T("没有配置页面文件");
			}
			else
			{
				value4 = ((n0 == 0L) ? Localization.T("由系统托管") : Localization.Fmt("固定 {0} MB", n0));
			}
			return new HealthItem(id, state, title, value4, Note(state, "内存吃紧时容易卡死或程序崩溃", "比内存的四分之一还小，大程序容易顶不住", "配置正常"), null);
		}
		case "startup":
			return new HealthItem(id, state, Localization.T("开机启动项"), Localization.Fmt("{0} 个启用 / 共 {1} 个", n0, n1), Note(state, "启用项太多，开机明显变慢", "启用项偏多，会拖慢开机", "数量正常"), (state == HealthState.Bad || state == HealthState.Warn) ? "startup-items" : null);
		case "reboot":
			return new HealthItem(id, state, Localization.T("待重启的改动"), (state == HealthState.Warn) ? Localization.T("有") : Localization.T("没有"), Note(state, "有些改动要重启后才生效", "有些改动要重启后才生效", "系统状态干净"), (state == HealthState.Warn) ? "restart" : null);
		case "icons":
			return new HealthItem(id, state, Localization.T("图标缓存"), Size(n0), Note(state, "图标缓存异常大，修一次就回来了", "图标缓存偏大，建议修一次", "大小正常"), (state == HealthState.Bad || state == HealthState.Warn) ? "repair-icons" : null);
		case "dns":
			return new HealthItem(id, state, Localization.T("DNS 配置"), Localization.Fmt("{0} 个 DNS · {1} 张网卡", n0, n1), Note(state, "一张网卡都没配 DNS，域名解析会全挂", "DNS 配置偏少，先刷一遍缓存", "DNS 配置正常", "当前没有联网的网卡"), (state == HealthState.Bad || state == HealthState.Warn) ? "flush-dns" : null);
		case "net":
		{
			bool flag2 = (flag & 1) != 0;
			bool flag3 = (flag & 2) != 0;
			string value2 = (flag3 ? Localization.Fmt("延迟 {0} ms", n0) : Localization.T("外网不通"));
			string note;
			if (flag2 & flag3)
			{
				note = Localization.T("DNS 与外网都通");
			}
			else if (flag2)
			{
				note = Localization.T("域名能解析，但外网连不通");
			}
			else
			{
				note = (flag3 ? Localization.T("外网能连，但域名解析失败") : Localization.T("都不通，检查网卡和路由器"));
			}
			return new HealthItem(id, state, Localization.T("网络连通"), value2, note, (state == HealthState.Ok) ? null : "reset-network");
		}
		case "battery":
			return new HealthItem(id, state, Localization.T("电池健康"), Localization.Fmt("{0}% · {1} 次循环", flag, n2), Note(state, "健康度太低，差不多该换电池了", "续航比新机短一截了", "电池状态良好", "这台机器没有电池"), (state == HealthState.Bad || state == HealthState.Warn) ? "battery" : null);
		case "power":
			if ((ulong)n0 > 2uL)
			{
				goto IL_05d7;
			}
			switch ((int)n0)
			{
			case 0:
				break;
			case 1:
				goto IL_05bb;
			case 2:
				goto IL_05c9;
			default:
				goto IL_05d7;
			}
			text = Localization.T("平衡");
			goto IL_05e3;
		case "time":
		{
			string value = n0 switch
			{
				4L => Localization.T("已禁用"), 
				3L => Localization.T("手动校时"), 
				_ => Localization.T("自动校时"), 
			};
			return new HealthItem(id, state, Localization.T("自动校时"), value, Note(state, "自动校时被关掉了，时间会慢慢漂", "自动校时被关掉了，时间会慢慢漂", "自动校时正常"), (state == HealthState.Warn || state == HealthState.Bad) ? "repair-time" : null);
		}
		case "uptime":
		{
			long num = n0 / 86400;
			long num2 = n0 % 86400 / 3600;
			return new HealthItem(id, state, Localization.T("连续运行时长"), Localization.Fmt("{0} 天 {1} 小时", num, num2), Note(state, "跑太久了，重启一次更稳", "跑得有点久，找时间重启一次", "运行时长正常"), (state == HealthState.Bad || state == HealthState.Warn) ? "restart" : null);
		}
		case "devices":
		{
			string value3 = Localization.Fmt("{0} 个异常 · 共 {1} 个设备", n0, n1);
			return new HealthItem(id, state, Localization.T("设备状态"), value3, Note(state, "有设备带故障编号，相关功能可能用不了", "有疑似异常的设备，多半是驱动没装好", "设备都正常", "读不到设备列表"), (state == HealthState.Bad || state == HealthState.Warn) ? "devices" : null);
		}
		case "storage":
			if (state == HealthState.Skip)
			{
				return new HealthItem(id, state, Localization.T("硬盘健康"), "—", Localization.T("这块盘问不出健康状态"), null);
			}
			return new HealthItem(id, state, Localization.T("硬盘健康"), (flag != 0L) ? Localization.T("报即将故障") : Localization.T("未报故障"), Note(state, "硬盘自己报了即将故障，先备份要紧", "硬盘状态存疑，建议先备份", "系统盘未报故障", "这块盘问不出健康状态"), (state == HealthState.Bad) ? "devices" : null);
		default:
			{
				return new HealthItem(id, state, id, "—", string.Empty, null);
			}
			IL_05c9:
			text = Localization.T("节能");
			goto IL_05e3;
			IL_05bb:
			text = Localization.T("高性能");
			goto IL_05e3;
			IL_05d7:
			text = Localization.T("自定义");
			goto IL_05e3;
			IL_05e3:
			text2 = text;
			value5 = ((n1 == 0L) ? Localization.T("从不关屏") : Localization.Fmt("{0} · {1} 分钟关屏", text2, n1 / 60));
			return new HealthItem(id, state, Localization.T("电源方案"), value5, Note(state, "省电方案会让电脑明显变慢", "插电时从不关屏，长期挂着费电也积热", "方案正常"), (state == HealthState.Warn || state == HealthState.Bad) ? "repair-power" : null);
		}
	}

	private static string Note(HealthState state, string bad, string warn, string ok, string skip = "")
	{
		return state switch
		{
			HealthState.Bad => Localization.T(bad), 
			HealthState.Warn => Localization.T(warn), 
			HealthState.Skip => Localization.T((skip.Length > 0) ? skip : "不适用"), 
			_ => Localization.T(ok), 
		};
	}

	private static string Size(long bytes)
	{
		return SystemInfoService.FormatSizeBytes((ulong)Math.Max(0L, bytes));
	}

	public static (int Attention, int Total) Summary(IEnumerable<HealthItem> items)
	{
		IList<HealthItem> list = (items as IList<HealthItem>) ?? items.ToList();
		return (Attention: Enumerable.Count(list, (HealthItem item) => item.Warning), Total: list.Count);
	}
}
