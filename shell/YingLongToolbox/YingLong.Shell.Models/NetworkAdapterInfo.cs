using System.Collections.Generic;
using YingLong.Shell.Services;

namespace YingLong.Shell.Models;

public sealed class NetworkAdapterInfo
{
	public string Alias { get; }

	public string Description { get; }

	public string Guid { get; }

	public int Index { get; }

	public bool Up { get; }

	public string Ipv4 { get; }

	public bool Dhcp { get; }

	public bool DnsAuto { get; }

	public IReadOnlyList<string> Dns { get; }

	public string Display
	{
		get
		{
			if (!Up)
			{
				return Localization.Fmt("{0}（未连接）", Alias);
			}
			return Alias;
		}
	}

	public string DetailText
	{
		get
		{
			string value = ((Ipv4.Length == 0) ? Localization.T("没有 IPv4 地址") : Ipv4);
			string value2 = (DnsAuto ? Localization.T("自动获取 DNS") : Localization.T("手动指定 DNS"));
			string value3 = ((Dns.Count == 0) ? Localization.T("DNS 未设置") : string.Join(" / ", Dns));
			return $"{Description} · {value} · {value2} · {value3}";
		}
	}

	public string DnsText
	{
		get
		{
			if (Dns.Count != 0)
			{
				return string.Join(", ", Dns);
			}
			return string.Empty;
		}
	}

	public NetworkAdapterInfo(string alias, string description, string guid, int index, bool up, string ipv4, bool dhcp, bool dnsAuto, IReadOnlyList<string> dns)
	{
		Alias = alias;
		Description = description;
		Guid = guid;
		Index = index;
		Up = up;
		Ipv4 = ipv4;
		Dhcp = dhcp;
		DnsAuto = dnsAuto;
		Dns = dns;
	}
}
