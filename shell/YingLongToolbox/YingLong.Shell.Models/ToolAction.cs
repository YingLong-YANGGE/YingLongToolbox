using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using YingLong.Shell.Services;
using YingLong.Shell.Views;

namespace YingLong.Shell.Models;

public sealed class ToolAction : INotifyPropertyChanged
{
	private readonly string _title;

	private readonly string _description;

	private string? _stateNote;

	private static readonly FontFamily PhosphorIcons = new FontFamily("ms-appx:///Assets/Fonts/Phosphor-Heavy.ttf#Phosphor-Heavy");

	private static readonly FontFamily FluentFilledIcons = new FontFamily("ms-appx:///Assets/Fonts/FluentSystemIcons-Filled.ttf#FluentSystemIcons-Filled");

	private static readonly FontFamily SegoeIcons = new FontFamily("Segoe Fluent Icons,Segoe MDL2 Assets");

	private static readonly Dictionary<string, string[]> Aliases = new Dictionary<string, string[]>
	{
		["shutdown"] = new string[3] { "关机", "关闭计算机", "poweroff" },
		["restart"] = new string[3] { "重启", "重新启动", "reboot" },
		["advanced-restart"] = new string[3] { "高级启动", "winre", "疑难解答" },
		["firmware"] = new string[3] { "bios", "uefi", "固件" },
		["hibernate"] = new string[1] { "休眠" },
		["sleep"] = new string[2] { "睡眠", "待机" },
		["desktop-icons"] = new string[3] { "桌面图标", "隐藏图标", "显示图标" },
		["flush-dns"] = new string[3] { "dns", "刷新", "解析" },
		["net-diag"] = new string[4] { "网络", "检测", "诊断", "ping" },
		["reset-network"] = new string[4] { "网络", "重置", "winsock", "tcp" },
		["sysinfo"] = new string[4] { "系统信息", "配置", "内存", "cpu" },
		["startup-items"] = new string[4] { "启动项", "开机", "自启", "自启动" },
		["tray"] = new string[4] { "托盘", "通知区域", "菜单", "tray" },
		["lock"] = new string[2] { "锁屏", "锁定" },
		["taskmgr"] = new string[2] { "任务管理器", "进程" },
		["repair-icons"] = new string[3] { "图标", "修复", "缓存" }
	};

	public string Key { get; }

	public FontFamily IconFont
	{
		get
		{
			switch (Key)
			{
			case "firmware":
			case "net-diag":
			case "shutdown":
			case "devices":
			case "restart":
			case "taskmgr":
			case "flush-dns":
			case "hibernate":
			case "desktop-icons":
			case "reset-network":
			case "advanced-restart":
			case "sleep":
			case "repair-icons":
			case "lock":
				return PhosphorIcons;
			default:
				return SegoeIcons;
			}
		}
	}

	public FontFamily BadgeFont
	{
		get
		{
			if (!(Key == "advanced-restart"))
			{
				return SegoeIcons;
			}
			return PhosphorIcons;
		}
	}

	public string Title => Localization.T(_title);

	public string Description => Localization.T(_description);

	public string Glyph { get; }

	public string BadgeGlyph { get; }

	public bool IsAdvancedRestart => false;

	public Visibility GlyphVisibility
	{
		get
		{
			if (!IsAdvancedRestart && (object)VectorGeometry == null)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility CustomIconVisibility
	{
		get
		{
			if (!IsAdvancedRestart)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Geometry? IconGeometry
	{
		get
		{
			if (!IsAdvancedRestart)
			{
				return null;
			}
			return AdvancedRestartIcon.Geometry;
		}
	}

	public Geometry? VectorGeometry
	{
		get
		{
			if (!IsAdvancedRestart)
			{
				return IconVectors.Get(Glyph);
			}
			return null;
		}
	}

	public Visibility VectorIconVisibility
	{
		get
		{
			if ((object)VectorGeometry != null)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public bool RequiresAdmin { get; }

	public bool RequiresConfirm { get; }

	public string? StateNote
	{
		get
		{
			if (_stateNote != null)
			{
				return Localization.T(_stateNote);
			}
			return null;
		}
		set
		{
			if (!(_stateNote == value))
			{
				_stateNote = value;
				Raise("StateNote");
				Raise("HasStateNote");
			}
		}
	}

	public bool HasStateNote => !string.IsNullOrEmpty(_stateNote);

	public static ToolAction Shutdown { get; } = new ToolAction("shutdown", "关机", "完全关闭计算机，所有程序会被正常退出", "\ue3da", requiresAdmin: true, requiresConfirm: true);

	public static ToolAction Restart { get; } = new ToolAction("restart", "重启", "立即重启计算机，支持应用自动恢复", "\ue036", requiresAdmin: true, requiresConfirm: true);

	public static ToolAction AdvancedRestart { get; } = new ToolAction("advanced-restart", "高级重启", "重启进入高级启动菜单，可进入疑难解答或 WinRE", "\ue270", requiresAdmin: true, requiresConfirm: true);

	public static ToolAction Firmware { get; } = new ToolAction("firmware", "BIOS / UEFI 设置", "重启后直接进入固件设置界面（需 UEFI 引导）", "\ue610", requiresAdmin: true, requiresConfirm: true);

	public static ToolAction Hibernate { get; } = new ToolAction("hibernate", "休眠", "将内存写入磁盘后断电，下次开机恢复现场", "\ue58e", requiresAdmin: true);

	public static ToolAction Sleep { get; } = new ToolAction("sleep", "睡眠", "进入低功耗睡眠，唤醒后立即恢复", "\ue330", requiresAdmin: true);

	public static ToolAction Countdown { get; } = new ToolAction("countdown", "倒计时", "选好电源动作与时长，到点自动执行，桌面面板可随时确认或取消", "\ue916");

	public static ToolAction DesktopIcons { get; } = new ToolAction("desktop-icons", "桌面图标", "显示或隐藏桌面上的系统图标与文件图标", "\ue560");

	public static ToolAction RepairIcons { get; } = new ToolAction("repair-icons", "图标修复", "清理图标缓存与托盘图标历史，并重启资源管理器", "\ue5d4", requiresAdmin: false, requiresConfirm: true);

	public static ToolAction FlushDns { get; } = new ToolAction("flush-dns", "刷新 DNS 缓存", "清空域名解析缓存，修复网址打不开、解析到旧地址", "\ue602");

	public static ToolAction NetDiag { get; } = new ToolAction("net-diag", "网络连通性检测", "检测域名解析与外网连通性，并给出时延和结论", "\ue000");

	public static ToolAction ResetNetwork { get; } = new ToolAction("reset-network", "重置网络协议栈", "重置 Winsock 与 TCP/IP，重启后完全生效", "\ue0f2", requiresAdmin: true, requiresConfirm: true);

	public static ToolAction Lock { get; } = new ToolAction("lock", "锁屏", "立即锁定当前会话，返回登录界面", "\ue308");

	public static ToolAction TaskManager { get; } = new ToolAction("taskmgr", "任务管理器", "打开任务管理器，管理员权限下可查看全部进程", "\ue150");

	public static ToolAction DeviceManager { get; } = new ToolAction("devices", "设备管理器", "打开设备管理器，查看带故障编号的设备与驱动", "\ue562");

	public static ToolAction SysInfo { get; } = new ToolAction("sysinfo", "硬件信息", "查看处理器、内存、磁盘与运行时长等硬件概况", "\ue946");

	public static ToolAction StartupItems { get; } = new ToolAction("startup-items", "开机启动项", "查看登录时自动运行的程序，可直接启用或禁用", "\ue8fd");

	public static ToolAction TrayMenu { get; } = new ToolAction("tray", "托盘操作", "常驻通知区域，右键图标即可直接执行常用操作", "\ue700");

	public static IReadOnlyList<ActionGroup> Groups { get; } = new ActionGroup[2]
	{
		new ActionGroup("power", "电源与启动", "关机、重启、BIOS 与睡眠，均需要管理员权限", new ToolAction[6] { Shutdown, Restart, AdvancedRestart, Firmware, Hibernate, Sleep }),
		new ActionGroup("desktop", "桌面与工具", "切换桌面图标显示、修复图标缓存、锁屏与任务管理器，以及 DNS 与网络排查", new ToolAction[8] { DesktopIcons, RepairIcons, Lock, TaskManager, DeviceManager, FlushDns, NetDiag, ResetNetwork })
	};

	public static IReadOnlyList<ToolAction> Pages { get; } = new ToolAction[4] { SysInfo, StartupItems, Countdown, TrayMenu };

	public static IReadOnlyList<ToolAction> Quick { get; } = new ToolAction[6] { Shutdown, Restart, DeviceManager, NetDiag, TaskManager, StartupItems };

	public static IEnumerable<ToolAction> All { get; } = Groups.SelectMany((ActionGroup group) => group.Items).Concat(Pages);

	public event PropertyChangedEventHandler? PropertyChanged;

	public ToolAction(string key, string title, string description, string glyph, bool requiresAdmin = false, bool requiresConfirm = false, string badgeGlyph = "")
	{
		Key = key;
		_title = title;
		_description = description;
		Glyph = glyph;
		BadgeGlyph = badgeGlyph;
		RequiresAdmin = requiresAdmin;
		RequiresConfirm = requiresConfirm;
	}

	public bool Matches(string keyword)
	{
		string text = keyword.Trim();
		if (text.Length == 0)
		{
			return true;
		}
		if (!Title.Contains(text, StringComparison.OrdinalIgnoreCase) && !Description.Contains(text, StringComparison.OrdinalIgnoreCase) && !Key.Contains(text, StringComparison.OrdinalIgnoreCase))
		{
			if (Aliases.TryGetValue(Key, out string[] value))
			{
				return value.Any((string alias) => alias.Contains(text, StringComparison.OrdinalIgnoreCase));
			}
			return false;
		}
		return true;
	}

	private void Raise([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public static bool IsPowerAction(string key)
	{
		switch (key)
		{
		case "shutdown":
		case "restart":
		case "advanced-restart":
		case "firmware":
		case "hibernate":
		case "sleep":
			return true;
		default:
			return false;
		}
	}
}
