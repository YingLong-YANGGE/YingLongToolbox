using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.Interop;
using WinRT.YingLongToolboxVtableClasses;
using Windows.Foundation;
using Windows.Graphics;
using Windows.System;
using Windows.UI;
using YingLong.Shell.Backdrops;
using YingLong.Shell.Models;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(YingLong_Shell_Views_SectionView_SectionView_obj1_BindingsWinRTTypeDetails))]
public sealed class CountdownWindow : Window, IComponentConnector
{
	private struct POINT
	{
		public int X;

		public int Y;
	}

	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct MONITORINFO
	{
		public int cbSize;

		public RECT rcMonitor;

		public RECT rcWork;

		public uint dwFlags;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface ICountdownWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ICountdownWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Shapes_Path_Data(Path obj, Geometry value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), targetNullValue);
			}
			obj.Data = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_SectionView_SectionView_obj1_BindingsWinRTTypeDetails))]
	private class CountdownWindow_obj1_Bindings : IComponentConnector, ICountdownWindow_Bindings
	{
		private CountdownWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Path obj26;

		private Path obj27;

		private Path obj28;

		private Path obj29;

		private Path obj30;

		private Path obj31;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 26:
				obj26 = target.As<Path>();
				break;
			case 27:
				obj27 = target.As<Path>();
				break;
			case 28:
				obj28 = target.As<Path>();
				break;
			case 29:
				obj29 = target.As<Path>();
				break;
			case 30:
				obj30 = target.As<Path>();
				break;
			case 31:
				obj31 = target.As<Path>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<CountdownWindow>();
				return true;
			}
			return false;
		}

		public void Activated(object obj, WindowActivatedEventArgs data)
		{
			Initialize();
		}

		public void Loading(FrameworkElement src, object data)
		{
			Initialize();
		}

		private void Update_(CountdownWindow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_IconSleep(obj.IconSleep, phase);
				Update_IconHibernate(obj.IconHibernate, phase);
				Update_IconFirmware(obj.IconFirmware, phase);
				Update_IconAdvancedRestart(obj.IconAdvancedRestart, phase);
				Update_IconRestart(obj.IconRestart, phase);
				Update_IconShutdown(obj.IconShutdown, phase);
			}
		}

		private void Update_IconSleep(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj26, obj, null);
			}
		}

		private void Update_IconHibernate(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj27, obj, null);
			}
		}

		private void Update_IconFirmware(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj28, obj, null);
			}
		}

		private void Update_IconAdvancedRestart(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj29, obj, null);
			}
		}

		private void Update_IconRestart(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj30, obj, null);
			}
		}

		private void Update_IconShutdown(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj31, obj, null);
			}
		}
	}

	private const int WidthDip = 560;

	private const int HeightDip = 492;

	private const double RingRadius = 96.0;

	private static readonly bool SkipPopupForBackdrop = false;

	private static readonly IReadOnlyList<ToolAction> PowerActions = new ToolAction[6]
	{
		ToolAction.Shutdown,
		ToolAction.Restart,
		ToolAction.AdvancedRestart,
		ToolAction.Firmware,
		ToolAction.Hibernate,
		ToolAction.Sleep
	};

	private readonly Action<ToolAction> _onConfirm;

	private readonly Action _onCancel;

	private readonly DispatcherTimer _timer = new DispatcherTimer();

	private readonly ICountdownBackend? _backend;

	private readonly Action<string, bool>? _onFinished;

	private bool _restartArmed;

	private readonly BackdropService _backdrops = new BackdropService();

	private AppWindow? _appWindow;

	private ToolAction _action;

	private int _total;

	private int _left;

	private bool _finished;

	private bool _dragging;

	private PointInt32 _dragWindowOrigin;

	private POINT _dragCursorOrigin;

	private readonly DispatcherTimer _dragTimer = new DispatcherTimer();

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid TitleBarArea;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button CancelButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button ConfirmButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid CustomPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private NumberBox CustomBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ChipImmediate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton Chip15;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton Chip30;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button ChipCustom;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Ellipse RingFull;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Path RingPath;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SecondOnes;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SecondTens;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock MinuteOnes;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock MinuteTens;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ActShutdown;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ActRestart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ActAdvancedRestart;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ActFirmware;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ActHibernate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ActSleep;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button CloseButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StateText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ICountdownWindow_Bindings Bindings;

	public Geometry IconShutdown => IconVectors.Get("\ue3da");

	public Geometry IconRestart => IconVectors.Get("\ue036");

	public Geometry IconAdvancedRestart => IconVectors.Get("\ue270");

	public Geometry IconFirmware => IconVectors.Get("\ue610");

	public Geometry IconHibernate => IconVectors.Get("\ue58e");

	public Geometry IconSleep => IconVectors.Get("\ue330");

	internal CountdownWindow(ToolAction action, int seconds, Action<ToolAction> onConfirm, Action onCancel, ICountdownBackend? backend = null, Action<string, bool>? onFinished = null)
	{
		InitializeComponent();
		ExtendsContentIntoTitleBar = true;
		_action = action;
		_total = Math.Max(1, seconds);
		_left = _total;
		_onConfirm = onConfirm;
		_onCancel = onCancel;
		_backend = backend;
		_onFinished = onFinished;
		Title = action.Title + "倒计时";
		ConfigureWindow();
		ApplyAppearance();
		ApplyAction(action);
		ApplySeconds(_total);
		Localization.RegisterRoot(Content as FrameworkElement);
		Activated += OnFirstActivated;
		Closed += (object _, WindowEventArgs _) =>
		{
			_timer.Stop();
			_dragTimer.Stop();
			_backdrops.Dispose();
			if (!_finished)
			{
				_finished = true;
				_backend?.CancelAll();
				_onCancel();
			}
		};
		RootGrid.Loaded += (object _, RoutedEventArgs _) =>
		{
			CancelButton.Focus(FocusState.Programmatic);
		};
	}

	private void ConfigureWindow()
	{
		nint windowHandle = WindowNative.GetWindowHandle(this);
		_appWindow = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(windowHandle));
		if (_appWindow.Presenter is OverlappedPresenter overlappedPresenter)
		{
			overlappedPresenter.SetBorderAndTitleBar(hasBorder: false, hasTitleBar: false);
			overlappedPresenter.IsResizable = false;
			overlappedPresenter.IsMaximizable = false;
			overlappedPresenter.IsMinimizable = false;
			overlappedPresenter.IsAlwaysOnTop = true;
		}
		ApplyDwmLook(windowHandle);
		if (!SkipPopupForBackdrop)
		{
			MakePopupWindow(windowHandle);
		}
		double num = (double)GetDpiForWindow(windowHandle) / 96.0;
		_appWindow.Resize(new SizeInt32((int)Math.Round(560.0 * num), (int)Math.Round(492.0 * num)));
	}

	private void ApplyAppearance()
	{
		Grid rootGrid = RootGrid;
		string theme = SettingsService.Current.Theme;
		ElementTheme requestedTheme = ((theme == "light") ? ElementTheme.Light : ((theme == "dark") ? ElementTheme.Dark : ElementTheme.Default));
		rootGrid.RequestedTheme = requestedTheme;
		BackdropType backdropType = BackdropService.TypeFromKey(SettingsService.Current.Material);
		if (!((backdropType == BackdropType.Mica || backdropType == BackdropType.MicaAlt) ? BackdropService.IsMicaSupported : BackdropService.IsAcrylicSupported) || !SkipPopupForBackdrop)
		{
			_backdrops.Remove();
			RootGrid.Background = new SolidColorBrush((RootGrid.ActualTheme == ElementTheme.Dark) ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Color.FromArgb(byte.MaxValue, 243, 243, 243));
			return;
		}
		RootGrid.Background = null;
		_backdrops.Apply(this, backdropType, BackdropService.CustomizationFromSettings());
		if (!_backdrops.IsAttached)
		{
			RootGrid.Background = new SolidColorBrush((RootGrid.ActualTheme == ElementTheme.Dark) ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Color.FromArgb(byte.MaxValue, 243, 243, 243));
		}
	}

	private static void MakePopupWindow(nint hwnd)
	{
		long num = ((IntPtr)GetWindowLongPtr(hwnd, -16)).ToInt64();
		num &= -12582913;
		num &= -262145;
		num &= -524289;
		num &= -131073;
		num &= -65537;
		num &= -8388609;
		num &= -4194305;
		num |= 0x80000000u;
		SetWindowLongPtr(hwnd, -16, new IntPtr(num));
		SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, 55u);
	}

	private void ApplyDwmLook(nint hwnd)
	{
		int value = 2;
		DwmSetWindowAttribute(hwnd, 33, ref value, 4);
		int value2 = -2;
		DwmSetWindowAttribute(hwnd, 34, ref value2, 4);
	}

	private void OnFirstActivated(object sender, WindowActivatedEventArgs args)
	{
		Activated -= OnFirstActivated;
		nint windowHandle = WindowNative.GetWindowHandle(this);
		ApplyDwmLook(windowHandle);
		if (!SkipPopupForBackdrop)
		{
			MakePopupWindow(windowHandle);
		}
		CenterOnCursorMonitor();
		_timer.Interval = ((_backend == null) ? TimeSpan.FromSeconds(1L) : TimeSpan.FromMilliseconds(400L));
		_timer.Tick += (object? _, object _) =>
		{
			Tick();
		};
		_timer.Start();
		_restartArmed = true;
	}

	private void CenterOnCursorMonitor()
	{
		if ((object)_appWindow != null)
		{
			SizeInt32 size = _appWindow.Size;
			GetCursorPos(out var point);
			nint monitor = MonitorFromPoint(new POINT
			{
				X = point.X,
				Y = point.Y
			}, 2u);
			MONITORINFO info = new MONITORINFO
			{
				cbSize = Marshal.SizeOf<MONITORINFO>()
			};
			GetMonitorInfo(monitor, ref info);
			RECT rcWork = info.rcWork;
			int val = rcWork.Left + (rcWork.Right - rcWork.Left - size.Width) / 2;
			int val2 = rcWork.Top + (rcWork.Bottom - rcWork.Top - size.Height) / 2;
			val = Math.Max(rcWork.Left + 8, Math.Min(val, rcWork.Right - size.Width - 8));
			val2 = Math.Max(rcWork.Top + 8, Math.Min(val2, rcWork.Bottom - size.Height - 8));
			_appWindow.Move(new PointInt32(val, val2));
		}
	}

	private void OnTitlePointerPressed(object sender, PointerRoutedEventArgs e)
	{
		if ((object)_appWindow != null)
		{
			TitleBarArea.CapturePointer(e.Pointer);
			GetCursorPos(out _dragCursorOrigin);
			_dragWindowOrigin = _appWindow.Position;
			_dragging = true;
			_dragTimer.Interval = TimeSpan.FromMilliseconds(16L);
			_dragTimer.Tick -= OnDragTick;
			_dragTimer.Tick += OnDragTick;
			_dragTimer.Start();
			e.Handled = true;
		}
	}

	private void OnDragTick(object? sender, object e)
	{
		if (_dragging && (object)_appWindow != null)
		{
			GetCursorPos(out var point);
			int num = _dragWindowOrigin.X + point.X - _dragCursorOrigin.X;
			int num2 = _dragWindowOrigin.Y + point.Y - _dragCursorOrigin.Y;
			if (_appWindow.Position.X != num || _appWindow.Position.Y != num2)
			{
				_appWindow.Move(new PointInt32(num, num2));
			}
		}
	}

	private void OnTitlePointerReleased(object sender, PointerRoutedEventArgs e)
	{
		if (_dragging)
		{
			_dragging = false;
			_dragTimer.Stop();
			TitleBarArea.ReleasePointerCapture(e.Pointer);
			e.Handled = true;
		}
	}

	private void ApplyAction(ToolAction action)
	{
		_action = action;
		Title = action.Title + "倒计时";
		HintText.Text = "到点后自动执行" + action.Title + "，执行前可以随时取消";
		ConfirmButton.Content = "立即执行";
		ActShutdown.IsChecked = action.Key == ToolAction.Shutdown.Key;
		ActRestart.IsChecked = action.Key == ToolAction.Restart.Key;
		ActAdvancedRestart.IsChecked = action.Key == ToolAction.AdvancedRestart.Key;
		ActFirmware.IsChecked = action.Key == ToolAction.Firmware.Key;
		ActHibernate.IsChecked = action.Key == ToolAction.Hibernate.Key;
		ActSleep.IsChecked = action.Key == ToolAction.Sleep.Key;
	}

	private void ApplySeconds(int seconds)
	{
		_total = Math.Max(1, seconds);
		_left = _total;
		ChipImmediate.IsChecked = _total == 5;
		Chip15.IsChecked = _total == 900;
		Chip30.IsChecked = _total == 1800;
		CustomBox.Value = _total;
		Refresh();
	}

	private void Refresh()
	{
		StateText.Text = ((_left <= 5) ? "即将执行" : "运行中");
		int num = _left / 60;
		int num2 = _left % 60;
		MinuteTens.Text = (num / 10).ToString();
		MinuteOnes.Text = (num % 10).ToString();
		SecondTens.Text = (num2 / 10).ToString();
		SecondOnes.Text = (num2 % 10).ToString();
		double progress = ((_total <= 0) ? 0.0 : ((double)_left / (double)_total));
		UpdateRing(progress);
	}

	private void UpdateRing(double progress)
	{
		progress = Math.Clamp(progress, 0.0, 1.0);
		bool flag = progress >= 0.999;
		RingFull.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		RingPath.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		if (!flag)
		{
			double num = -Math.PI / 2.0;
			double num2 = num + progress * Math.PI * 2.0;
			Point startPoint = new Point(100.0 + 96.0 * Math.Cos(num), 100.0 + 96.0 * Math.Sin(num));
			Point point = new Point(100.0 + 96.0 * Math.Cos(num2), 100.0 + 96.0 * Math.Sin(num2));
			PathFigure pathFigure = new PathFigure
			{
				StartPoint = startPoint,
				IsClosed = false,
				IsFilled = false
			};
			pathFigure.Segments.Add(new ArcSegment
			{
				Point = point,
				Size = new Size(96.0, 96.0),
				SweepDirection = SweepDirection.Clockwise,
				IsLargeArc = (progress > 0.5)
			});
			PathGeometry pathGeometry = new PathGeometry();
			pathGeometry.Figures.Add(pathFigure);
			RingPath.Data = pathGeometry;
		}
	}

	private void Tick()
	{
		try
		{
			TickCore();
		}
		catch
		{
			FinishFromBackend("倒计时读不出来了，这次先停", ok: false);
		}
	}

	private void TickCore()
	{
		if (_finished)
		{
			return;
		}
		if (_backend != null)
		{
			TickFromBackend();
			return;
		}
		_left--;
		if (_left <= 0)
		{
			Finish(execute: true);
		}
		else
		{
			Refresh();
		}
	}

	private void TickFromBackend()
	{
		CountdownSnapshot countdownSnapshot = _backend.Snapshot();
		if (!countdownSnapshot.Reachable)
		{
			FinishFromBackend("功能层没有响应，倒计时状态未知", ok: false);
			return;
		}
		switch (countdownSnapshot.State)
		{
		case "running":
			_left = Math.Max(0, countdownSnapshot.Remaining);
			_total = Math.Max(1, countdownSnapshot.Total);
			ConfirmButton.IsEnabled = true;
			Refresh();
			break;
		case "executing":
			StateText.Text = "执行中";
			ConfirmButton.IsEnabled = false;
			break;
		case "done":
			FinishFromBackend((countdownSnapshot.Message.Length > 0) ? countdownSnapshot.Message : "已执行", ok: true);
			break;
		case "failed":
			FinishFromBackend((countdownSnapshot.Message.Length > 0) ? countdownSnapshot.Message : "执行失败", ok: false);
			break;
		case "cancelled":
			FinishFromBackend((countdownSnapshot.Message.Length > 0) ? countdownSnapshot.Message : "已取消", ok: false);
			break;
		case "idle":
			FinishFromBackend("倒计时已经结束", ok: false);
			break;
		}
	}

	private void FinishFromBackend(string message, bool ok)
	{
		if (!_finished)
		{
			_finished = true;
			_timer.Stop();
			Close();
			_onFinished?.Invoke(message, ok);
		}
	}

	private void Finish(bool execute)
	{
		if (!_finished)
		{
			_finished = true;
			_timer.Stop();
			Close();
			if (execute)
			{
				_onConfirm(_action);
			}
			else
			{
				_onCancel();
			}
		}
	}

	internal void CancelFromHost()
	{
		if (_backend != null)
		{
			_backend.CancelAll();
			FinishFromBackend("已取消", ok: false);
		}
		else
		{
			Finish(execute: false);
		}
	}

	private void OnActionSwitchClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: string tag }))
		{
			return;
		}
		foreach (ToolAction powerAction in PowerActions)
		{
			if (powerAction.Key == tag)
			{
				ApplyAction(powerAction);
				SyncRestart();
				break;
			}
		}
	}

	private void SyncRestart()
	{
		if (_backend != null && _restartArmed)
		{
			_backend.Restart(_action.Key, Math.Max(1, _left));
		}
	}

	private void OnChipClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: string tag } && int.TryParse(tag, out var result))
		{
			CustomPanel.Visibility = Visibility.Collapsed;
			ApplySeconds(result);
			SyncRestart();
		}
	}

	private void OnCustomClick(object sender, RoutedEventArgs e)
	{
		bool flag = CustomPanel.Visibility != Visibility.Visible;
		CustomPanel.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (flag)
		{
			CustomBox.Value = _total;
			CustomBox.Focus(FocusState.Programmatic);
		}
	}

	private void OnCustomApplyClick(object sender, RoutedEventArgs e)
	{
		double num = CustomBox.Value;
		if (double.IsNaN(num) || num < 5.0)
		{
			num = 5.0;
		}
		CustomPanel.Visibility = Visibility.Collapsed;
		ApplySeconds((int)Math.Round(num));
		SyncRestart();
	}

	private void OnConfirmClick(object sender, RoutedEventArgs e)
	{
		if (_backend != null)
		{
			ConfirmButton.IsEnabled = false;
			StateText.Text = "执行中";
			_backend.ExecuteNow();
		}
		else
		{
			Finish(execute: true);
		}
	}

	private void OnCancelClick(object sender, RoutedEventArgs e)
	{
		if (_backend != null)
		{
			_backend.CancelAll();
			FinishFromBackend("已取消", ok: false);
		}
		else
		{
			Finish(execute: false);
		}
	}

	private void OnRootKeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Escape)
		{
			e.Handled = true;
			if (_backend != null)
			{
				_backend.CancelAll();
				FinishFromBackend("已取消", ok: false);
			}
			else
			{
				Finish(execute: false);
			}
		}
	}

	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(out POINT point);

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(POINT point, uint flags);

	[DllImport("user32.dll")]
	private static extern bool GetMonitorInfo(nint monitor, ref MONITORINFO info);

	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(nint hwnd);

	[DllImport("user32.dll")]
	private static extern nint GetWindowLongPtr(nint hwnd, int index);

	[DllImport("user32.dll")]
	private static extern nint SetWindowLongPtr(nint hwnd, int index, nint value);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint hwnd, nint insertAfter, int x, int y, int cx, int cy, uint flags);

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint hwnd, int attribute, ref int value, int size);

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/CountdownWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			RootGrid = target.As<Grid>();
			RootGrid.KeyDown += OnRootKeyDown;
			break;
		case 3:
			TitleBarArea = target.As<Grid>();
			TitleBarArea.PointerPressed += OnTitlePointerPressed;
			TitleBarArea.PointerReleased += OnTitlePointerReleased;
			TitleBarArea.PointerCanceled += OnTitlePointerReleased;
			break;
		case 4:
			HintText = target.As<TextBlock>();
			break;
		case 5:
			CancelButton = target.As<Button>();
			CancelButton.Click += OnCancelClick;
			break;
		case 6:
			ConfirmButton = target.As<Button>();
			ConfirmButton.Click += OnConfirmClick;
			break;
		case 7:
			CustomPanel = target.As<Grid>();
			break;
		case 8:
			CustomBox = target.As<NumberBox>();
			break;
		case 9:
			target.As<Button>().Click += OnCustomApplyClick;
			break;
		case 10:
			ChipImmediate = target.As<ToggleButton>();
			ChipImmediate.Click += OnChipClick;
			break;
		case 11:
			Chip15 = target.As<ToggleButton>();
			Chip15.Click += OnChipClick;
			break;
		case 12:
			Chip30 = target.As<ToggleButton>();
			Chip30.Click += OnChipClick;
			break;
		case 13:
			ChipCustom = target.As<Button>();
			ChipCustom.Click += OnCustomClick;
			break;
		case 14:
			RingFull = target.As<Ellipse>();
			break;
		case 15:
			RingPath = target.As<Path>();
			break;
		case 16:
			SecondOnes = target.As<TextBlock>();
			break;
		case 17:
			SecondTens = target.As<TextBlock>();
			break;
		case 18:
			MinuteOnes = target.As<TextBlock>();
			break;
		case 19:
			MinuteTens = target.As<TextBlock>();
			break;
		case 20:
			ActShutdown = target.As<ToggleButton>();
			ActShutdown.Click += OnActionSwitchClick;
			break;
		case 21:
			ActRestart = target.As<ToggleButton>();
			ActRestart.Click += OnActionSwitchClick;
			break;
		case 22:
			ActAdvancedRestart = target.As<ToggleButton>();
			ActAdvancedRestart.Click += OnActionSwitchClick;
			break;
		case 23:
			ActFirmware = target.As<ToggleButton>();
			ActFirmware.Click += OnActionSwitchClick;
			break;
		case 24:
			ActHibernate = target.As<ToggleButton>();
			ActHibernate.Click += OnActionSwitchClick;
			break;
		case 25:
			ActSleep = target.As<ToggleButton>();
			ActSleep.Click += OnActionSwitchClick;
			break;
		case 32:
			CloseButton = target.As<Button>();
			CloseButton.Click += OnCancelClick;
			break;
		case 33:
			StateText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 1)
		{
			Window window = (Window)target;
			CountdownWindow_obj1_Bindings countdownWindow_obj1_Bindings = new CountdownWindow_obj1_Bindings();
			result = countdownWindow_obj1_Bindings;
			countdownWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = countdownWindow_obj1_Bindings;
			window.Activated += countdownWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
