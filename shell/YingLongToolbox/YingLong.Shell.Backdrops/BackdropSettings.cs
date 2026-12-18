using System.Globalization;
using Windows.UI;

namespace YingLong.Shell.Backdrops;

public static class BackdropSettings
{
	public static readonly Color DefaultTintColor = Color.FromArgb(byte.MaxValue, 32, 32, 32);

	public const double DefaultTintOpacity = 0.6;

	public const double DefaultLuminosityOpacity = 0.3;

	public static Color ParseColor(string? text, Color fallback)
	{
		if (!TryParseColor(text, out var color))
		{
			return fallback;
		}
		return color;
	}

	public static bool TryParseColor(string? text, out Color color)
	{
		color = default;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = text.Trim().TrimStart('#');
		if (text2.Length != 6 && text2.Length != 8)
		{
			return false;
		}
		if (!uint.TryParse(text2, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		color = ((text2.Length == 6) ? Color.FromArgb(byte.MaxValue, (byte)(result >> 16), (byte)(result >> 8), (byte)result) : Color.FromArgb((byte)(result >> 24), (byte)(result >> 16), (byte)(result >> 8), (byte)result));
		return true;
	}

	public static string FormatColor(Color color)
	{
		if (color.A == byte.MaxValue)
		{
			return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
		}
		return $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
	}

	public static Color DeriveFallbackColor(Color tint)
	{
		return Color.FromArgb(byte.MaxValue, tint.R, tint.G, tint.B);
	}
}
