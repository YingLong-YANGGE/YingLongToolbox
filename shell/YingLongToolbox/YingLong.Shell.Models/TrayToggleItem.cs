using System;

namespace YingLong.Shell.Models;

public sealed class TrayToggleItem
{
	public string Label { get; init; } = string.Empty;

	public string Glyph { get; init; } = string.Empty;

	public bool IsOn { get; set; }

	public Action<bool>? Changed { get; init; }
}
