using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace YingLong.Shell.Services;

internal static class FontSupport
{
	private const byte SymbolCharset = 2;

	private static readonly string[] IconFaceHints = new string[11]
	{
		"Fluent Icons", "MDL2", "Segoe Icon", "Segoe UI Emoji", "Segoe UI Symbol", "Wingdings", "Webdings", "Marlett", "Symbol", "Dingbats",
		"Icons"
	};

	private static readonly Dictionary<string, bool> UsableCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private const uint DefaultCharset = 1u;

	public static bool IsUsableForUi(string? family)
	{
		if (string.IsNullOrWhiteSpace(family))
		{
			return true;
		}
		if (UsableCache.TryGetValue(family, out var value))
		{
			return value;
		}
		bool flag = !LooksLikeIconFace(family) && !IsSymbolCharset(family);
		UsableCache[family] = flag;
		return flag;
	}

	public static bool LooksLikeIconFace(string? family)
	{
		if (string.IsNullOrWhiteSpace(family))
		{
			return false;
		}
		string[] iconFaceHints = IconFaceHints;
		foreach (string value in iconFaceHints)
		{
			if (family.Contains(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsSymbolCharset(string family)
	{
		nint num = CreateCompatibleDC(IntPtr.Zero);
		if (num == IntPtr.Zero)
		{
			return false;
		}
		nint num2 = CreateFontW(-16, 0, 0, 0, 400, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u, family);
		if (num2 == IntPtr.Zero)
		{
			DeleteDC(num);
			return false;
		}
		nint num3 = SelectObject(num, num2);
		nint num4 = Marshal.AllocHGlobal(128);
		bool result = false;
		try
		{
			if (GetTextMetricsW(num, num4))
			{
				result = Marshal.ReadByte(num4, 56) == 2;
			}
		}
		finally
		{
			Marshal.FreeHGlobal(num4);
			if (num3 != IntPtr.Zero)
			{
				SelectObject(num, num3);
			}
			DeleteObject(num2);
			DeleteDC(num);
		}
		return result;
	}

	[DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
	private static extern nint CreateFontW(int height, int width, int escapement, int orientation, int weight, uint italic, uint underline, uint strikeOut, uint charSet, uint outPrecision, uint clipPrecision, uint quality, uint pitchAndFamily, string faceName);

	[DllImport("gdi32.dll")]
	private static extern nint CreateCompatibleDC(nint hdc);

	[DllImport("gdi32.dll")]
	private static extern nint SelectObject(nint hdc, nint obj);

	[DllImport("gdi32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetTextMetricsW(nint hdc, nint metrics);

	[DllImport("gdi32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeleteObject(nint obj);

	[DllImport("gdi32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeleteDC(nint hdc);
}
