using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.Interop;
using WinRT.YingLongToolboxVtableClasses;
using Windows.Graphics;
using Windows.System;
using Windows.UI;
using YingLong.Shell.Models;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(YingLong_Shell_Views_SectionView_SectionView_obj1_BindingsWinRTTypeDetails))]
public sealed class CommandPaletteWindow : Window, IComponentConnector
{
	private sealed record PaletteItem(string Key, string Title, string Hint, string Glyph, FontFamily Font, bool IsPage, bool Last = false);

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

	private const int WidthDip = 560;

	private const int HeightDip = 468;

	private readonly MainWindow _host;

	private readonly List<PaletteItem> _all = new List<PaletteItem>();

	private readonly List<Button> _rows = new List<Button>();

	private AppWindow? _appWindow;

	private int _selected;

	private bool _closingForRun;

	private string _runKey = string.Empty;

	private const int GwlStyle = -16;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock BrandText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel ResultPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox QueryBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	internal CommandPaletteWindow(MainWindow host)
	{
		InitializeComponent();
		_host = host;
		ExtendsContentIntoTitleBar = true;
		Title = "命令面板";
		BuildItems();
		ConfigureWindow();
		ApplyChrome();
		ApplyHotkeyLabel();
		Localization.RegisterRoot(Content as FrameworkElement);
		Activated += OnActivated;
		Closed += OnClosed;
		RootGrid.Loaded += (object _, RoutedEventArgs _) =>
		{
			ApplyChrome();
			ApplyHotkeyLabel();
			RestoreLastQuery();
		};
	}

	private void ApplyHotkeyLabel()
	{
		string commandPanelCombo = HotkeyService.CommandPanelCombo;
		BrandText.Text = ((commandPanelCombo.Length > 0) ? Localization.Fmt("命令面板 · {0}", commandPanelCombo) : Localization.T("命令面板 · 未设热键"));
	}

	private void OnClosed(object sender, WindowEventArgs args)
	{
		try
		{
			string query = (QueryBox.Text ?? string.Empty).Trim();
			string key = ((_runKey.Length > 0) ? _runKey : SettingsService.Current.PaletteLastKey);
			SettingsService.SetPaletteMemory(query, key);
		}
		catch
		{
		}
	}

	private void ApplyChrome()
	{
		bool flag = ThemeService.IsLight();
		RootGrid.RequestedTheme = (flag ? ElementTheme.Light : ElementTheme.Dark);
		RootGrid.Background = new SolidColorBrush(flag ? Color.FromArgb(byte.MaxValue, 248, 248, 248) : Color.FromArgb(byte.MaxValue, 32, 32, 32));
	}

	internal void ResetQuery()
	{
		RestoreLastQuery();
	}

	private void RestoreLastQuery()
	{
		try
		{
			string paletteLastQuery = SettingsService.Current.PaletteLastQuery;
			if (QueryBox.Text.Length != paletteLastQuery.Length || !QueryBox.Text.Equals(paletteLastQuery, StringComparison.Ordinal))
			{
				QueryBox.Text = paletteLastQuery;
			}
		}
		catch
		{
		}
		if (QueryBox.Text.Length == 0)
		{
			Render(string.Empty);
		}
		QueryBox.Focus(FocusState.Programmatic);
		QueryBox.SelectAll();
	}

	private void BuildItems()
	{
		foreach (ToolAction item in ToolAction.All)
		{
			List<PaletteItem> all = _all;
			string key = item.Key;
			string title = item.Title;
			string description = item.Description;
			string glyph = item.Glyph;
			FontFamily iconFont = item.IconFont;
			bool isPage;
			switch (item.Key)
			{
			case "sysinfo":
			case "startup-items":
			case "tray":
			case "countdown":
				isPage = true;
				break;
			default:
				isPage = false;
				break;
			}
			all.Add(new PaletteItem(key, title, description, glyph, iconFont, isPage));
		}
		_all.Add(new PaletteItem("page-settings", Localization.T("设置"), Localization.T("外观材质、主题、导航、字体、语言与开机启动"), "\ue713", new FontFamily("Segoe Fluent Icons"), IsPage: true));
		_all.Add(new PaletteItem("page-hotkeys", Localization.T("全局热键"), Localization.T("给动作录一个全局组合键"), "\ue765", new FontFamily("Segoe Fluent Icons"), IsPage: true));
		_all.Add(new PaletteItem("page-reinstall", Localization.T("重装清单"), Localization.T("扫已装程序，导出清单与 winget 还原脚本"), "\ue8fd", new FontFamily("Segoe Fluent Icons"), IsPage: true));
		_all.Add(new PaletteItem("page-home", Localization.T("概览中心"), Localization.T("打开概览中心/回到概览中心，常用功能都在这里"), "\ue80f", new FontFamily("Segoe Fluent Icons"), IsPage: true));
		string paletteLastKey = SettingsService.Current.PaletteLastKey;
		if (paletteLastKey.Length == 0)
		{
			return;
		}
		for (int i = 0; i < _all.Count; i++)
		{
			if (_all[i].Key == paletteLastKey)
			{
				_all[i] = _all[i] with
				{
					Last = true
				};
				break;
			}
		}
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
		int value = 2;
		DwmSetWindowAttribute(windowHandle, 33, ref value, 4);
		int value2 = -2;
		DwmSetWindowAttribute(windowHandle, 34, ref value2, 4);
		MakePopupWindow(windowHandle);
		double num = (double)GetDpiForWindow(windowHandle) / 96.0;
		_appWindow.Resize(new SizeInt32((int)Math.Round(560.0 * num), (int)Math.Round(468.0 * num)));
	}

	private static void MakePopupWindow(nint hwnd)
	{
		long style = ((IntPtr)GetWindowLongPtr(hwnd, -16)).ToInt64();
		value(ref style, 12582912L, on: false);
		value(ref style, 262144L, on: false);
		value(ref style, 524288L, on: false);
		value(ref style, 131072L, on: false);
		value(ref style, 65536L, on: false);
		value(ref style, 8388608L, on: false);
		value(ref style, 4194304L, on: false);
		value(ref style, 2147483648L, on: true);
		SetWindowLongPtr(hwnd, -16, new IntPtr(style));
		SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, 39u);
		static void value(ref long reference, long bit, bool on)
		{
			reference = (on ? (reference | bit) : (reference & ~bit));
		}
	}

	private void OnActivated(object sender, WindowActivatedEventArgs args)
	{
		nint windowHandle = WindowNative.GetWindowHandle(this);
		if (args.WindowActivationState == WindowActivationState.Deactivated)
		{
			if (!_closingForRun)
			{
				Close();
			}
			return;
		}
		int value = 2;
		DwmSetWindowAttribute(windowHandle, 33, ref value, 4);
		MakePopupWindow(windowHandle);
		ApplyChrome();
		PlaceOnCursorMonitor();
		SetForegroundWindow(windowHandle);
		QueryBox.Focus(FocusState.Programmatic);
	}

	private void PlaceOnCursorMonitor()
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
			int val2 = rcWork.Top + (rcWork.Bottom - rcWork.Top - size.Height) / 3;
			val = Math.Max(rcWork.Left + 8, Math.Min(val, rcWork.Right - size.Width - 8));
			val2 = Math.Max(rcWork.Top + 8, Math.Min(val2, rcWork.Bottom - size.Height - 8));
			_appWindow.Move(new PointInt32(val, val2));
		}
	}

	private void OnQueryChanged(object sender, TextChangedEventArgs e)
	{
		Render(QueryBox.Text);
	}

	private void Render(string query)
	{
		List<PaletteItem> list = Filter(query).Take(12).ToList();
		ResultPanel.Children.Clear();
		_rows.Clear();
		_selected = 0;
		if (list.Count == 0)
		{
			ResultPanel.Children.Add(new TextBlock
			{
				Text = "没找到匹配的动作，换个说法试试",
				FontSize = 12.5,
				Margin = new Thickness(10.0, 14.0, 10.0, 14.0),
				Opacity = 0.6
			});
			HintText.Text = Localization.T("上下键选择 · Enter 执行 · Esc 关闭");
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			PaletteItem item = list[i];
			int index = i;
			bool num = item.Last && (query ?? string.Empty).Trim().Length == 0;
			Grid grid = new Grid
			{
				ColumnSpacing = 10.0,
				Padding = new Thickness(10.0, 7.0, 10.0, 7.0)
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(22.0)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			FontIcon item2 = new FontIcon
			{
				Glyph = item.Glyph,
				FontSize = 15.0,
				FontFamily = item.Font,
				VerticalAlignment = VerticalAlignment.Center
			};
			grid.Children.Add(item2);
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 1.0
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = item.Title,
				FontSize = 13.5
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = item.Hint,
				FontSize = 10.5,
				TextTrimming = TextTrimming.CharacterEllipsis,
				Opacity = 0.6
			});
			Grid.SetColumn(stackPanel, 1);
			grid.Children.Add(stackPanel);
			if (num)
			{
				SolidColorBrush foreground = new SolidColorBrush((RootGrid.ActualTheme != ElementTheme.Dark) ? Color.FromArgb(byte.MaxValue, 0, 95, 184) : Color.FromArgb(byte.MaxValue, 96, 205, byte.MaxValue));
				TextBlock textBlock = new TextBlock
				{
					Text = Localization.T("上次用过"),
					FontSize = 10.5,
					VerticalAlignment = VerticalAlignment.Center,
					Foreground = foreground
				};
				Grid.SetColumn(textBlock, 2);
				grid.Children.Add(textBlock);
			}
			Button button = new Button
			{
				Content = grid,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				HorizontalContentAlignment = HorizontalAlignment.Stretch,
				Padding = new Thickness(0.0),
				CornerRadius = new CornerRadius(6.0),
				Background = new SolidColorBrush(Colors.Transparent),
				BorderThickness = new Thickness(0.0),
				Tag = item.Key
			};
			button.Click += (object _, RoutedEventArgs _) =>
			{
				Run(item.Key);
			};
			button.PointerEntered += (object _, PointerRoutedEventArgs _) =>
			{
				Select(index);
			};
			ResultPanel.Children.Add(button);
			_rows.Add(button);
		}
		HintText.Text = Localization.Fmt("{0} 条结果 · 上下键选择 · Enter 执行 · Esc 关闭", list.Count);
		Select(0);
	}

	private IEnumerable<PaletteItem> Filter(string query)
	{
		string text = (query ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			string lastKey = SettingsService.Current.PaletteLastKey;
			if (lastKey.Length != 0)
			{
				return _all.OrderByDescending((PaletteItem item) => item.Key == lastKey).ToList();
			}
			return _all;
		}
		return from item in _all
			select new
			{
				item = item,
				score = Score(item, text)
			} into pair
			where pair.score > 0
			orderby pair.score descending
			select pair.item;
	}

	private static int Score(PaletteItem item, string text)
	{
		if (item.Title.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			return 4;
		}
		if (item.Title.Contains(text, StringComparison.OrdinalIgnoreCase))
		{
			return 3;
		}
		if (item.Hint.Contains(text, StringComparison.OrdinalIgnoreCase))
		{
			return 2;
		}
		ToolAction toolAction = ToolAction.All.FirstOrDefault((ToolAction candidate) => candidate.Key == item.Key);
		if (toolAction != null && toolAction.Matches(text))
		{
			return 1;
		}
		return item.Key.Contains(text, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
	}

	private void Select(int index)
	{
		if (_rows.Count != 0)
		{
			index = Math.Clamp(index, 0, _rows.Count - 1);
			SolidColorBrush solidColorBrush = new SolidColorBrush((RootGrid.ActualTheme == ElementTheme.Dark) ? Color.FromArgb(48, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(22, 0, 0, 0));
			for (int i = 0; i < _rows.Count; i++)
			{
				_rows[i].Background = ((i == index) ? solidColorBrush : new SolidColorBrush(Colors.Transparent));
			}
			_selected = index;
			_rows[index].StartBringIntoView();
		}
	}

	private void Run(string key)
	{
		_runKey = key;
		_closingForRun = true;
		Close();
		_host.RunPaletteKeyAsync(key);
	}

	private void OnQueryKeyDown(object sender, KeyRoutedEventArgs e)
	{
		switch (e.Key)
		{
		case VirtualKey.Down:
			e.Handled = true;
			Select(_selected + 1);
			break;
		case VirtualKey.Up:
			e.Handled = true;
			Select(_selected - 1);
			break;
		case VirtualKey.Enter:
			e.Handled = true;
			if (_rows.Count > 0 && _rows[_selected].Tag is string key)
			{
				Run(key);
			}
			break;
		case VirtualKey.Escape:
			e.Handled = true;
			Close();
			break;
		}
	}

	private void OnRootKeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Escape)
		{
			e.Handled = true;
			Close();
		}
	}

	[DllImport("user32.dll")]
	private static extern nint GetWindowLongPtr(nint hwnd, int index);

	[DllImport("user32.dll")]
	private static extern nint SetWindowLongPtr(nint hwnd, int index, nint value);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetWindowPos(nint hwnd, nint after, int x, int y, int cx, int cy, uint flags);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetForegroundWindow(nint hwnd);

	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(nint hwnd);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetCursorPos(out POINT point);

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(POINT point, uint flags);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetMonitorInfo(nint monitor, ref MONITORINFO info);

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint hwnd, int attribute, ref int value, int size);

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/CommandPaletteWindow.xaml");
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
			HintText = target.As<TextBlock>();
			break;
		case 4:
			BrandText = target.As<TextBlock>();
			break;
		case 5:
			ResultPanel = target.As<StackPanel>();
			break;
		case 6:
			QueryBox = target.As<TextBox>();
			QueryBox.TextChanged += OnQueryChanged;
			QueryBox.KeyDown += OnQueryKeyDown;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
