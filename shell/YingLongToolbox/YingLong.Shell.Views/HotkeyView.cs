using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using Windows.System;
using Windows.UI;
using Windows.UI.Core;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class HotkeyView : UserControl, IComponentConnector
{
	private const double BoxWidth = 124.0;

	private static readonly (string Key, string Title)[] Targets = new (string, string)[11]
	{
		("command-panel", "命令面板"),
		("shutdown", "关机"),
		("restart", "重启"),
		("advanced-restart", "高级重启"),
		("firmware", "BIOS / UEFI 设置"),
		("hibernate", "休眠"),
		("sleep", "睡眠"),
		("repair-icons", "图标修复"),
		("lock", "锁屏"),
		("taskmgr", "任务管理器"),
		("desktop-icons", "桌面图标")
	};

	private readonly Dictionary<string, Button> _boxes = new Dictionary<string, Button>();

	private readonly Dictionary<string, Button> _clears = new Dictionary<string, Button>();

	private readonly Dictionary<string, TextBlock> _badges = new Dictionary<string, TextBlock>();

	private readonly Brush _accentBrush;

	private string? _recordingKey;

	private static DateTime _recordedAt = DateTime.MinValue;

	private UIElement? _hookedRoot;

	private KeyEventHandler? _keyHook;

	private PointerEventHandler? _pointerHook;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid HotkeyGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	internal static bool Recording { get; private set; }

	internal static bool SuppressPalette
	{
		get
		{
			if (!Recording)
			{
				return DateTime.UtcNow - _recordedAt < TimeSpan.FromMilliseconds(600L);
			}
			return true;
		}
	}

	private bool IsDark => ActualTheme == ElementTheme.Dark;

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	public HotkeyView()
	{
		InitializeComponent();
		_accentBrush = ((Application.Current.Resources.TryGetValue("AccentFillColorDefaultBrush", out var value) && value is Brush brush) ? brush : new SolidColorBrush(Color.FromArgb(byte.MaxValue, 0, 120, 212)));
		BuildRows();
		Loaded += (object _, RoutedEventArgs _) =>
		{
			RefreshBoxes();
		};
		ActualThemeChanged += (FrameworkElement _, object _) =>
		{
			RefreshBoxes();
		};
	}

	private static string TitleOf(string key)
	{
		return Targets.FirstOrDefault(((string Key, string Title) t) => t.Key == key).Title ?? key;
	}

	private static Style? InlineButtonStyle()
	{
		if (!Application.Current.Resources.TryGetValue("BtnInline", out var value))
		{
			return null;
		}
		return value as Style;
	}

	private void BuildRows()
	{
		int num = (Targets.Length + 1) / 2;
		for (int i = 0; i < num; i++)
		{
			HotkeyGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
		}
		for (int j = 0; j < Targets.Length; j++)
		{
			(string Key, string Title) tuple = Targets[j];
			string item = tuple.Key;
			string item2 = tuple.Title;
			Grid grid = new Grid
			{
				ColumnSpacing = 6.0,
				Margin = new Thickness(0.0, 3.0, 0.0, 3.0)
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(124.0)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(26.0)
			});
			TextBlock textBlock = new TextBlock
			{
				Text = item2,
				FontSize = 12.5,
				VerticalAlignment = VerticalAlignment.Center,
				TextTrimming = TextTrimming.CharacterEllipsis
			};
			Grid.SetColumn(textBlock, 0);
			grid.Children.Add(textBlock);
			TextBlock textBlock2 = new TextBlock
			{
				Text = "未生效",
				FontSize = 10.5,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
				Foreground = DangerBrush(),
				Visibility = Visibility.Collapsed
			};
			Grid.SetColumn(textBlock2, 1);
			grid.Children.Add(textBlock2);
			_badges[item] = textBlock2;
			Button button = new Button
			{
				HorizontalAlignment = HorizontalAlignment.Stretch,
				HorizontalContentAlignment = HorizontalAlignment.Center,
				MinHeight = 28.0,
				MinWidth = 0.0,
				Padding = new Thickness(4.0, 3.0, 4.0, 3.0),
				CornerRadius = new CornerRadius(6.0),
				FontSize = 11.5,
				Tag = item
			};
			button.Style = InlineButtonStyle();
			button.AddHandler(UIElement.KeyDownEvent, new KeyEventHandler(OnHotkeyKeyDown), handledEventsToo: true);
			button.Click += OnBoxClick;
			Grid.SetColumn(button, 2);
			grid.Children.Add(button);
			_boxes[item] = button;
			Button button2 = new Button
			{
				Content = "\ue711",
				FontFamily = new FontFamily("Segoe Fluent Icons"),
				FontSize = 10.5,
				MinWidth = 26.0,
				MinHeight = 28.0,
				Padding = new Thickness(0.0),
				Tag = item,
				Visibility = Visibility.Collapsed
			};
			button2.Style = InlineButtonStyle();
			ToolTipService.SetToolTip(button2, "清除这条热键");
			button2.Click += OnClearClick;
			Grid.SetColumn(button2, 3);
			grid.Children.Add(button2);
			_clears[item] = button2;
			Grid.SetRow(grid, j / 2);
			Grid.SetColumn(grid, j % 2);
			HotkeyGrid.Children.Add(grid);
		}
		RefreshBoxes();
	}

	private SolidColorBrush DangerBrush()
	{
		return new SolidColorBrush(IsDark ? Color.FromArgb(byte.MaxValue, byte.MaxValue, 153, 164) : Color.FromArgb(byte.MaxValue, 196, 43, 28));
	}

	private void RefreshBoxes()
	{
		(string, string)[] targets = Targets;
		for (int i = 0; i < targets.Length; i++)
		{
			string item = targets[i].Item1;
			Button button = _boxes[item];
			Button button2 = _clears[item];
			TextBlock textBlock = _badges[item];
			button.ClearValue(Control.ForegroundProperty);
			button.ClearValue(Control.BorderBrushProperty);
			button.ClearValue(Control.BorderThicknessProperty);
			button.Opacity = 1.0;
			textBlock.Visibility = Visibility.Collapsed;
			ToolTipService.SetToolTip(button, null);
			string hotkey = SettingsService.GetHotkey(item);
			if (string.IsNullOrWhiteSpace(hotkey))
			{
				button.Content = "未设置";
				button.Opacity = 0.55;
				button2.Visibility = Visibility.Collapsed;
				continue;
			}
			button2.Visibility = Visibility.Visible;
			button.Content = hotkey;
			if (!HotkeyService.IsActive(item))
			{
				textBlock.Visibility = Visibility.Visible;
				button.Foreground = DangerBrush();
				ToolTipService.SetToolTip(button, hotkey + " 现在被系统或其他程序占用，没生效，换一个");
			}
		}
	}

	private void OnBoxClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag } button)
		{
			if (_recordingKey != null)
			{
				CancelRecording();
			}
			_recordingKey = tag;
			Recording = true;
			button.Content = "请按下组合键…";
			button.Opacity = 1.0;
			button.ClearValue(Control.ForegroundProperty);
			button.BorderBrush = _accentBrush;
			button.BorderThickness = new Thickness(1.5);
			button.Focus(FocusState.Programmatic);
			HintText.Text = "正在录「" + TitleOf(tag) + "」：按下组合键，Esc 取消";
			HookRoot();
		}
	}

	private void HookRoot()
	{
		UIElement uIElement = XamlRoot?.Content;
		if ((object)uIElement != null && (object)uIElement != _hookedRoot)
		{
			UnhookRoot();
			_keyHook = OnHotkeyKeyDown;
			_pointerHook = OnRootPointerPressed;
			uIElement.AddHandler(UIElement.KeyDownEvent, _keyHook, handledEventsToo: true);
			uIElement.AddHandler(UIElement.PointerPressedEvent, _pointerHook, handledEventsToo: true);
			_hookedRoot = uIElement;
		}
	}

	private void UnhookRoot()
	{
		if ((object)_hookedRoot != null)
		{
			if (_keyHook != null)
			{
				_hookedRoot.RemoveHandler(UIElement.KeyDownEvent, _keyHook);
			}
			if (_pointerHook != null)
			{
				_hookedRoot.RemoveHandler(UIElement.PointerPressedEvent, _pointerHook);
			}
			_hookedRoot = null;
			_keyHook = null;
			_pointerHook = null;
		}
	}

	private void OnRootPointerPressed(object sender, PointerRoutedEventArgs e)
	{
		if (_recordingKey != null)
		{
			Button parent = _boxes[_recordingKey];
			if (!(e.OriginalSource is DependencyObject node) || !IsInside(node, parent))
			{
				CancelRecording();
			}
		}
	}

	private static bool IsInside(DependencyObject node, DependencyObject parent)
	{
		DependencyObject dependencyObject = node;
		while ((object)dependencyObject != null)
		{
			if ((object)dependencyObject == parent)
			{
				return true;
			}
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
		return false;
	}

	private void CancelRecording(bool keepHint = false)
	{
		if (_recordingKey != null)
		{
			_recordingKey = null;
			Recording = false;
			UnhookRoot();
			RefreshBoxes();
			if (!keepHint)
			{
				HintText.Text = "已取消录制，热键没变";
			}
		}
	}

	private void OnHotkeyKeyDown(object sender, KeyRoutedEventArgs e)
	{
		string recordingKey = _recordingKey;
		if (recordingKey == null || !_boxes.TryGetValue(recordingKey, out Button _))
		{
			return;
		}
		e.Handled = true;
		int key = (int)e.Key;
		if (e.Key == VirtualKey.Escape)
		{
			CancelRecording();
		}
		else
		{
			if (((uint)(key - 16) <= 2u || (uint)(key - 91) <= 1u) ? true : false)
			{
				return;
			}
			int num = CurrentModifiers();
			if (num == 0)
			{
				HintText.Text = "至少要带 Ctrl、Alt、Shift 里的一个，单个键会被系统到处抢";
				return;
			}
			string text = HotkeyManager.Format(num, key);
			(string, string)[] targets = Targets;
			for (int i = 0; i < targets.Length; i++)
			{
				var (text2, value2) = targets[i];
				if (!(text2 == recordingKey) && string.Equals(SettingsService.GetHotkey(text2), text, StringComparison.OrdinalIgnoreCase))
				{
					HintText.Text = $"「{value2}」已经占着 {text}，换一个";
					return;
				}
			}
			string text3 = HotkeyService.Set(recordingKey, text);
			if (!string.IsNullOrEmpty(text3))
			{
				HintText.Text = text + " " + text3 + "，换一个试试";
				CancelRecording(keepHint: true);
				return;
			}
			_recordingKey = null;
			Recording = false;
			UnhookRoot();
			RefreshBoxes();
			_recordedAt = DateTime.UtcNow;
			HintText.Text = TitleOf(recordingKey) + " → " + text + "，已生效";
		}
	}

	private void OnClearClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag })
		{
			HotkeyService.Clear(tag);
			RefreshBoxes();
			HintText.Text = "已清除「" + TitleOf(tag) + "」的热键";
		}
	}

	private static int CurrentModifiers()
	{
		int num = 0;
		if (IsDown(VirtualKey.Control))
		{
			num |= 2;
		}
		if (IsDown(VirtualKey.Menu))
		{
			num |= 1;
		}
		if (IsDown(VirtualKey.Shift))
		{
			num |= 4;
		}
		if (IsDown(VirtualKey.LeftWindows) || IsDown(VirtualKey.RightWindows))
		{
			num |= 8;
		}
		return num;
	}

	private static bool IsDown(VirtualKey key)
	{
		if (!InputKeyboardSource.GetKeyStateForCurrentThread(key).HasFlag(CoreVirtualKeyStates.Down))
		{
			return (GetAsyncKeyState((int)key) & 0x8000) != 0;
		}
		return true;
	}

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int virtualKey);

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/HotkeyView.xaml");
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
			HotkeyGrid = target.As<Grid>();
			break;
		case 3:
			HintText = target.As<TextBlock>();
			break;
		case 4:
			TitleText = target.As<TextBlock>();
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
