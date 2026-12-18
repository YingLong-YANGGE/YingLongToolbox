using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using YingLong.Shell.Models;

namespace YingLong.Shell.Services;

internal static class ScheduledTaskService
{
	private sealed class Dto
	{
		public string path { get; set; } = string.Empty;

		public string name { get; set; } = string.Empty;

		public string folder { get; set; } = string.Empty;

		public string trigger { get; set; } = string.Empty;

		public string author { get; set; } = string.Empty;

		public string last { get; set; } = string.Empty;

		public string next { get; set; } = string.Empty;

		public int result { get; set; }

		public int state { get; set; }

		public bool enabled { get; set; }
	}

	private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	public static async Task<(NativeResult Result, List<ScheduledTaskEntry> Items)> LoadAsync()
	{
		(NativeResult, string) tuple = await Task.Run((Func<(NativeResult, string)>)NativeCore.LoadScheduledTasks);
		NativeResult item = tuple.Item1;
		string item2 = tuple.Item2;
		List<ScheduledTaskEntry> list = new List<ScheduledTaskEntry>();
		try
		{
			foreach (Dto item3 in JsonSerializer.Deserialize<List<Dto>>(item2, Options) ?? new List<Dto>())
			{
				list.Add(new ScheduledTaskEntry(item3.path, item3.name, item3.folder, item3.trigger, item3.author, item3.last, item3.next, item3.result, item3.state, item3.enabled));
			}
		}
		catch (JsonException)
		{
			list.Clear();
		}
		return (Result: item, Items: list);
	}

	public static async Task<NativeResult> SetEnabledAsync(string path, bool enabled)
	{
		string actionKey = (enabled ? "sched-on:" : "sched-off:") + path;
		return (!NativeCore.IsElevated) ? (await ElevationService.RunElevatedAsync(actionKey)) : (await Task.Run(() => NativeCore.SetScheduledTaskEnabled(path, enabled)));
	}

	public static async Task<NativeResult> RunAsync(string path)
	{
		string actionKey = "sched-run:" + path;
		return (!NativeCore.IsElevated) ? (await ElevationService.RunElevatedAsync(actionKey)) : (await Task.Run(() => NativeCore.RunScheduledTask(path)));
	}
}
