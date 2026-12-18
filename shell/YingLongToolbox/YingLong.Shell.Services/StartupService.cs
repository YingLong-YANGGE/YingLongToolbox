using System.Collections.Generic;
using System.Text.Json;
using YingLong.Shell.Models;

namespace YingLong.Shell.Services;

internal static class StartupService
{
	public static (NativeResult Result, List<StartupItem> Items) List()
	{
		var (nativeResult, json) = NativeCore.ReadStartupItems();
		if (!nativeResult.IsOk)
		{
			return (Result: nativeResult, Items: new List<StartupItem>());
		}
		List<StartupItem> list = new List<StartupItem>();
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
			{
				string text = Text(item, "id");
				if (text.Length != 0)
				{
					list.Add(new StartupItem(text, Text(item, "name"), Text(item, "command"), Text(item, "path"), Text(item, "file"), Text(item, "source"), Text(item, "group"), Flag(item, "enabled"), Flag(item, "toggleable"), Flag(item, "task"), Flag(item, "once")));
				}
			}
		}
		catch (JsonException)
		{
			return (Result: NativeResult.Failure("启动项列表解析失败"), Items: new List<StartupItem>());
		}
		return (Result: nativeResult, Items: list);
	}

	public static NativeResult SetEnabled(StartupItem item, bool enabled)
	{
		return NativeCore.SetStartupItemEnabled(item.Id, enabled);
	}

	private static string Text(JsonElement element, string name)
	{
		if (!element.TryGetProperty(name, out var value))
		{
			return string.Empty;
		}
		return value.GetString() ?? string.Empty;
	}

	private static bool Flag(JsonElement element, string name)
	{
		if (element.TryGetProperty(name, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}
}
