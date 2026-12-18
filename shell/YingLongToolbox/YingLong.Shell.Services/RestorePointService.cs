using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace YingLong.Shell.Services;

internal static class RestorePointService
{
	private static readonly HashSet<string> Guarded = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "firmware", "advanced-restart", "reset-network" };

	public static RestorePointFailure LastFailure { get; private set; } = RestorePointFailure.None;

	[DllImport("srclient.dll")]
	private static extern int SRRemoveRestorePoint(int sequence);

	public static async Task<(List<RestorePointEntry> Items, string Error)> ListAsync()
	{
		string newLine = Environment.NewLine;
		InlineArray10<string> buffer = default;
		buffer[0] = "$ErrorActionPreference = 'Stop'";
		buffer[1] = "try {";
		buffer[2] = "  Get-ComputerRestorePoint -ErrorAction Stop | ForEach-Object {";
		buffer[3] = "    $t = ''";
		buffer[4] = "    try { $t = ([datetime]$_.CreationTime).ToString('yyyy-MM-dd HH:mm') } catch { $t = [string]$_.CreationTime }";
		buffer[5] = "    '{0}|{1}|{2}|{3}' -f $_.SequenceNumber, $_.Description, $t, $_.RestorePointType";
		buffer[6] = "  }";
		buffer[7] = "} catch {";
		buffer[8] = "  'ERROR ' + $_.Exception.Message";
		buffer[9] = "}";
		string contents = string.Join(newLine, (ReadOnlySpan<string?>)buffer);
		string file = Path.Combine(Path.GetTempPath(), $"yinglong-list-{Guid.NewGuid():N}.ps1");
		try
		{
			await File.WriteAllTextAsync(file, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			using Process process = Process.Start(new ProcessStartInfo("powershell.exe")
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + file + "\""
			});
			if (process == null)
			{
				return (Items: new List<RestorePointEntry>(), Error: Localization.T("无法启动还原点查询进程"));
			}
			string output = await process.StandardOutput.ReadToEndAsync();
			await process.StandardError.ReadToEndAsync();
			await process.WaitForExitAsync();
			List<RestorePointEntry> list = new List<RestorePointEntry>();
			string item = string.Empty;
			string[] array = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.StartsWith("ERROR ", StringComparison.Ordinal))
				{
					item = text.Substring(6);
					continue;
				}
				string[] array2 = text.Split('|');
				if (array2.Length >= 4 && int.TryParse(array2[0], out var result))
				{
					list.Add(new RestorePointEntry(result, array2[1], array2[2], KindText(array2[3])));
				}
			}
			return (Items: list.OrderByDescending((RestorePointEntry restorePointEntry) => restorePointEntry.Sequence).ToList(), Error: item);
		}
		catch (Exception ex)
		{
			return (Items: new List<RestorePointEntry>(), Error: Localization.Fmt("查询还原点失败：{0}", ex.Message));
		}
		finally
		{
			TryDelete(file);
		}
	}

	private static string KindText(string raw)
	{
		return raw switch
		{
			"0" => Localization.T("应用安装"), 
			"1" => Localization.T("应用卸载"), 
			"6" => Localization.T("还原操作"), 
			"7" => Localization.T("检查点"), 
			"10" => Localization.T("设备驱动安装"), 
			"12" => Localization.T("系统修改"), 
			"13" => Localization.T("系统检查点"), 
			_ => Localization.T("其它"), 
		};
	}

	public static async Task<NativeResult> DeleteAsync(int sequence)
	{
		if (!NativeCore.IsElevated)
		{
			return await ElevationService.RunElevatedAsync($"restore-delete:{sequence}");
		}
		return DeleteDirect(sequence);
	}

	public static NativeResult DeleteDirect(int sequence)
	{
		try
		{
			int num = SRRemoveRestorePoint(sequence);
			return (num == 0) ? new NativeResult(NativeStatus.Ok, Localization.T("已删除这个还原点")) : NativeResult.Failure(Localization.Fmt("删除失败（系统返回 {0}），可能已被系统自动清掉", num));
		}
		catch (Exception ex)
		{
			return NativeResult.Failure(Localization.Fmt("删除失败：{0}", ex.Message));
		}
	}

	public static bool ShouldGuard(string actionKey)
	{
		if (SettingsService.Current.AutoRestorePoint)
		{
			return Guarded.Contains(actionKey);
		}
		return false;
	}

	public static async Task<NativeResult> CreateAsync()
	{
		if (!NativeCore.IsElevated)
		{
			NativeResult nativeResult = await ElevationService.RunElevatedAsync("restore-point");
			LastFailure = ((!nativeResult.IsOk) ? Classify(nativeResult.Message) : RestorePointFailure.None);
			return nativeResult;
		}
		return await CreateDirectAsync();
	}

	private static RestorePointFailure Classify(string message)
	{
		if (message.Contains("24 小时", StringComparison.Ordinal))
		{
			return RestorePointFailure.FrequencyLimit;
		}
		if (message.Contains("系统保护", StringComparison.Ordinal))
		{
			return RestorePointFailure.ProtectionOff;
		}
		return RestorePointFailure.Other;
	}

	public static async Task<NativeResult> CreateDirectAsync()
	{
		LastFailure = RestorePointFailure.None;
		string script = Path.Combine(Path.GetTempPath(), $"yinglong-restore-{Guid.NewGuid():N}.ps1");
		string text = Localization.T("应龙工具箱 自动还原点").Replace("'", "''");
		string newLine = Environment.NewLine;
		_003C_003Ey__InlineArray38<string> buffer = default;
		buffer[0] = "$ErrorActionPreference = 'Stop'";
		buffer[1] = "try {";
		buffer[2] = "  $before = 0";
		buffer[3] = "  try {";
		buffer[4] = "    $points = Get-ComputerRestorePoint -ErrorAction Stop";
		buffer[5] = "    if ($points) { $before = [int](($points | Measure-Object -Property SequenceNumber -Maximum).Maximum) }";
		buffer[6] = "  } catch { }";
		buffer[7] = "";
		buffer[8] = "  $enableErrors = @()";
		buffer[9] = "  $null = Enable-ComputerRestore -Drive \"$env:SystemDrive\\\" -ErrorAction SilentlyContinue -ErrorVariable enableErrors";
		buffer[10] = "  if ($enableErrors.Count -gt 0) {";
		buffer[11] = "    'PROTECT ' + ($enableErrors | Out-String).Trim()";
		buffer[12] = "    exit 0";
		buffer[13] = "  }";
		buffer[14] = "";
		buffer[15] = "  $warnings = @()";
		buffer[16] = "  Checkpoint-Computer -Description '" + text + "' -RestorePointType 'MODIFY_SETTINGS' -WarningVariable warnings -WarningAction SilentlyContinue -ErrorAction Stop";
		buffer[17] = "";
		buffer[18] = "  $after = 0";
		buffer[19] = "  try {";
		buffer[20] = "    $points = Get-ComputerRestorePoint -ErrorAction Stop";
		buffer[21] = "    if ($points) { $after = [int](($points | Measure-Object -Property SequenceNumber -Maximum).Maximum) }";
		buffer[22] = "  } catch { }";
		buffer[23] = "";
		buffer[24] = "  if ($after -gt $before) {";
		buffer[25] = "    'OK ' + $after";
		buffer[26] = "    exit 0";
		buffer[27] = "  }";
		buffer[28] = "";
		buffer[29] = "  $text = ($warnings | Out-String)";
		buffer[30] = "  if ($text -match '1440' -or $text -match 'frequency') {";
		buffer[31] = "    'LIMIT ' + $text.Trim()";
		buffer[32] = "  } else {";
		buffer[33] = "    'NOPOINT ' + $text.Trim()";
		buffer[34] = "  }";
		buffer[35] = "} catch {";
		buffer[36] = "  'FAIL ' + $_.Exception.Message";
		buffer[37] = "}";
		string contents = string.Join(newLine, (ReadOnlySpan<string?>)buffer);
		try
		{
			await File.WriteAllTextAsync(script, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		}
		catch (Exception ex)
		{
			return NativeResult.Failure("无法写入还原点脚本：" + ex.Message);
		}
		ProcessStartInfo startInfo = new ProcessStartInfo("powershell.exe")
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\""
		};
		try
		{
			using Process process = Process.Start(startInfo);
			if (process == null)
			{
				return NativeResult.Failure("无法启动还原点进程");
			}
			string output = await process.StandardOutput.ReadToEndAsync();
			string error = await process.StandardError.ReadToEndAsync();
			await process.WaitForExitAsync();
			string text2 = (output + " " + error).Trim().Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim() ?? "";
			if (process.ExitCode == 0 && text2.StartsWith("OK", StringComparison.OrdinalIgnoreCase))
			{
				LastFailure = RestorePointFailure.None;
				return new NativeResult(NativeStatus.Ok, "已创建系统还原点");
			}
			if (text2.StartsWith("PROTECT", StringComparison.OrdinalIgnoreCase))
			{
				LastFailure = RestorePointFailure.ProtectionOff;
				return NativeResult.Failure("系统保护没开启，还原点建不了");
			}
			if (text2.StartsWith("LIMIT", StringComparison.OrdinalIgnoreCase))
			{
				LastFailure = RestorePointFailure.FrequencyLimit;
				return NativeResult.Failure("Windows 每 24 小时只让建一个还原点，今天已经建过了");
			}
			if (text2.StartsWith("FAIL", StringComparison.OrdinalIgnoreCase))
			{
				string text3 = text2.Substring(4).Trim();
				LastFailure = Classify(text3);
				return NativeResult.Failure((LastFailure == RestorePointFailure.ProtectionOff) ? "系统保护没开启，还原点建不了" : ("还原点没建成，" + text3));
			}
			string text4 = (text2.StartsWith("NOPOINT", StringComparison.OrdinalIgnoreCase) ? text2.Substring(7).Trim() : text2);
			LastFailure = RestorePointFailure.Other;
			return NativeResult.Failure((text4.Length > 0) ? ("还原点没建成，" + text4) : "还原点没建成，原因不明（可以到「系统保护」里手动建一个）");
		}
		catch (Exception ex2)
		{
			LastFailure = RestorePointFailure.Other;
			return NativeResult.Failure("还原点执行失败：" + ex2.Message);
		}
		finally
		{
			TryDelete(script);
		}
	}

	public static bool? IsProtectionEnabled()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows NT\\SystemRestore");
			object obj = registryKey?.GetValue("DisableSR");
			if (obj is int && (int)obj != 0)
			{
				return false;
			}
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\SystemRestore");
			if (registryKey2 == null)
			{
				return null;
			}
			obj = registryKey2.GetValue("DisableSR");
			if (obj is int && (int)obj != 0)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return null;
		}
	}

	public static void OpenProtectionPage()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "SystemPropertiesProtection.exe");
		try
		{
			if (File.Exists(text))
			{
				Process.Start(new ProcessStartInfo(text)
				{
					UseShellExecute = true
				});
			}
			else
			{
				Process.Start(new ProcessStartInfo("rundll32.exe")
				{
					UseShellExecute = true,
					Arguments = "shell32.dll,Control_RunDLL sysdm.cpl,,4"
				});
			}
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("打不开系统保护设置：" + ex.Message, ex);
		}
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
}
