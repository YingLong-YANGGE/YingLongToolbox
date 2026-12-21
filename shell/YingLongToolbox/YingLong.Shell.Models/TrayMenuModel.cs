using System.Collections.Generic;

namespace YingLong.Shell.Models;

public sealed class TrayMenuModel
{
	public string Title { get; init; } = "应龙工具箱";

	public string Status { get; init; } = string.Empty;

	public List<TrayMenuItem> Actions { get; init; } = new List<TrayMenuItem>();

	public bool SeparateIcons { get; init; }

	public IReadOnlyList<string> GroupOrder { get; init; } = new string[2] { "power", "system" };

	public List<TrayToggleItem> Toggles { get; init; } = new List<TrayToggleItem>();

	public List<TrayFooterItem> Footers { get; init; } = new List<TrayFooterItem>();
}
