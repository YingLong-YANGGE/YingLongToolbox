using System;

namespace YingLong.Shell.Models;

public sealed class TrayFooterItem
{
	public string Label { get; init; } = string.Empty;

	public Action? Command { get; init; }

	public bool Destructive { get; init; }
}
