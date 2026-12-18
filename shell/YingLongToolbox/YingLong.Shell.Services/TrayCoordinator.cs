using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.UI.Dispatching;
using YingLong.Shell.Models;

namespace YingLong.Shell.Services;

internal static class TrayCoordinator
{
	private delegate nint SubclassProc(nint hWnd, uint msg, nint wParam, nint lParam, nuint idSubclass, nint refData);

	public const int IntegratedIconId = 0;

	private static readonly string AppVersion;

	private static bool _hooked;

	private static bool? _appliedLightScheme;

	private static string? _appliedPalette;

	private static SubclassProc? _subclass;

	private static DispatcherQueue? _uiQueue;

	private static uint _taskbarCreated;

	public static event Action<string>? ActionRequested;

	public static event Action<int>? MenuRequested;

	public static void Apply()
	{
		HookOnce();
		TrayIconAssets.RefreshTheme();
		bool lightTaskbar = TrayIconAssets.LightTaskbar;
		string text = TrayIconAssets.FormatColor(TrayIconAssets.CurrentColor);
		bool? appliedLightScheme = _appliedLightScheme;
		if (appliedLightScheme.HasValue)
		{
			bool valueOrDefault = appliedLightScheme == true;
			if (valueOrDefault != lightTaskbar)
			{
				goto IL_004b;
			}
		}
		if (_appliedPalette != null && _appliedPalette != text)
		{
			goto IL_004b;
		}
		goto IL_0050;
		IL_004b:
		TrayService.RemoveAll();
		goto IL_0050;
		IL_0050:
		_appliedLightScheme = lightTaskbar;
		_appliedPalette = text;
		Dictionary<int, TrayService.TrayIconSpec> dictionary = new Dictionary<int, TrayService.TrayIconSpec>();
		if (SettingsService.Current.TrayEnabled)
		{
			if (SettingsService.Current.Integrated)
			{
				dictionary[0] = new TrayService.TrayIconSpec(Localization.Fmt("应龙工具箱 {0} · 右键打开菜单", AppVersion), TrayIconAssets.AppIconPath);
			}
			else
			{
				dictionary[0] = new TrayService.TrayIconSpec(Localization.T("@product"), TrayIconAssets.AppIconPath, Hidden: true);
				foreach (ToolAction visibleAction in SettingsService.VisibleActions)
				{
					dictionary[IconIdFor(visibleAction.Key)] = new TrayService.TrayIconSpec(visibleAction.Title, TrayIconAssets.PathFor(visibleAction.Key));
				}
			}
		}
		TrayService.Sync(dictionary);
	}

	public static int IconIdFor(string key)
	{
		IReadOnlyList<string> candidateKeys = SettingsService.CandidateKeys;
		for (int i = 0; i < candidateKeys.Count; i++)
		{
			if (candidateKeys[i] == key)
			{
				return i + 1;
			}
		}
		return 0;
	}

	public static ToolAction? ActionForIcon(int iconId)
	{
		if (iconId <= 0 || iconId > SettingsService.TrayCandidates.Count)
		{
			return null;
		}
		return SettingsService.TrayCandidates[iconId - 1];
	}

	public static void Notify(string key, string title, string text, bool failure = false)
	{
		if (SettingsService.Current.TrayEnabled)
		{
			TrayService.Notify(0, title, text, failure, TrayIconAssets.PathFor(key));
		}
	}

	public static void NotifyAny(string title, string text, bool failure = false)
	{
		if (SettingsService.Current.TrayEnabled)
		{
			TrayService.Notify(0, title, text, failure);
		}
	}

	public static void HookExplorerRestart(nint hwnd)
	{
		if (_subclass == null && hwnd != IntPtr.Zero)
		{
			_taskbarCreated = RegisterWindowMessage("TaskbarCreated");
			if (_taskbarCreated != 0)
			{
				_subclass = OnWindowMessage;
				_uiQueue = DispatcherQueue.GetForCurrentThread();
				SetWindowSubclass(hwnd, _subclass, 1u, IntPtr.Zero);
			}
		}
	}

	private static nint OnWindowMessage(nint hWnd, uint msg, nint wParam, nint lParam, nuint id, nint data)
	{
		if (msg == _taskbarCreated)
		{
			TrayService.RemoveAll();
			Apply();
			DispatcherQueue queue = _uiQueue;
			if ((object)queue != null && TrayService.VisibleCount == 0)
			{
				int[] array = new int[3] { 400, 900, 1800 };
				for (int i = 0; i < array.Length; i++)
				{
					Task.Delay(array[i]).ContinueWith((Task _) => queue.TryEnqueue(() =>
					{
						if (TrayService.VisibleCount == 0)
						{
							TrayService.RemoveAll();
							Apply();
						}
					}));
				}
			}
			return IntPtr.Zero;
		}
		return DefSubclassProc(hWnd, msg, wParam, lParam);
	}

	[DllImport("comctl32.dll", SetLastError = true)]
	private static extern bool SetWindowSubclass(nint hWnd, SubclassProc callback, nuint id, nint refData);

	[DllImport("comctl32.dll")]
	private static extern nint DefSubclassProc(nint hWnd, uint msg, nint wParam, nint lParam);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern uint RegisterWindowMessage(string name);

	private static void HookOnce()
	{
		if (_hooked)
		{
			return;
		}
		_hooked = true;
		TrayService.Clicked += (int iconId, bool rightClick) =>
		{
			if (iconId == 0)
			{
				MenuRequested?.Invoke(iconId);
			}
			else
			{
				ToolAction toolAction = ActionForIcon(iconId);
				if (rightClick)
				{
					MenuRequested?.Invoke(iconId);
				}
				else if (toolAction != null)
				{
					ActionRequested?.Invoke(toolAction.Key);
				}
			}
		};
	}

	static TrayCoordinator()
	{
		Version version = typeof(TrayCoordinator).Assembly.GetName().Version;
		AppVersion = (((object)version != null) ? $"{version.Major}.{version.Minor}.{version.Build}" : string.Empty);
	}
}
