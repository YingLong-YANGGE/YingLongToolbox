using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace YingLong.Shell.Services;

internal static class TrayService
{
	internal sealed record TrayIconSpec(string Tip, string? IconPath = null, bool Hidden = false);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void TrayEventCallback(int id, int evt);

	private static TrayEventCallback? _callback;

	private static readonly HashSet<int> Visible = new HashSet<int>();

	private static readonly HashSet<int> Hidden = new HashSet<int>();

	public static bool IsAnyVisible => VisibleCount > 0;

	public static int VisibleCount => Visible.Count - Hidden.Count;

	public static event Action<int, bool>? Clicked;

	public static bool IsVisible(int id)
	{
		return Visible.Contains(id);
	}

	public static void Notify(int id, string title, string text, bool failure = false, string? actionIconPath = null)
	{
		if (Visible.Contains(id))
		{
			NativeCore.TrayNotify(id, title, Shorten(text, 180), failure ? 2 : 0, actionIconPath);
		}
	}

	private static string Shorten(string text, int max)
	{
		string text2 = text.Replace("\r", " ").Replace("\n", " ").Trim();
		if (text2.Length > max)
		{
			return text2.Substring(0, max - 1) + "…";
		}
		return text2;
	}

	public static NativeResult Sync(IReadOnlyDictionary<int, TrayIconSpec> desired)
	{
		if (_callback == null)
		{
			_callback = OnTrayEvent;
		}
		NativeCore.TraySetCallback(Marshal.GetFunctionPointerForDelegate(_callback));
		foreach (int item in Visible.ToList())
		{
			if (!desired.ContainsKey(item))
			{
				NativeCore.TrayRemoveIcon(item);
				Visible.Remove(item);
				Hidden.Remove(item);
			}
		}
		NativeResult nativeResult = NativeResult.Failure("没有任何托盘图标");
		foreach (KeyValuePair<int, TrayIconSpec> item2 in desired)
		{
			if (Visible.Contains(item2.Key) && Hidden.Contains(item2.Key) == item2.Value.Hidden)
			{
				NativeCore.TraySetTip(item2.Key, item2.Value.Tip);
				continue;
			}
			if (Visible.Contains(item2.Key))
			{
				NativeCore.TrayRemoveIcon(item2.Key);
				Visible.Remove(item2.Key);
				Hidden.Remove(item2.Key);
			}
			nativeResult = (item2.Value.Hidden ? NativeCore.TrayAddIconHidden(item2.Key, item2.Value.Tip, item2.Value.IconPath) : NativeCore.TrayAddIcon(item2.Key, item2.Value.Tip, item2.Value.IconPath));
			if (nativeResult.IsOk)
			{
				Visible.Add(item2.Key);
				if (item2.Value.Hidden)
				{
					Hidden.Add(item2.Key);
				}
				else
				{
					Hidden.Remove(item2.Key);
				}
			}
		}
		return nativeResult;
	}

	public static void RemoveAll()
	{
		NativeCore.TrayRemoveAll();
		Visible.Clear();
		Hidden.Clear();
	}

	private static void OnTrayEvent(int id, int evt)
	{
		Clicked?.Invoke(id, evt == 2);
	}
}
