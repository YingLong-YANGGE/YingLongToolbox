using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace YingLong.Shell.Services;

public sealed class HotkeyManager : IDisposable
{
	private delegate nint SubclassProc(nint hWnd, uint msg, nint wParam, nint lParam, nuint id, nuint data);

	private const int WM_HOTKEY = 786;

	private const int MOD_ALT = 1;

	private const int MOD_CONTROL = 2;

	private const int MOD_SHIFT = 4;

	private const int MOD_WIN = 8;

	private const int MOD_NOREPEAT = 16384;

	public const int VkSpace = 32;

	private readonly nint _hwnd;

	private readonly SubclassProc _proc;

	private readonly Dictionary<int, HotkeyBinding> _byId = new Dictionary<int, HotkeyBinding>();

	private int _nextId = 22860;

	private bool _disposed;

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool RegisterHotKey(nint hWnd, int id, int fsModifiers, int vk);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool UnregisterHotKey(nint hWnd, int id);

	[DllImport("comctl32.dll", SetLastError = true)]
	private static extern bool SetWindowSubclass(nint hWnd, SubclassProc pfn, nuint id, nuint data);

	[DllImport("comctl32.dll")]
	private static extern bool RemoveWindowSubclass(nint hWnd, SubclassProc pfn, nuint id);

	[DllImport("comctl32.dll")]
	private static extern nint DefSubclassProc(nint hWnd, uint msg, nint wParam, nint lParam);

	public HotkeyManager(Window window)
	{
		_hwnd = WindowNative.GetWindowHandle(window);
		_proc = OnMessage;
		SetWindowSubclass(_hwnd, _proc, 22860u, UIntPtr.Zero);
	}

	public bool Register(string actionKey, int modifiers, int virtualKey, Action callback)
	{
		Unregister(actionKey);
		int num = _nextId++;
		if (!RegisterHotKey(_hwnd, num, modifiers | 0x4000, virtualKey))
		{
			return false;
		}
		_byId[num] = new HotkeyBinding(actionKey, modifiers, virtualKey, callback);
		return true;
	}

	public void Unregister(string actionKey)
	{
		KeyValuePair<int, HotkeyBinding> keyValuePair = _byId.FirstOrDefault((KeyValuePair<int, HotkeyBinding> kv) => kv.Value.ActionKey == actionKey);
		if (!(keyValuePair.Value == null))
		{
			UnregisterHotKey(_hwnd, keyValuePair.Key);
			_byId.Remove(keyValuePair.Key);
		}
	}

	public bool IsRegistered(string actionKey)
	{
		return _byId.Values.Any((HotkeyBinding v) => v.ActionKey == actionKey);
	}

	public void Clear()
	{
		int[] array = _byId.Keys.ToArray();
		foreach (int id in array)
		{
			UnregisterHotKey(_hwnd, id);
		}
		_byId.Clear();
	}

	public static string Format(int modifiers, int virtualKey)
	{
		List<string> list = new List<string>(5);
		if ((modifiers & 2) != 0)
		{
			list.Add("Ctrl");
		}
		if ((modifiers & 1) != 0)
		{
			list.Add("Alt");
		}
		if ((modifiers & 4) != 0)
		{
			list.Add("Shift");
		}
		if ((modifiers & 8) != 0)
		{
			list.Add("Win");
		}
		list.Add(KeyName(virtualKey));
		return string.Join("+", list);
	}

	private static string KeyName(int vk)
	{
		if (vk >= 48 && vk <= 57)
		{
			return ((char)vk).ToString();
		}
		if (vk >= 65 && vk <= 90)
		{
			return ((char)vk).ToString();
		}
		if (vk >= 112 && vk <= 135)
		{
			return "F" + (vk - 111);
		}
		return vk switch
		{
			32 => "Space", 
			13 => "Enter", 
			27 => "Esc", 
			9 => "Tab", 
			8 => "Backspace", 
			44 => "PrintScreen", 
			45 => "Insert", 
			46 => "Delete", 
			36 => "Home", 
			35 => "End", 
			33 => "PageUp", 
			34 => "PageDown", 
			37 => "←", 
			38 => "↑", 
			39 => "→", 
			40 => "↓", 
			186 => ";", 
			187 => "=", 
			188 => ",", 
			189 => "-", 
			190 => ".", 
			191 => "/", 
			192 => "`", 
			219 => "[", 
			220 => "\\", 
			221 => "]", 
			222 => "'", 
			_ => "VK" + vk.ToString("X2"), 
		};
	}

	public static bool TryParse(string text, out int modifiers, out int virtualKey)
	{
		modifiers = 0;
		virtualKey = 0;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string[] array = text.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i];
			bool flag = i == array.Length - 1;
			switch (text2.ToLowerInvariant())
			{
			case "ctrl":
			case "control":
				modifiers |= 2;
				continue;
			case "alt":
				modifiers |= 1;
				continue;
			case "shift":
				modifiers |= 4;
				continue;
			case "win":
				modifiers |= 8;
				continue;
			}
			if (!flag)
			{
				return false;
			}
			int num = NameToVk(text2);
			if (num == 0)
			{
				return false;
			}
			virtualKey = num;
		}
		if (virtualKey != 0)
		{
			return modifiers != 0;
		}
		return false;
	}

	private static int NameToVk(string token)
	{
		if (token.Length == 1)
		{
			char c = char.ToUpperInvariant(token[0]);
			if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z'))
			{
				return c;
			}
		}
		int length = token.Length;
		if ((length == 2 || length == 3) && (token[0] == 'F' || token[0] == 'f') && int.TryParse(token.Substring(1), out var result) && result >= 1 && result <= 24)
		{
			return 111 + result;
		}
		return token.ToLowerInvariant() switch
		{
			"space" => 32, 
			"enter" => 13, 
			"esc" => 27, 
			"tab" => 9, 
			"backspace" => 8, 
			"printscreen" => 44, 
			"insert" => 45, 
			"delete" => 46, 
			"home" => 36, 
			"end" => 35, 
			"pageup" => 33, 
			"pagedown" => 34, 
			"←" => 37, 
			"↑" => 38, 
			"→" => 39, 
			"↓" => 40, 
			";" => 186, 
			"=" => 187, 
			"," => 188, 
			"-" => 189, 
			"." => 190, 
			"/" => 191, 
			"`" => 192, 
			"[" => 219, 
			"\\" => 220, 
			"]" => 221, 
			"'" => 222, 
			_ => 0, 
		};
	}

	private nint OnMessage(nint hWnd, uint msg, nint wParam, nint lParam, nuint id, nuint data)
	{
		if (msg == 786 && _byId.TryGetValue(((IntPtr)wParam).ToInt32(), out HotkeyBinding value))
		{
			value.Callback();
			return IntPtr.Zero;
		}
		return DefSubclassProc(hWnd, msg, wParam, lParam);
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Clear();
			if (_hwnd != IntPtr.Zero)
			{
				RemoveWindowSubclass(_hwnd, _proc, 22860u);
			}
		}
	}
}
