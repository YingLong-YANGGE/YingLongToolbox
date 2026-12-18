using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace YingLong.Shell.Services;

internal static class MemoryTrim
{
	[DllImport("psapi.dll", SetLastError = true)]
	private static extern bool EmptyWorkingSet(nint process);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetProcessWorkingSetSize(nint process, nint min, nint max);

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentProcess();

	public static void Trim()
	{
		try
		{
			GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
			GC.WaitForPendingFinalizers();
			nint currentProcess = GetCurrentProcess();
			SetProcessWorkingSetSize(currentProcess, new IntPtr(-1), new IntPtr(-1));
			EmptyWorkingSet(currentProcess);
		}
		catch
		{
		}
	}

	public static void TrimSoon(int delayMs = 2500)
	{
		Task.Delay(delayMs).ContinueWith((Task _) =>
		{
			Trim();
		}, TaskScheduler.Default);
	}
}
