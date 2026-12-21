using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Services;
using YingLong.Shell.YingLong_Shell_XamlTypeInfo;

namespace YingLong.Shell;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IApplicationOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_AppWinRTTypeDetails))]
public class App : Application, IXamlMetadataProvider
{
	private delegate bool EnumWindowsProc(nint handle, nint parameter);

	private struct WindowRect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private const string InstanceMutexName = "Local\\YingLongToolbox.SingleInstance";

	private const string ActivateEventName = "Local\\YingLongToolbox.Activate";

	private const string QuitEventName = "Local\\YingLongToolbox.Quit";

	private const string WindowTitle = "应龙工具箱";

	private Mutex? _instanceMutex;

	private EventWaitHandle? _activateEvent;

	private EventWaitHandle? _quitEvent;

	private Window? _mainWindow;

	private const int SwRestore = 9;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private XamlMetaDataProvider __appProvider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	private XamlMetaDataProvider _AppProvider
	{
		get
		{
			if (__appProvider == null)
			{
				__appProvider = new XamlMetaDataProvider();
			}
			return __appProvider;
		}
	}

	public App()
	{
		InitializeComponent();
		OfficialTheme.RemoveLegacyAppOverrides();
		UnhandledException += (object _, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e) =>
		{
			CrashLog.Write("XamlUnhandled", e.Exception);
			e.Handled = true;
		};
		AppDomain.CurrentDomain.UnhandledException += (object _, System.UnhandledExceptionEventArgs e) =>
		{
			CrashLog.Write("AppDomain", e.ExceptionObject as Exception);
		};
		AppDomain.CurrentDomain.ProcessExit += (object? _, EventArgs _) =>
		{
			TrayService.RemoveAll();
		};
		TaskScheduler.UnobservedTaskException += (object? _, UnobservedTaskExceptionEventArgs e) =>
		{
			CrashLog.Write("UnobservedTask", e.Exception);
			e.SetObserved();
		};
	}

	protected override void OnLaunched(LaunchActivatedEventArgs args)
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		if (commandLineArgs.Length >= 3 && string.Equals(commandLineArgs[1], "--action", StringComparison.OrdinalIgnoreCase))
		{
			RunHeadless(commandLineArgs);
			return;
		}
		if (commandLineArgs.Skip(1).Any((string a) => string.Equals(a, "--quit", StringComparison.OrdinalIgnoreCase)))
		{
			RequestExistingQuit();
			Environment.Exit(0);
			return;
		}
		_instanceMutex = new Mutex(initiallyOwned: true, "Local\\YingLongToolbox.SingleInstance", out var createdNew);
		if (!createdNew)
		{
			ShowExistingWindow();
			Environment.Exit(0);
			return;
		}
		Localization.Initialize(SettingsService.Current.Language);
		bool flag = commandLineArgs.Skip(1).Any((string a) => string.Equals(a, "--hidden", StringComparison.OrdinalIgnoreCase)) && SettingsService.Current.TrayEnabled;
		_mainWindow = new MainWindow(flag);
		_mainWindow.Activate();
		if (flag)
		{
			((MainWindow)_mainWindow).HideAtStartup();
		}
		StartActivationListener();
		if (!ServiceLink.EnsureStarted(out string error) && ServiceLink.ServicePresent)
		{
			((MainWindow)_mainWindow).ShowServiceWarning(error);
		}
		if (commandLineArgs.Skip(1).Any((string a) => string.Equals(a, "--restored", StringComparison.OrdinalIgnoreCase)))
		{
			Task.Delay(600).ContinueWith((Task _) => _mainWindow.DispatcherQueue.TryEnqueue(() =>
			{
				((MainWindow)_mainWindow).BringToFront();
			}));
		}
		AutoStartService.RefreshIfEnabled(SettingsService.Current.StartHidden);
		MaintenanceService.Start();
	}

	private void StartActivationListener()
	{
		_activateEvent = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, "Local\\YingLongToolbox.Activate");
		_quitEvent = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, "Local\\YingLongToolbox.Quit");
		Thread thread = new Thread(() =>
		{
			EventWaitHandle[] array = new EventWaitHandle[2] { _activateEvent, _quitEvent };
			while (true)
			{
				try
				{
					WaitHandle[] waitHandles = array;
					if (WaitHandle.WaitAny(waitHandles) == 1)
					{
						_mainWindow?.DispatcherQueue.TryEnqueue(() =>
						{
							((MainWindow)_mainWindow).ExitFromTray();
						});
					}
					else
					{
						_mainWindow?.DispatcherQueue.TryEnqueue(() =>
						{
							((MainWindow)_mainWindow).BringToFront();
						});
					}
				}
				catch (ObjectDisposedException)
				{
					break;
				}
				catch
				{
				}
			}
		});
		thread.IsBackground = true;
		thread.Name = "YingLong.Activate";
		thread.Start();
	}

	private static void RequestExistingQuit()
	{
		uint num = FindOtherInstancePid();
		if (num == 0)
		{
			return;
		}
		try
		{
			using EventWaitHandle eventWaitHandle = EventWaitHandle.OpenExisting("Local\\YingLongToolbox.Quit");
			eventWaitHandle.Set();
			using Process process = Process.GetProcessById((int)num);
			if (!process.WaitForExit(3000))
			{
				process.Kill();
			}
		}
		catch
		{
			try
			{
				using Process process2 = Process.GetProcessById((int)num);
				process2.Kill();
			}
			catch
			{
			}
		}
	}

	private static void ShowExistingWindow()
	{
		uint num = FindOtherInstancePid();
		if (num != 0)
		{
			AllowSetForegroundWindow((int)num);
			try
			{
				using EventWaitHandle eventWaitHandle = EventWaitHandle.OpenExisting("Local\\YingLongToolbox.Activate");
				eventWaitHandle.Set();
				return;
			}
			catch
			{
			}
		}
		nint num2 = FindMainWindowOfOtherInstance();
		if (num2 != IntPtr.Zero)
		{
			ShowWindow(num2, 9);
			SetForegroundWindow(num2);
		}
	}

	private static uint FindOtherInstancePid()
	{
		int processId = Environment.ProcessId;
		Process[] processesByName = Process.GetProcessesByName("YingLongToolbox");
		foreach (Process process in processesByName)
		{
			using (process)
			{
				if (process.Id != processId)
				{
					return (uint)process.Id;
				}
			}
		}
		return 0u;
	}

	private static nint FindMainWindowOfOtherInstance()
	{
		int processId = Environment.ProcessId;
		HashSet<uint> others = new HashSet<uint>();
		Process[] processesByName = Process.GetProcessesByName("YingLongToolbox");
		foreach (Process process in processesByName)
		{
			using (process)
			{
				if (process.Id != processId)
				{
					others.Add((uint)process.Id);
				}
			}
		}
		if (others.Count == 0)
		{
			return IntPtr.Zero;
		}
		nint best = IntPtr.Zero;
		long bestArea = 0L;
		EnumWindows((nint handle, nint _) =>
		{
			GetWindowThreadProcessId(handle, out var processId2);
			if (!others.Contains(processId2) || !GetWindowRect(handle, out var rect))
			{
				return true;
			}
			long num = (long)(rect.Right - rect.Left) * (long)(rect.Bottom - rect.Top);
			if (num > bestArea)
			{
				bestArea = num;
				best = handle;
			}
			return true;
		}, IntPtr.Zero);
		return best;
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumWindows(EnumWindowsProc callback, nint parameter);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint handle, out uint processId);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetWindowRect(nint handle, out WindowRect rect);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ShowWindow(nint handle, int command);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetForegroundWindow(nint handle);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool AllowSetForegroundWindow(int processId);

	private static DateTime ParsePauseDate(string actionKey)
	{
		if (!DateTime.TryParse(actionKey.Substring("windows-update-pause-at:".Length), out var result))
		{
			return DateTime.Now.AddYears(1);
		}
		return result;
	}

	private static NativeResult DiskHealthReport()
	{
		try
		{
			string message = JsonSerializer.Serialize(Task.Run(() => HardwareProbe.GetDiskHealthAsync()).GetAwaiter().GetResult());
			return new NativeResult(NativeStatus.Ok, message);
		}
		catch (Exception ex)
		{
			return NativeResult.Failure(Localization.Fmt("读取磁盘信息失败：{0}", ex.Message));
		}
	}

	private static void RunHeadless(string[] commandLine)
	{
		string text = commandLine[2];
		string text2 = null;
		for (int i = 3; i < commandLine.Length - 1; i++)
		{
			if (string.Equals(commandLine[i], "--report", StringComparison.OrdinalIgnoreCase))
			{
				text2 = commandLine[i + 1];
			}
		}
		int num = 0;
		string empty = string.Empty;
		try
		{
			string text3 = text.ToLowerInvariant();
			NativeResult nativeResult = text3 switch
			{
				"restore-point" => RestorePointService.CreateDirectAsync().GetAwaiter().GetResult(), 
				"windows-update-off" => UpdateService.Stop(), 
				"windows-update-on" => UpdateService.Resume(), 
				"windows-update-pause-month" => UpdateService.PauseUntil(DateTime.Now.AddDays(30.0)), 
				"windows-update-pause-year" => UpdateService.PauseUntil(DateTime.Now.AddDays(365.0)), 
				"windows-update-pause-3y" => UpdateService.PauseUntil(DateTime.Now.AddDays(1095.0)), 
				"windows-update-pause-clear" => UpdateService.ClearPause(), 
				"repair-update-components" => NativeCore.RepairUpdateComponents(), 
				_ => text.StartsWith("windows-update-pause-at:", StringComparison.OrdinalIgnoreCase) ? UpdateService.PauseUntil(ParsePauseDate(text)) : ((!(text3 == "disk-health")) ? NativeCore.ExecuteExtended(text) : DiskHealthReport()), 
			};
			num = ((!nativeResult.IsOk) ? 1 : 0);
			empty = nativeResult.Message;
		}
		catch (Exception ex)
		{
			num = 1;
			empty = ex.Message;
		}
		if (text2 != null)
		{
			try
			{
				File.WriteAllText(text2, $"{num}\n{empty}", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch
			{
			}
		}
		Environment.Exit(num);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///App.xaml");
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IXamlType GetXamlType(Type type)
	{
		return _AppProvider.GetXamlType(type);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IXamlType GetXamlType(string fullName)
	{
		return _AppProvider.GetXamlType(fullName);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public XmlnsDefinition[] GetXmlnsDefinitions()
	{
		return _AppProvider.GetXmlnsDefinitions();
	}
}
