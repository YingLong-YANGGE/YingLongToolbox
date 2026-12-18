using System;
using System.Text.Json.Serialization;
using Microsoft.UI.Xaml;
using YingLong.Shell.Services;

namespace YingLong.Shell.Models;

public sealed class ProcessEntry
{
	[JsonPropertyName("pid")]
	public uint Pid { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("mem")]
	public ulong MemoryBytes { get; set; }

	[JsonPropertyName("win")]
	public bool HasWindow { get; set; }

	[JsonPropertyName("title")]
	public string Title { get; set; } = string.Empty;

	[JsonPropertyName("ports")]
	public string Ports { get; set; } = string.Empty;

	[JsonPropertyName("conns")]
	public int Connections { get; set; }

	public bool Busy { get; set; }

	public bool CanAct => !Busy;

	public bool Listens => Ports.Length > 0;

	public Visibility ListenVisibility
	{
		get
		{
			if (!Listens)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string MemoryText
	{
		get
		{
			if (MemoryBytes != 0L)
			{
				return SystemInfoService.FormatSizeBytes(MemoryBytes);
			}
			return "—";
		}
	}

	public string KillText => Localization.T("结束");

	public string PortsText
	{
		get
		{
			if (Ports.Length != 0)
			{
				return Localization.Fmt("端口 {0}", Ports.Replace(",", " · "));
			}
			return string.Empty;
		}
	}

	public string ConnectionsText
	{
		get
		{
			if (Connections <= 0)
			{
				return string.Empty;
			}
			return Localization.Fmt("{0} 条连接", Connections);
		}
	}

	public string MetaText
	{
		get
		{
			string text = Localization.Fmt("PID {0} · {1}", Pid, MemoryText);
			if (Connections <= 0)
			{
				return text;
			}
			return text + " · " + ConnectionsText;
		}
	}

	public string Subtitle
	{
		get
		{
			if (!HasWindow || Title.Length <= 0)
			{
				return Name;
			}
			return Title;
		}
	}

	public bool Matches(string keyword)
	{
		if (!Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) && !Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) && !Ports.Contains(keyword, StringComparison.OrdinalIgnoreCase))
		{
			return Pid.ToString().Contains(keyword, StringComparison.Ordinal);
		}
		return true;
	}
}
