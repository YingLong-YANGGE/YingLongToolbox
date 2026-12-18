using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace YingLong.Shell.Services;

/// <summary>内核 YingLong.Core.dll 加载前的强制签名校验（WinVerifyTrust + 签名者身份核对）。</summary>
internal static class KernelSignature
{
	private const string ExpectedThumbprint = "DFB5BE25C204248432CE9AA0F52968C032F67EC3";
	private const string ExpectedCn = "CN=应龙";
	private const string ExpectedOrg = "O=YingLong";

	[StructLayout(LayoutKind.Sequential)]
	private struct WinTrustFileInfo
	{
		public int cbStruct;
		public IntPtr pcwszFilePath;
		public IntPtr hFile;
		public IntPtr pgKnownSubject;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct WinTrustData
	{
		public int cbStruct;
		public IntPtr pPolicyCallbackData;
		public IntPtr pSIPClientData;
		public int dwUIChoice;
		public int fdwRevocationChecks;
		public int dwUnionChoice;
		public IntPtr pFile;
		public int dwStateAction;
		public IntPtr hWVTStateData;
		public IntPtr pwszURLReference;
		public int dwProvFlags;
		public int dwUIContext;
		public IntPtr pSignatureSettings;
	}

	[DllImport("wintrust.dll", ExactSpelling = true)]
	private static extern uint WinVerifyTrust(IntPtr hwnd, [MarshalAs(UnmanagedType.LPStruct)] Guid pgActionID, IntPtr pWVTData);

	public static string? Verify()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "YingLong.Core.dll");
		if (!File.Exists(path))
		{
			return "未找到原生内核 YingLong.Core.dll，请确认它与程序在同一目录";
		}
		if (!VerifyTrust(path))
		{
			return "内核 YingLong.Core.dll 的签名无效或文件已被修改，拒绝加载。";
		}
		try
		{
			using X509Certificate cert = X509Certificate2.CreateFromSignedFile(path);
			string thumb = (cert.GetCertHashString() ?? string.Empty).Replace(" ", string.Empty).ToUpperInvariant();
			string subject = cert.Subject ?? string.Empty;
			if (!string.Equals(thumb, ExpectedThumbprint, StringComparison.OrdinalIgnoreCase)
				|| subject.IndexOf(ExpectedCn, StringComparison.Ordinal) < 0
				|| subject.IndexOf(ExpectedOrg, StringComparison.Ordinal) < 0)
			{
				return "内核 YingLong.Core.dll 的签名者与应龙工具箱不匹配，拒绝加载。";
			}
		}
		catch (Exception ex)
		{
			return "读取内核 YingLong.Core.dll 签名失败，拒绝加载：" + ex.Message;
		}
		return null;
	}

	private static bool VerifyTrust(string path)
	{
		IntPtr pathPtr = Marshal.StringToHGlobalUni(path);
		WinTrustFileInfo fileInfo = new WinTrustFileInfo
		{
			cbStruct = Marshal.SizeOf<WinTrustFileInfo>(),
			pcwszFilePath = pathPtr,
			hFile = IntPtr.Zero,
			pgKnownSubject = IntPtr.Zero
		};
		int fileSize = Marshal.SizeOf<WinTrustFileInfo>();
		IntPtr filePtr = Marshal.AllocHGlobal(fileSize);
		WinTrustData data = new WinTrustData
		{
			cbStruct = Marshal.SizeOf<WinTrustData>(),
			pPolicyCallbackData = IntPtr.Zero,
			pSIPClientData = IntPtr.Zero,
			dwUIChoice = 2,
			fdwRevocationChecks = 0,
			dwUnionChoice = 1,
			pFile = filePtr,
			dwStateAction = 0,
			hWVTStateData = IntPtr.Zero,
			pwszURLReference = IntPtr.Zero,
			dwProvFlags = 0,
			dwUIContext = 0,
			pSignatureSettings = IntPtr.Zero
		};
		int dataSize = Marshal.SizeOf<WinTrustData>();
		IntPtr dataPtr = Marshal.AllocHGlobal(dataSize);
		try
		{
			Marshal.StructureToPtr(fileInfo, filePtr, false);
			Marshal.StructureToPtr(data, dataPtr, false);
			Guid action = new Guid("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
			uint result = WinVerifyTrust(IntPtr.Zero, action, dataPtr);
			return result == 0;
		}
		finally
		{
			Marshal.FreeHGlobal(dataPtr);
			Marshal.FreeHGlobal(filePtr);
			Marshal.FreeHGlobal(pathPtr);
		}
	}
}