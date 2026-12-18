using System;
using System.Runtime.InteropServices;

namespace YingLong.Service;

internal static class CoreLink
{
	private const string Library = "YingLong.Core.dll";

	private static readonly string? SignatureError = KernelSignature.Verify();

	private static string _lastError = string.Empty;

	public static bool IsElevated
	{
		get
		{
			if (SignatureError != null)
			{
				return false;
			}
			try
			{
				return YL_IsElevated() == 1;
			}
			catch (DllNotFoundException)
			{
				return false;
			}
		}
	}

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_IsElevated();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetLastMessage();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_Shutdown();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_Restart();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_AdvancedRestart();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_OpenFirmwareSettings();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_Hibernate();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_Sleep();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_LockWorkstation();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_FlushDnsCache();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_RepairShellIcons(int flags);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_ListPowerSchemes();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint YL_GetPowerSchemesJson();

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetActivePowerScheme([MarshalAs(UnmanagedType.LPWStr)] string guid);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetPowerTimeouts(out uint acVideo, out uint dcVideo, out uint acSleep, out uint dcSleep);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_SetPowerTimeouts(uint acVideo, uint dcVideo, uint acSleep, uint dcSleep);

	[DllImport("YingLong.Core.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern int YL_GetBatteryInfo(out int present, out int percent, out int acOnline, out int charging, out uint designedMwh, out uint fullMwh, out uint remainMwh, out uint cycleCount);

	public static (int Status, string Message) Execute(string key)
	{
		if (SignatureError != null)
		{
			return (Status: 1, Message: SignatureError);
		}
		try
		{
			int num = key switch
			{
				"shutdown" => YL_Shutdown(), 
				"restart" => YL_Restart(), 
				"advanced-restart" => YL_AdvancedRestart(), 
				"firmware" => YL_OpenFirmwareSettings(), 
				"hibernate" => YL_Hibernate(), 
				"sleep" => YL_Sleep(), 
				"lock" => YL_LockWorkstation(), 
				"flush-dns" => YL_FlushDnsCache(), 
				"repair-icons" => YL_RepairShellIcons(3), 
				_ => -1, 
			};
			if (num == -1)
			{
				return (Status: 1, Message: "功能层不认识这个动作：" + key);
			}
			string text = Marshal.PtrToStringUni(YL_GetLastMessage());
			_lastError = (string.IsNullOrEmpty(text) ? string.Empty : text);
			return (Status: num, Message: string.IsNullOrEmpty(text) ? DefaultMessage(key, num) : text);
		}
		catch (DllNotFoundException)
		{
			return (Status: 1, Message: "未找到原生内核 YingLong.Core.dll，请确认它与程序在同一目录");
		}
		catch (Exception ex2)
		{
			return (Status: 1, Message: "执行失败：" + ex2.Message);
		}
	}

	private static string DefaultMessage(string key, int status)
	{
		return status switch
		{
			0 => (!(key == "lock")) ? "操作已提交" : "已锁屏", 
			2 => "该操作需要管理员权限", 
			_ => (_lastError.Length > 0) ? _lastError : "操作失败", 
		};
	}

	private static string LastMessage()
	{
		string text = Marshal.PtrToStringUni(YL_GetLastMessage());
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return string.Empty;
	}

	public static BatteryInfo? ReadBattery()
	{
		try
		{
			if (YL_GetBatteryInfo(out var present, out var percent, out var acOnline, out var charging, out var designedMwh, out var fullMwh, out var remainMwh, out var cycleCount) != 0)
			{
				return null;
			}
			return new BatteryInfo(present != 0, percent, acOnline != 0, charging != 0, designedMwh, fullMwh, remainMwh, cycleCount);
		}
		catch (DllNotFoundException)
		{
			return null;
		}
	}

	public static string ListPowerSchemes()
	{
		try
		{
			YL_ListPowerSchemes();
			return Marshal.PtrToStringUTF8(YL_GetPowerSchemesJson()) ?? "[]";
		}
		catch (DllNotFoundException)
		{
			return "[]";
		}
	}

	public static (uint AcVideo, uint DcVideo, uint AcSleep, uint DcSleep) ReadTimeouts()
	{
		try
		{
			if (YL_GetPowerTimeouts(out var acVideo, out var dcVideo, out var acSleep, out var dcSleep) != 0)
			{
				return (AcVideo: 0u, DcVideo: 0u, AcSleep: 0u, DcSleep: 0u);
			}
			return (AcVideo: acVideo, DcVideo: dcVideo, AcSleep: acSleep, DcSleep: dcSleep);
		}
		catch (DllNotFoundException)
		{
			return (AcVideo: 0u, DcVideo: 0u, AcSleep: 0u, DcSleep: 0u);
		}
	}

	public static (int Status, string Message) SetActiveScheme(string guid)
	{
		try
		{
			return (Status: YL_SetActivePowerScheme(guid), Message: LastMessage());
		}
		catch (Exception ex)
		{
			return (Status: 1, Message: "切换电源方案失败：" + ex.Message);
		}
	}

	public static (int Status, string Message) SetTimeouts(uint acVideo, uint dcVideo, uint acSleep, uint dcSleep)
	{
		try
		{
			return (Status: YL_SetPowerTimeouts(acVideo, dcVideo, acSleep, dcSleep), Message: LastMessage());
		}
		catch (Exception ex)
		{
			return (Status: 1, Message: "写入电源超时失败：" + ex.Message);
		}
	}
}
