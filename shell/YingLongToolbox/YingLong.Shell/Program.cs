using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinRT;
using YingLong.Shell.Services;

namespace YingLong.Shell;

public static class Program
{
	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[STAThread]
	private static void Main(string[] args)
	{
		string? signatureError = KernelSignature.Verify();
		if (signatureError != null)
		{
			MessageBoxW(IntPtr.Zero, signatureError, "应龙工具箱", 0x10u);
			return;
		}
		ComWrappersSupport.InitializeComWrappers();
		Application.Start((ApplicationInitializationCallbackParams p) =>
		{
			SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
			new App();
		});
	}
}
