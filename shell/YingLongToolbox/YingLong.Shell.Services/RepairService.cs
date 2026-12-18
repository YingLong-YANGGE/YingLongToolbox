using System;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace YingLong.Shell.Services;

internal static class RepairService
{
	private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static string Folder { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox", "backup");

	public static RepairRecord? Save(string id, string key, string before, string after)
	{
		try
		{
			Directory.CreateDirectory(Folder);
			string text = DateTime.Now.ToString("yyyyMMdd-HHmmss");
			RepairRecord repairRecord = new RepairRecord(id, key, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), before, after, Path.Combine(Folder, text + "-" + key + ".json"));
			File.WriteAllText(repairRecord.File, JsonSerializer.Serialize(repairRecord, Options));
			Prune();
			return repairRecord;
		}
		catch
		{
			return null;
		}
	}

	public static RepairRecord? Latest()
	{
		try
		{
			if (!Directory.Exists(Folder))
			{
				return null;
			}
			string text = Directory.GetFiles(Folder, "*.json").OrderByDescending((string path) => Path.GetFileName(path), StringComparer.Ordinal).FirstOrDefault();
			if (text == null)
			{
				return null;
			}
			RepairRecord repairRecord = JsonSerializer.Deserialize<RepairRecord>(File.ReadAllText(text), Options);
			return ((object)repairRecord == null) ? null : (repairRecord with
			{
				File = text
			});
		}
		catch
		{
			return null;
		}
	}

	public static (bool Ok, string Message) Undo(RepairRecord record)
	{
		string key = record.Key;
		NativeResult nativeResult;
		if (key == "repair-power")
		{
			nativeResult = NativeCore.SetPowerScheme(record.Before);
		}
		else if (key == "repair-time")
		{
			nativeResult = (int.TryParse(record.Before, out var result) ? NativeCore.SetTimeSyncStart(result) : NativeResult.Failure("存档里的原值不是一个数字"));
		}
		else
		{
			nativeResult = NativeResult.Failure("这类修复不支持撤销：" + record.Key);
		}
		NativeResult nativeResult2 = nativeResult;
		if (!nativeResult2.IsOk)
		{
			return (Ok: false, Message: nativeResult2.Message);
		}
		try
		{
			File.Delete(record.File);
		}
		catch
		{
		}
		return (Ok: true, Message: nativeResult2.Message);
	}

	private static void Prune()
	{
		try
		{
			foreach (string item in Directory.GetFiles(Folder, "*.json").OrderByDescending((string path) => Path.GetFileName(path), StringComparer.Ordinal).Skip(50)
				.ToList())
			{
				File.Delete(item);
			}
		}
		catch
		{
		}
	}
}
