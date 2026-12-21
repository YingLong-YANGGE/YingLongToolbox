using System.Collections.Generic;

namespace YingLong.Shell.Services;

internal sealed class AppSettings
{
	public bool TrayEnabled { get; set; } = true;

	public bool Integrated { get; set; }

	public List<string> TrayActions { get; set; } = new List<string>();

	public string Material { get; set; } = "mica";

	public string Theme { get; set; } = "dark";

	public string AccentColor { get; set; } = "#D9B26C";

	public string NavPlacement { get; set; } = "left";

	public string NavSize { get; set; } = "standard";

	public double NavCustomScale { get; set; } = 1.3;

	public bool UseCustomTint { get; set; }

	public string TintColor { get; set; } = "#FFFFFF";

	public double TintOpacity { get; set; }

	public double LuminosityOpacity { get; set; }

	public double WindowScale { get; set; } = 1.0;

	public string FontFamily { get; set; } = "";

	public string FontWeightLevel { get; set; } = "normal";

	public string Language { get; set; } = "zh-Hans";

	public bool TrayIconCustomColor { get; set; }

	public string TrayIconColor { get; set; } = "#1B1B1F";

	public bool AutoStart { get; set; }

	public bool StartHidden { get; set; }

	public Dictionary<string, string> Hotkeys { get; set; } = new Dictionary<string, string>();

	public bool AutoRestorePoint { get; set; }

	public bool MaintenanceEnabled { get; set; }

	public int MaintenanceIntervalDays { get; set; } = 7;

	public bool MaintenanceFlushDns { get; set; } = true;

	public bool MaintenanceRepairIcons { get; set; }

	public string LastMaintenanceUtc { get; set; } = "";

	public string PaletteLastQuery { get; set; } = "";

	public string PaletteLastKey { get; set; } = "";

	public int CountdownSeconds { get; set; } = 30;

	public bool UseCustomFontColor { get; set; }

	public string FontColor { get; set; } = "#FFFFFF";

	public List<string> NavOrder { get; set; } = new List<string>();

	public List<string> TrayActionOrder { get; set; } = new List<string>();

	public List<string> TrayGroupOrder { get; set; } = new List<string>();

	public Dictionary<string, List<string>> HubTabOrder { get; set; } = new Dictionary<string, List<string>>();
}
