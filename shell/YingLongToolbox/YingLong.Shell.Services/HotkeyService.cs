using System.Collections.Generic;
using System.Linq;

namespace YingLong.Shell.Services;

internal static class HotkeyService
{
	public const string CommandPanelKey = "command-panel";

	private static HotkeyManager? _manager;

	private static MainWindow? _window;

	public static bool Ready => _manager != null;

	public static string CommandPanelCombo
	{
		get
		{
			if (!SettingsService.Current.Hotkeys.TryGetValue("command-panel", out string value))
			{
				return string.Empty;
			}
			return value ?? string.Empty;
		}
	}

	public static void Initialize(MainWindow window)
	{
		_window = window;
		_manager = new HotkeyManager(window);
		ApplyAll();
	}

	public static void ApplyAll()
	{
		if (_manager != null && (object)_window != null)
		{
			_manager.Clear();
			KeyValuePair<string, string>[] array = SettingsService.Current.Hotkeys.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				KeyValuePair<string, string> keyValuePair = array[i];
				Register(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}

	public static string Set(string actionKey, string combo)
	{
		SettingsService.SetHotkey(actionKey, combo);
		return Register(actionKey, combo);
	}

	public static void Clear(string actionKey)
	{
		SettingsService.SetHotkey(actionKey, null);
		_manager?.Unregister(actionKey);
	}

	public static bool IsActive(string actionKey)
	{
		return _manager?.IsRegistered(actionKey) ?? false;
	}

	private static string Register(string actionKey, string combo)
	{
		if (_manager == null || (object)_window == null || string.IsNullOrWhiteSpace(combo))
		{
			return "";
		}
		if (!HotkeyManager.TryParse(combo, out var modifiers, out var virtualKey))
		{
			return "组合键格式不认识";
		}
		if (!_manager.Register(actionKey, modifiers, virtualKey, () =>
		{
			Run(actionKey);
		}))
		{
			return "已被系统或其他程序占用";
		}
		return "";
	}

	private static void Run(string actionKey)
	{
		if ((object)_window != null)
		{
			if (actionKey == "command-panel")
			{
				_window.OpenCommandPalette();
			}
			else
			{
				_window.RunKeyAsync(actionKey, fromTray: true);
			}
		}
	}
}
