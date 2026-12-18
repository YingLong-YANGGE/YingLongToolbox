using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace YingLong.Shell.Services;

internal static class ElevationService
{
	private const int ErrorCancelled = 1223;

	public static async Task<NativeResult> RunElevatedAsync(string actionKey, int timeoutSeconds = 60)
	{
		string processPath = Environment.ProcessPath;
		if (string.IsNullOrEmpty(processPath))
		{
			return NativeResult.Failure("无法定位当前可执行文件，提权执行已取消");
		}
		string reportPath = Path.Combine(Path.GetTempPath(), $"yinglong-{Guid.NewGuid():N}.report");
		ProcessStartInfo startInfo = new ProcessStartInfo(processPath)
		{
			UseShellExecute = true,
			Verb = "runas",
			Arguments = $"--action {actionKey} --report \"{reportPath}\"",
			WorkingDirectory = (Path.GetDirectoryName(processPath) ?? string.Empty)
		};
		Process process;
		try
		{
			process = Process.Start(startInfo);
		}
		catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
		{
			return NativeResult.Failure("已取消管理员权限请求");
		}
		catch (Exception ex2)
		{
			return NativeResult.Failure("提权执行失败：" + ex2.Message);
		}
		if (process == null)
		{
			return NativeResult.Failure("无法启动提权进程");
		}
		using (process)
		{
			try
			{
				using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
				await process.WaitForExitAsync(timeout.Token);
			}
			catch (OperationCanceledException)
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				return NativeResult.Failure(Localization.T("没等到管理员返回结果，请重试一次"));
			}
			catch (Exception ex4)
			{
				return NativeResult.Failure("等待提权进程失败：" + ex4.Message);
			}
		}
		NativeResult nativeResult = TryReadReport(reportPath);
		if ((object)nativeResult != null)
		{
			return nativeResult;
		}
		return new NativeResult((process.ExitCode != 0) ? NativeStatus.Error : NativeStatus.Ok, (process.ExitCode == 0) ? "操作已提交" : $"操作失败（退出码 {process.ExitCode}）");
	}

	private static NativeResult? TryReadReport(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			string text = File.ReadAllText(path);
			File.Delete(path);
			string[] array = text.Split('\n', 2);
			int num = int.Parse(array[0].Trim());
			string message = ((array.Length > 1) ? array[1].Trim() : "操作已提交");
			return new NativeResult((num != 0) ? NativeStatus.Error : NativeStatus.Ok, message);
		}
		catch
		{
			return null;
		}
	}
}
