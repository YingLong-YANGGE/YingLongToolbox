using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace YingLong.Shell.Services;

internal static class DiagService
{
	private const int SystemLimit = 60;

	private const int AppLimit = 40;

	private static string LastError { get; set; } = string.Empty;

	public static Task<(List<DiagEvent> Events, CrashSummary Summary, string Error)> LoadAsync()
	{
		return Task.Run(() => Load());
	}

	private static (List<DiagEvent> Events, CrashSummary Summary, string Error) Load()
	{
		List<DiagEvent> list = new List<DiagEvent>();
		LastError = string.Empty;
		try
		{
			list.AddRange(ReadChannel("System", 60));
			list.AddRange(ReadChannel("Application", 40));
		}
		catch (Exception ex)
		{
			LastError = Localization.Fmt("读日志失败：{0}", ex.Message);
		}
		string lastError = LastError;
		list = list.OrderByDescending((DiagEvent item) => item.Time).ToList();
		return (Events: list, Summary: ReadCrashes(), Error: lastError);
	}

	private static List<DiagEvent> ReadChannel(string channel, int limit)
	{
		List<DiagEvent> list = new List<DiagEvent>();
		string newLine = Environment.NewLine;
		InlineArray16<string> buffer = default;
		buffer[0] = "$ErrorActionPreference = 'Stop'";
		buffer[1] = "try {";
		buffer[2] = $"  $items = Get-WinEvent -FilterHashtable @{{LogName='{channel}'; Level=1,2}} -MaxEvents {limit} -ErrorAction Stop |";
		buffer[3] = "    ForEach-Object {";
		buffer[4] = "      [pscustomobject]@{";
		buffer[5] = "        time = $_.TimeCreated.ToString('yyyy-MM-dd HH:mm:ss')";
		buffer[6] = "        level = [int]$_.Level";
		buffer[7] = "        provider = [string]$_.ProviderName";
		buffer[8] = "        id = [int]$_.Id";
		buffer[9] = "        message = [string]$_.Message";
		buffer[10] = "      }";
		buffer[11] = "    }";
		buffer[12] = "  ConvertTo-Json -InputObject @($items) -Depth 3 -Compress";
		buffer[13] = "} catch {";
		buffer[14] = "  'ERROR ' + $_.Exception.Message";
		buffer[15] = "}";
		string contents = string.Join(newLine, (ReadOnlySpan<string?>)buffer);
		string text = Path.Combine(Path.GetTempPath(), $"yinglong-diag-{Guid.NewGuid():N}.ps1");
		string path = Path.Combine(Path.GetTempPath(), $"yinglong-diag-{Guid.NewGuid():N}.json");
		try
		{
			File.WriteAllText(text, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			using Process process = Process.Start(new ProcessStartInfo("powershell.exe")
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + text + "\""
			});
			if (process == null)
			{
				return list;
			}
			string text2 = process.StandardOutput.ReadToEnd();
			process.StandardError.ReadToEnd();
			process.WaitForExit(30000);
			text2 = text2.Trim();
			if (text2.Length == 0 || text2.StartsWith("ERROR", StringComparison.Ordinal))
			{
				LastError = ((text2.Length == 0) ? Localization.T("日志查询没有返回内容") : text2.Substring(6).Trim());
				return list;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(text2);
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement jsonElement = ((rootElement.ValueKind == JsonValueKind.Array) ? rootElement : default(JsonElement));
			bool flag = rootElement.ValueKind == JsonValueKind.Object;
			IEnumerable<JsonElement> enumerable2;
			if (jsonElement.ValueKind != JsonValueKind.Array)
			{
				IEnumerable<JsonElement> enumerable = ((!flag) ? Array.Empty<JsonElement>() : new JsonElement[1] { rootElement });
				enumerable2 = enumerable;
			}
			else
			{
				IEnumerable<JsonElement> enumerable = jsonElement.EnumerateArray();
				enumerable2 = enumerable;
			}
			foreach (JsonElement item in enumerable2)
			{
				DateTime.TryParse(item.TryGetProperty("time", out var value) ? (value.GetString() ?? "") : "", out var result);
				int num = ((item.TryGetProperty("level", out var value2) && value2.ValueKind == JsonValueKind.Number) ? value2.GetInt32() : 2);
				list.Add(new DiagEvent((result == default(DateTime)) ? DateTime.Now : result, channel, (num == 1) ? Localization.T("严重") : Localization.T("错误"), item.TryGetProperty("provider", out var value3) ? (value3.GetString() ?? "") : "", item.TryGetProperty("id", out var value4) ? value4.GetInt32() : 0, item.TryGetProperty("message", out var value5) ? (value5.GetString() ?? "") : ""));
			}
		}
		catch (Exception ex)
		{
			LastError = Localization.Fmt("读日志失败：{0}", ex.Message);
		}
		finally
		{
			TryDelete(text);
			TryDelete(path);
		}
		return list;
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	private static CrashSummary ReadCrashes()
	{
		int minidumpCount = 0;
		string latestDump = string.Empty;
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Minidump");
			if (Directory.Exists(path))
			{
				List<FileInfo> list = (from file in new DirectoryInfo(path).GetFiles("*.dmp")
					orderby file.LastWriteTime descending
					select file).ToList();
				minidumpCount = list.Count;
				if (list.Count > 0)
				{
					latestDump = list[0].LastWriteTime.ToString("MM-dd HH:mm");
				}
			}
		}
		catch
		{
		}
		int werCount = 0;
		try
		{
			InlineArray5<string> buffer = default;
			buffer[0] = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			buffer[1] = "Microsoft";
			buffer[2] = "Windows";
			buffer[3] = "WER";
			buffer[4] = "ReportArchive";
			string path2 = Path.Combine(buffer);
			if (Directory.Exists(path2))
			{
				werCount = Directory.GetDirectories(path2).Length;
			}
		}
		catch
		{
		}
		return new CrashSummary(minidumpCount, latestDump, werCount);
	}

	public static async Task<string?> ExportAsync(IReadOnlyList<DiagEvent> events, CrashSummary summary)
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
		string file = Path.Combine(path, Localization.Fmt("应龙工具箱-诊断-{0}.txt", DateTime.Now.ToString("yyyyMMdd-HHmmss")));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Localization.T("应龙工具箱 · 系统诊断清单"));
		stringBuilder.AppendLine(Localization.Fmt("导出时间：{0}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
		stringBuilder.AppendLine(Localization.Fmt("崩溃概况：{0}", summary.Text));
		stringBuilder.AppendLine(Localization.Fmt("日志条目：{0} 条（System 60 条上限、Application 40 条上限）", events.Count));
		stringBuilder.AppendLine();
		foreach (DiagEvent @event in events)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 4, stringBuilder2);
			handler.AppendLiteral("[");
			handler.AppendFormatted(@event.TimeText);
			handler.AppendLiteral("] [");
			handler.AppendFormatted(@event.Channel);
			handler.AppendLiteral("] [");
			handler.AppendFormatted(@event.Level);
			handler.AppendLiteral("] ");
			handler.AppendFormatted(@event.SourceText);
			stringBuilder2.AppendLine(ref handler);
			stringBuilder.AppendLine(@event.Message.Trim());
			stringBuilder.AppendLine();
		}
		try
		{
			await File.WriteAllTextAsync(file, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return file;
		}
		catch
		{
			return null;
		}
	}
}
