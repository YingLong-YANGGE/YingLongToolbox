using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

namespace YingLong.Shell.Services;

internal static class PortScan
{
	private struct MibTcpRowOwnerPid
	{
		public uint State;

		public uint LocalAddr;

		public uint LocalPort;

		public uint RemoteAddr;

		public uint RemotePort;

		public uint OwningPid;
	}

	private const int AfInet = 2;

	private const int TcpTableOwnerPidAll = 5;

	private const int MibTcpStateListen = 2;

	[DllImport("iphlpapi.dll", SetLastError = true)]
	private static extern uint GetExtendedTcpTable(nint pTcpTable, ref int pdwSize, bool bOrder, int ulAf, int tableClass, uint reserved);

	public static IReadOnlyList<PortEntry> Listeners()
	{
		List<PortEntry> list = new List<PortEntry>();
		HashSet<int> hashSet = new HashSet<int>();
		try
		{
			int pdwSize = 0;
			GetExtendedTcpTable(IntPtr.Zero, ref pdwSize, bOrder: false, 2, 5, 0u);
			if (pdwSize <= 0)
			{
				return list;
			}
			nint num = Marshal.AllocHGlobal(pdwSize);
			try
			{
				if (GetExtendedTcpTable(num, ref pdwSize, bOrder: false, 2, 5, 0u) != 0)
				{
					return list;
				}
				int num2 = Marshal.ReadInt32(num);
				int num3 = Marshal.SizeOf<MibTcpRowOwnerPid>();
				nint pointer = IntPtr.Add(num, 4);
				for (int i = 0; i < num2; i++)
				{
					MibTcpRowOwnerPid mibTcpRowOwnerPid = Marshal.PtrToStructure<MibTcpRowOwnerPid>(IntPtr.Add(pointer, i * num3));
					if (mibTcpRowOwnerPid.State == 2)
					{
						int num4 = (int)(((mibTcpRowOwnerPid.LocalPort & 0xFF) << 8) | ((mibTcpRowOwnerPid.LocalPort >> 8) & 0xFF));
						if (num4 > 0 && hashSet.Add(num4))
						{
							int owningPid = (int)mibTcpRowOwnerPid.OwningPid;
							var (processName, canStop) = Describe(owningPid);
							list.Add(new PortEntry(num4, owningPid, processName, canStop));
						}
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
		}
		catch
		{
		}
		return list.OrderBy((PortEntry r) => r.Port).ToArray();
	}

	private static (string Name, bool CanStop) Describe(int pid)
	{
		if (pid <= 0)
		{
			return (Name: Localization.T("未知"), CanStop: false);
		}
		try
		{
			using Process process = Process.GetProcessById(pid);
			string item = process.ProcessName + ".exe";
			bool item2 = pid > 4 && process.SessionId != 0 && pid != Environment.ProcessId;
			return (Name: item, CanStop: item2);
		}
		catch
		{
			return (Name: Localization.T("已退出"), CanStop: false);
		}
	}

	public static string? TryStop(PortEntry entry)
	{
		if (!entry.CanStop)
		{
			return Localization.T("系统进程，不在这里动");
		}
		try
		{
			using Process process = Process.GetProcessById(entry.Pid);
			process.Kill();
			process.WaitForExit(3000);
			return null;
		}
		catch (Exception)
		{
			return Localization.T("结束不了：可能是系统进程或其它用户开的");
		}
	}
}
