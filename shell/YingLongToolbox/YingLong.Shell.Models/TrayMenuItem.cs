using System;

namespace YingLong.Shell.Models;

public sealed class TrayMenuItem
{
	public string Title { get; init; } = string.Empty;

	public string Glyph { get; init; } = string.Empty;

	public string BadgeGlyph { get; init; } = string.Empty;

	public bool IsSeparator { get; init; }

	public bool HasSubmenu { get; init; }

	public string? Key { get; init; }

	public Action? Command { get; init; }

	public static TrayMenuItem Separator()
	{
		return new TrayMenuItem
		{
			IsSeparator = true
		};
	}
}
