using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using YingLong.Shell.Models;

namespace YingLong.Shell.Services;

internal static class NetworkPlusService
{
	private sealed class AdapterDto
	{
		public string alias { get; set; } = string.Empty;

		public string desc { get; set; } = string.Empty;

		public string guid { get; set; } = string.Empty;

		public int index { get; set; }

		public bool up { get; set; }

		public string ipv4 { get; set; } = string.Empty;

		public bool dhcp { get; set; }

		public bool dnsAuto { get; set; }

		public List<string> dns { get; set; } = new List<string>();
	}

	private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	public static async Task<(NativeResult Result, List<NetworkAdapterInfo> Items)> LoadAdaptersAsync()
	{
		(NativeResult, string) tuple = await Task.Run((Func<(NativeResult, string)>)NativeCore.LoadNetworkAdapters);
		NativeResult item = tuple.Item1;
		string item2 = tuple.Item2;
		List<NetworkAdapterInfo> list = new List<NetworkAdapterInfo>();
		try
		{
			foreach (AdapterDto item3 in JsonSerializer.Deserialize<List<AdapterDto>>(item2, Options) ?? new List<AdapterDto>())
			{
				list.Add(new NetworkAdapterInfo(item3.alias, item3.desc, item3.guid, item3.index, item3.up, item3.ipv4, item3.dhcp, item3.dnsAuto, item3.dns));
			}
		}
		catch (JsonException)
		{
			list.Clear();
		}
		return (Result: item, Items: list.OrderByDescending((NetworkAdapterInfo networkAdapterInfo) => networkAdapterInfo.Up).ThenBy((NetworkAdapterInfo networkAdapterInfo) => networkAdapterInfo.Alias, StringComparer.CurrentCulture).ToList());
	}

	public static async Task<NativeResult> ApplyDnsAsync(string alias, string servers)
	{
		string actionKey = "dns-set:" + alias + "|" + servers;
		return (!NativeCore.IsElevated) ? (await ElevationService.RunElevatedAsync(actionKey)) : (await Task.Run(() => NativeCore.SetAdapterDns(alias, servers)));
	}

	public static Task<(NativeResult Result, string Text)> LoadHostsAsync()
	{
		return Task.Run((Func<(NativeResult, string)>)NativeCore.LoadHosts);
	}

	public static async Task<NativeResult> SaveHostsAsync(string text)
	{
		if (NativeCore.IsElevated)
		{
			return await Task.Run(() => NativeCore.SaveHosts(text));
		}
		string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox");
		Directory.CreateDirectory(text2);
		await File.WriteAllTextAsync(Path.Combine(text2, "hosts.new"), text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		return await ElevationService.RunElevatedAsync("hosts-save");
	}

	public static Task<(NativeResult Result, bool Enabled, string Server, string Bypass)> LoadProxyAsync()
	{
		return Task.Run((Func<(NativeResult, bool, string, string)>)NativeCore.LoadProxy);
	}

	public static async Task<NativeResult> SaveProxyAsync(bool enabled, string server, string bypass)
	{
		return await Task.Run(() => NativeCore.SaveProxy(enabled, server, bypass));
	}
}
