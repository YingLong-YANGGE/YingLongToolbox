using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.UI;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.Interop;
using WinRT.YingLongToolboxVtableClasses;
using Windows.System;
using Windows.UI;
using Windows.UI.Core;
using YingLong.Shell.Backdrops;
using YingLong.Shell.Models;
using YingLong.Shell.Services;
using YingLong.Shell.Views;

namespace YingLong.Shell;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(YingLong_Shell_Views_SectionView_SectionView_obj1_BindingsWinRTTypeDetails))]
public sealed class MainWindow : Window, IComponentConnector
{
	private struct CursorPoint
	{
		public int X;

		public int Y;
	}

	private struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct MonitorInfo
	{
		public uint Size;

		public Rect Monitor;

		public Rect Work;

		public uint Flags;
	}

	private static readonly string AppVersion;

	private readonly BackdropService _backdrops = new BackdropService();

	private bool _busy;

	private bool _allowClose;

	private DateTime _lastTrayMenu;

	private readonly bool _startHidden;

	private TrayMenuPopup? _trayMenu;

	private CountdownWindow? _countdownWindow;

	private CommandPaletteWindow? _palette;

	private const int IdealWidth = 1180;

	private const int IdealHeight = 700;

	private const uint MonitorDefaultToNearest = 2u;

	private const uint SwpNoZOrder = 4u;

	private const uint SwpNoActivate = 16u;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid AppTitleBar;

	private Image? _titleBrandIcon;

	private TextBlock? _titleBrandText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private SectionView Section;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Canvas ScrollAnchorLayer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button NavToggleButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ProgressRing BusyRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	public BackdropCustomization CurrentCustomization
	{
		get
		{
			AppSettings current = SettingsService.Current;
			if (!current.UseCustomTint || (current.TintOpacity <= 0.0001 && current.LuminosityOpacity <= 0.0001 && ThemeService.IsLight()))
			{
				return BackdropCustomization.SystemDefault;
			}
			return new BackdropCustomization(UseCustomTint: true, BackdropSettings.ParseColor(current.TintColor, BackdropSettings.DefaultTintColor), current.TintOpacity, current.LuminosityOpacity);
		}
	}

	public MainWindow(bool startHidden = false)
	{
		InitializeComponent();
		_startHidden = startHidden;
		Title = Localization.T("应龙工具箱");
		Section.SetVersion("v" + AppVersion);
		ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		ApplyTallTitleBar();
		ApplyAppearance();
		RootGrid.AddHandler(UIElement.KeyDownEvent, new KeyEventHandler(OnPaletteKeyDown), handledEventsToo: true);
		MiddleClickScrolling.Attach(this, RootGrid, ScrollAnchorLayer);
		GlobalScrollOverlay.Attach(RootGrid, ScrollAnchorLayer);
		ApplyCaptionColors();
		RootGrid.ActualThemeChanged += (FrameworkElement _, object _) =>
		{
			ApplyCaptionColors();
		};
		string text = Path.Combine(AppContext.BaseDirectory, "Assets", "app.ico");
		if (File.Exists(text))
		{
			AppWindow.SetIcon(text);
		}
		Section.Host = this;
		TrayCoordinator.HookExplorerRestart(WindowNative.GetWindowHandle(this));
		RootGrid.Loaded += OnRootLoaded;
		Localization.RegisterRoot(RootGrid);
		StatusText.Text = "就绪";
		RefreshSystemState();
		RefreshDesktopState();
		TrayCoordinator.ActionRequested += OnTrayActionRequested;
		TrayCoordinator.MenuRequested += OnTrayMenuRequested;
		AppWindow.Closing += OnAppWindowClosing;
		HotkeyService.Initialize(this);
		Closed += (object _, WindowEventArgs _) =>
		{
			_backdrops.Dispose();
		};
		if (_startHidden)
		{
			ParkOffscreen();
		}
	}

	public void ParkOffscreen()
	{
		try
		{
			SetWindowPos(WindowNative.GetWindowHandle(this), IntPtr.Zero, -32000, -32000, 1180, 700, 20u);
		}
		catch
		{
		}
	}

	public void HideAtStartup()
	{
		ParkOffscreen();
		AppWindow.Hide();
		AppWindow.IsShownInSwitchers = false;
		MemoryTrim.TrimSoon();
	}

	public void ApplyAppearance()
	{
		ApplyTheme(SettingsService.Current.Theme);
		ApplyMaterial(SettingsService.Current.Material);
	}

	public void ApplyTheme(string theme)
	{
		RootGrid.RequestedTheme = ThemeService.Element(theme);
		ApplyCaptionColors();
		if (_backdrops.IsAttached)
		{
			_backdrops.SyncTheme(IsDarkTheme(theme));
			UpdateTint();
		}
		else
		{
			RootGrid.Background = OfficialTheme.Brush(IsDarkTheme(theme), "SolidBackgroundFillColorBaseBrush", "SolidBackgroundFillColorBase");
		}
	}

	private void ApplyTallTitleBar()
	{
		try
		{
			AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
		}
		catch
		{
		}
		if (AppTitleBar != null)
		{
			AppTitleBar.Height = 48.0;
			AppTitleBar.MinHeight = 48.0;
		}
	}

	private static bool IsDarkTheme(string? theme)
	{
		switch (ThemeService.Element(theme))
		{
		case ElementTheme.Default:
		{
			Application current = Application.Current;
			if ((object)current == null)
			{
				return false;
			}
			return current.RequestedTheme == ApplicationTheme.Dark;
		}
		default:
			return false;
		case ElementTheme.Dark:
			return true;
		}
	}

	internal void AttachSearchBoxToTitleBar(TextBox box)
	{
		if (AppTitleBar == null || box == null)
		{
			return;
		}
		if (VisualTreeHelper.GetParent(box) is Panel oldPanel)
		{
			oldPanel.Children.Remove(box);
		}
		else if (VisualTreeHelper.GetParent(box) is Border oldBorder && ReferenceEquals(oldBorder.Child, box))
		{
			oldBorder.Child = null;
		}
		if (!AppTitleBar.Children.Contains(box))
		{
			AppTitleBar.Children.Add(box);
		}
		AttachTitleBarBrand();
		box.Resources["TextControlBorderBrushFocused"] = ThemeService.AccentBrush(!ThemeService.IsLight());
		box.Resources["TextControlBorderBrushFocusedBottom"] = ThemeService.AccentBrush(!ThemeService.IsLight());
		Grid.SetRow(box, 0);
		Grid.SetRowSpan(box, Math.Max(1, AppTitleBar.RowDefinitions.Count));
		Grid.SetColumn(box, 0);
		Grid.SetColumnSpan(box, Math.Max(1, AppTitleBar.ColumnDefinitions.Count));
		box.HorizontalAlignment = HorizontalAlignment.Center;
		box.VerticalAlignment = VerticalAlignment.Center;
		box.Margin = new Thickness(0.0);
		box.Width = 360.0;
		box.MinHeight = 32.0;
		box.Height = 32.0;
		box.CornerRadius = new CornerRadius(8.0);
		Canvas.SetZIndex(box, 50);
		AttachNavToggleToTitleBar();
	}

	private void AttachNavToggleToTitleBar()
	{
		if (AppTitleBar == null || NavToggleButton == null)
		{
			return;
		}
		if (VisualTreeHelper.GetParent(NavToggleButton) is Panel oldPanel && !ReferenceEquals(oldPanel, AppTitleBar))
		{
			oldPanel.Children.Remove(NavToggleButton);
		}
		else if (VisualTreeHelper.GetParent(NavToggleButton) is Border oldBorder && ReferenceEquals(oldBorder.Child, NavToggleButton))
		{
			oldBorder.Child = null;
		}
		if (!AppTitleBar.Children.Contains(NavToggleButton))
		{
			AppTitleBar.Children.Add(NavToggleButton);
		}
		Grid.SetRow(NavToggleButton, 0);
		Grid.SetRowSpan(NavToggleButton, Math.Max(1, AppTitleBar.RowDefinitions.Count));
		Grid.SetColumn(NavToggleButton, 0);
		Grid.SetColumnSpan(NavToggleButton, Math.Max(1, AppTitleBar.ColumnDefinitions.Count));
		NavToggleButton.HorizontalAlignment = HorizontalAlignment.Center;
		NavToggleButton.VerticalAlignment = VerticalAlignment.Center;
		NavToggleButton.Margin = new Thickness(0.0);
		double toggleWidth = (NavToggleButton.Width > 0.0 && !double.IsNaN(NavToggleButton.Width)) ? NavToggleButton.Width : 34.0;
		NavToggleButton.RenderTransform = new TranslateTransform
		{
			X = 0.0 - (180.0 + 10.0 + toggleWidth / 2.0)
		};
		Canvas.SetZIndex(NavToggleButton, 60);
	}

	private void AttachTitleBarBrand()
	{
		if (AppTitleBar == null || _titleBrandIcon != null)
		{
			return;
		}
		StackPanel brand = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 10.0,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(14.0, 0.0, 0.0, 0.0),
			IsHitTestVisible = false
		};
		_titleBrandIcon = new Image
		{
			Width = 32.0,
			Height = 32.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		_titleBrandText = new TextBlock
		{
			Text = Localization.T("@product"),
			FontSize = 14.5,
			FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		brand.Children.Add(_titleBrandIcon);
		brand.Children.Add(_titleBrandText);
		Grid.SetRow(brand, 0);
		Grid.SetRowSpan(brand, Math.Max(1, AppTitleBar.RowDefinitions.Count));
		Grid.SetColumn(brand, 0);
		Grid.SetColumnSpan(brand, Math.Max(1, AppTitleBar.ColumnDefinitions.Count));
		Canvas.SetZIndex(brand, 30);
		AppTitleBar.Children.Add(brand);
		UpdateTitleBarBrand();
	}

	private void UpdateTitleBarBrand()
	{
		if (_titleBrandIcon == null)
		{
			return;
		}
		bool light = RootGrid != null && RootGrid.ActualTheme != ElementTheme.Dark;
		_titleBrandIcon.Source = new BitmapImage(ThemeService.BrandGlyphUri(light));
		if (_titleBrandText != null)
		{
			_titleBrandText.Foreground = OfficialTheme.Brush(!light, "TextFillColorPrimaryBrush", "TextFillColorPrimary");
			_titleBrandText.Tag = "yl-accent";
		}
	}

	private void ApplyCaptionColors()
	{
		UpdateTitleBarBrand();
		AppWindowTitleBar titleBar = AppWindow.TitleBar;
		bool dark = RootGrid.ActualTheme == ElementTheme.Dark;
		Color foreground = OfficialTheme.Color(dark, "TextFillColorPrimary", "TextFillColorPrimaryBrush");
		titleBar.ButtonBackgroundColor = Colors.Transparent;
		titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
		titleBar.ButtonForegroundColor = foreground;
		titleBar.ButtonInactiveForegroundColor = OfficialTheme.Color(dark, "TextFillColorDisabled", "TextFillColorSecondary");
		titleBar.ButtonHoverBackgroundColor = OfficialTheme.Color(dark, "SubtleFillColorSecondary", "SubtleFillColorSecondaryBrush");
		titleBar.ButtonHoverForegroundColor = foreground;
		titleBar.ButtonPressedBackgroundColor = OfficialTheme.Color(dark, "SubtleFillColorTertiary", "SubtleFillColorTertiaryBrush");
		titleBar.ButtonPressedForegroundColor = foreground;
	}

	public void ApplyMaterial(string key)
	{
		BackdropType backdropType = key switch
		{
			"mica-alt" => BackdropType.MicaAlt, 
			"acrylic" => BackdropType.Acrylic, 
			"acrylic-thin" => BackdropType.AcrylicThin, 
			_ => BackdropType.Mica, 
		};
		if (!((backdropType == BackdropType.Mica || backdropType == BackdropType.MicaAlt) ? BackdropService.IsMicaSupported : BackdropService.IsAcrylicSupported))
		{
			_backdrops.Remove();
			RootGrid.Background = OfficialTheme.Brush(IsDarkTheme(SettingsService.Current.Theme), "SolidBackgroundFillColorBaseBrush", "SolidBackgroundFillColorBase");
		}
		else
		{
			RootGrid.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
			_backdrops.Apply(this, backdropType, CurrentCustomization);
			if (_backdrops.IsAttached)
			{
				_backdrops.SyncTheme(IsDarkTheme(SettingsService.Current.Theme));
			}
			else
			{
				RootGrid.Background = OfficialTheme.Brush(IsDarkTheme(SettingsService.Current.Theme), "SolidBackgroundFillColorBaseBrush", "SolidBackgroundFillColorBase");
			}
		}
	}

	public void UpdateTint()
	{
		BackdropCustomization customization = CurrentCustomization;
		if (_backdrops.IsAttached)
		{
			if (customization.HasEffectiveTint)
			{
				_backdrops.UpdateCustomization(customization);
			}
			else if (_backdrops.IsCustomApplied)
			{
				ApplyMaterial(SettingsService.Current.Material);
			}
		}
		else
		{
			ApplyMaterial(SettingsService.Current.Material);
		}
	}

	public void ApplyWindowScale()
	{
		nint windowHandle = WindowNative.GetWindowHandle(this);
		uint dpiForWindow = GetDpiForWindow(windowHandle);
		double num = ((dpiForWindow != 0) ? ((double)dpiForWindow / 96.0) : (RootGrid.XamlRoot?.RasterizationScale ?? 1.0));
		double num2 = SettingsService.Current.WindowScale;
		if (num2 <= 0.0)
		{
			num2 = 1.0;
		}
		nint monitor = MonitorFromWindow(windowHandle, 2u);
		MonitorInfo info = new MonitorInfo
		{
			Size = (uint)Marshal.SizeOf<MonitorInfo>()
		};
		if (GetMonitorInfo(monitor, ref info))
		{
			int num3 = info.Work.Right - info.Work.Left;
			int num4 = info.Work.Bottom - info.Work.Top;
			int num5 = Math.Max(760, Math.Min((int)(1180.0 * num2 * num), num3 - 40));
			int num6 = Math.Max(520, Math.Min((int)(700.0 * num2 * num), num4 - 40));
			int x = info.Work.Left + Math.Max(0, (num3 - num5) / 2);
			int y = info.Work.Top + Math.Max(0, (num4 - num6) / 2);
			SetWindowPos(windowHandle, IntPtr.Zero, x, y, num5, num6, 20u);
		}
	}

	public void ApplyTypography()
	{
		TypographyService.ApplyTextColor(RootGrid);
		TypographyService.Apply(RootGrid);
	}

	internal void ApplyFontColor()
	{
		TypographyService.ApplyTextColor(RootGrid);
		Section.RefreshFontColor();
	}

	internal void ApplyThemeAccent()
	{
		Section.RefreshThemeAccent();
	}

	internal void ApplyCustomOrder()
	{
		Section.ReloadCustomOrder();
	}

	public void ApplyTrayIcons()
	{
		TrayCoordinator.Apply();
	}

	public void ApplyLanguage(UiLanguage language)
	{
		Localization.SetLanguage(language);
		TypographyService.Apply(RootGrid);
		Section.RebuildForLanguage();
		Localization.Sweep();
		TrayCoordinator.Apply();
		StatusText.Text = Localization.T("@ready");
	}

	public void StartHiddenInTray()
	{
		AppWindow.Hide();
		MemoryTrim.TrimSoon();
	}

	private void OnAppWindowClosing(AppWindow sender, AppWindowClosingEventArgs args)
	{
		if (!_allowClose && SettingsService.Current.TrayEnabled && TrayService.VisibleCount != 0)
		{
			args.Cancel = true;
			sender.Hide();
			StatusText.Text = "已收进托盘：右键通知区域的图标可以继续操作";
			MemoryTrim.TrimSoon();
			TrayCoordinator.NotifyAny("应龙工具箱", "已收进通知区域，右键托盘图标可以继续操作");
		}
	}

	private void TryInstallTray()
	{
		if (!SettingsService.Current.TrayEnabled)
		{
			TrayService.RemoveAll();
			return;
		}
		try
		{
			TrayCoordinator.Apply();
			if (TrayService.VisibleCount == 0)
			{
				StatusText.Text = "⚠ 托盘没有可显示的图标：请到「托盘操作」页打开开关";
			}
		}
		catch (Exception ex)
		{
			StatusText.Text = "⚠ 托盘未启用：" + ex.Message;
		}
	}

	private void OnTrayActionRequested(string key)
	{
		RunKeyAsync(key, fromTray: true);
	}

	private void OnTrayMenuRequested(int iconId)
	{
		DateTime utcNow = DateTime.UtcNow;
		if ((utcNow - _lastTrayMenu).TotalMilliseconds < 400.0)
		{
			return;
		}
		_lastTrayMenu = utcNow;
		bool flag = iconId != 0;
		ToolAction action = TrayCoordinator.ActionForIcon(iconId);
		List<TrayMenuItem> list = new List<TrayMenuItem>();
		if (flag && action != null)
		{
			list.Add(new TrayMenuItem
			{
				Title = action.Title,
				Glyph = action.Glyph,
				BadgeGlyph = action.BadgeGlyph,
				Key = action.Key,
				HasSubmenu = (action.Key == "repair-icons"),
				Command = () =>
				{
					RunKeyAsync(action.Key, fromTray: true);
				}
			});
		}
		else
		{
			foreach (ToolAction item in SettingsService.VisibleActions)
			{
				list.Add(new TrayMenuItem
				{
					Title = item.Title,
					Glyph = item.Glyph,
					BadgeGlyph = item.BadgeGlyph,
					Key = item.Key,
					HasSubmenu = (item.Key == "repair-icons"),
					Command = () =>
					{
						RunKeyAsync(item.Key, fromTray: true);
					}
				});
			}
			if (list.Count == 0)
			{
				list.Add(new TrayMenuItem
				{
					Title = Localization.T("（没有勾选任何操作）"),
					Glyph = "\ue946"
				});
			}
		}
		int count = SettingsService.VisibleActions.Count;
		string status = ((flag && action != null) ? Localization.Fmt("当前图标：{0}", action.Title) : Localization.Fmt("托盘 · {0} 项", count));
		TrayMenuModel model = new TrayMenuModel
		{
			Title = Localization.T("@product"),
			Status = status,
			Actions = list,
			SeparateIcons = !SettingsService.Current.Integrated,
			GroupOrder = SettingsService.TrayGroupOrder,
			Toggles = new List<TrayToggleItem>
			{
				new TrayToggleItem
				{
					Label = Localization.T("在通知区域显示图标"),
					Glyph = "\ue7f4",
					IsOn = SettingsService.Current.TrayEnabled,
					Changed = ApplyTrayEnabledFromMenu
				},
				new TrayToggleItem
				{
					Label = Localization.T("合并成一个图标"),
					Glyph = "\ue8a0",
					IsOn = SettingsService.Current.Integrated,
					Changed = ApplyIntegratedFromMenu
				}
			},
			Footers = new List<TrayFooterItem>
			{
				new TrayFooterItem
				{
					Label = Localization.T("主界面"),
					Command = ShowMainWindow
				},
				new TrayFooterItem
				{
					Label = Localization.T("托盘设置"),
					Command = OpenTraySettings
				},
				new TrayFooterItem
				{
					Label = Localization.T("退出"),
					Command = ExitFromTray,
					Destructive = true
				}
			}
		};
		GetCursorPos(out var point);
		try
		{
			if (_trayMenu == null)
			{
				_trayMenu = new TrayMenuPopup();
			}
			_trayMenu.RepairRequested = (int flags) =>
			{
				RunRepairIconsAsync(flags, fromTray: true);
			};
			_trayMenu.ShowMenu(model, point.X, point.Y);
		}
		catch (Exception ex)
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "yl-tray-menu.log"), $"{DateTime.Now:HH:mm:ss} {ex}\r\n");
			StatusText.Text = "⚠ 托盘菜单打开失败：" + ex.Message;
		}
	}

	private void ApplyTrayEnabledFromMenu(bool enabled)
	{
		SettingsService.SetTrayEnabled(enabled);
		try
		{
			TrayCoordinator.Apply();
			int visibleCount = TrayService.VisibleCount;
			StatusText.Text = (enabled ? $"托盘已开启：通知区域现有 {visibleCount} 个图标" : "托盘图标已关闭：通知区域不再显示图标，操作仍可在主界面执行");
		}
		catch (Exception ex)
		{
			StatusText.Text = "⚠ 托盘操作失败：" + ex.Message;
		}
		if (!enabled)
		{
			_trayMenu?.Hide();
		}
	}

	private void ApplyIntegratedFromMenu(bool integrated)
	{
		SettingsService.SetIntegrated(integrated);
		try
		{
			TrayCoordinator.Apply();
			int visibleCount = TrayService.VisibleCount;
			StatusText.Text = (integrated ? $"已合并成一个图标（通知区域共 {visibleCount} 个）" : $"每个操作各占一个图标（通知区域共 {visibleCount} 个）");
		}
		catch (Exception ex)
		{
			StatusText.Text = "⚠ 托盘操作失败：" + ex.Message;
		}
	}

	internal void StartCountdown(ToolAction action, int seconds)
	{
		_countdownWindow?.Close();
		bool flag = ServiceLink.StartCountdown(action.Key, seconds);
		CountdownWindow window;
		if (flag)
		{
			window = new CountdownWindow(action, seconds, (ToolAction _) =>
			{
			}, () =>
			{
			}, new ServiceCountdownBackend(), OnCountdownFinished);
		}
		else
		{
			window = new CountdownWindow(action, seconds, (ToolAction executed) =>
			{
				ExecutePowerActionAsync(executed);
			}, () =>
			{
				StatusText.Text = "已取消：" + action.Title + "倒计时";
				Section.Countdown.SetRunning(running: false, "已取消：" + action.Title);
			});
		}
		window.Closed += (object _, WindowEventArgs _) =>
		{
			if ((object)_countdownWindow == window)
			{
				_countdownWindow = null;
			}
		};
		_countdownWindow = window;
		window.Activate();
		StatusText.Text = (flag ? $"倒计时已开始：{action.Title} · {seconds} 秒后由功能层执行" : $"倒计时已开始：{action.Title} · {seconds} 秒后执行");
	}

	private void OnCountdownFinished(string message, bool ok)
	{
		StatusText.Text = (ok ? ("已执行：" + message) : message);
		Section.Countdown.SetRunning(running: false, message);
		TrayCoordinator.NotifyAny("电源倒计时", message, !ok);
		RefreshSystemState();
	}

	internal void CancelCountdown()
	{
		_countdownWindow?.CancelFromHost();
	}

	private async Task ExecutePowerActionAsync(ToolAction action)
	{
		SetBusy(busy: true, action.Title + "：正在处理");
		NativeResult nativeResult3;
		try
		{
			NativeResult nativeResult = await Task.Run(() => ServiceLink.Execute(action.Key));
			if ((object)nativeResult == null)
			{
				NativeResult nativeResult2 = ((!action.RequiresAdmin || NativeCore.IsElevated) ? (await Task.Run(() => NativeCore.Execute(action.Key))) : (await ElevationService.RunElevatedAsync(action.Key)));
				nativeResult = nativeResult2;
			}
			nativeResult3 = nativeResult;
		}
		catch (Exception ex)
		{
			nativeResult3 = NativeResult.Failure((ex is DllNotFoundException) ? "未找到原生内核 YingLong.Core.dll，请确认它与主程序在同一目录" : ("操作失败：" + ex.Message));
		}
		SetBusy(busy: false, null);
		ShowResult(action.Title, nativeResult3);
		Section.Countdown.SetRunning(running: false, action.Title + "：已执行，结果见提示");
		TrayCoordinator.NotifyAny(action.Title, nativeResult3.Message, !nativeResult3.IsOk);
		RefreshSystemState();
		RefreshDesktopState();
	}

	private void OpenTraySettings()
	{
		ShowMainWindow();
		Section.SelectPage(NavPage.Tray);
		StatusText.Text = "托盘设置：勾选哪些操作显示在托盘，以及是否合并成一个图标";
	}

	public void ShowTrayMenuPreview()
	{
		OnTrayMenuRequested(0);
	}

	internal void ExitFromTray()
	{
		_allowClose = true;
		ServiceLink.Goodbye();
		TrayService.RemoveAll();
		Application.Current.Exit();
	}

	internal void ShowServiceWarning(string message)
	{
		StatusText.Text = "⚠ " + message + "：电源动作将回退到界面进程内执行";
	}

	private void OnPaletteKeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.K && !HotkeyView.SuppressPalette && InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control).HasFlag(CoreVirtualKeyStates.Down))
		{
			e.Handled = true;
			OpenCommandPalette();
		}
	}

	private void ShowMainWindow()
	{
		AppWindow.IsShownInSwitchers = true;
		AppWindow.Show();
		Activate();
		DispatcherQueue.TryEnqueue(ApplyWindowScale);
		string text = Localization.T("已收进托盘：右键通知区域的图标可以继续操作");
		if (StatusText.Text == text)
		{
			StatusText.Text = "就绪";
		}
	}

	internal void BringToFront()
	{
		ShowMainWindow();
		try
		{
			SetForegroundWindow(WindowNative.GetWindowHandle(this));
		}
		catch
		{
		}
	}

	internal void FocusSearch()
	{
		Section.FocusSearch();
	}

	internal void SelectPage(string key)
	{
		Section.SelectPage(key);
	}

	internal void ApplyNavPlacement()
	{
		Section.ApplyNavPlacement();
		ApplyMaterial(SettingsService.Current.Material);
	}

	internal void ApplyNavSize()
	{
		Section.ApplyNavSize();
	}

	internal void SetNavToggleVisible(bool visible)
	{
		NavToggleButton.Visibility = (visible ? Visibility.Visible : Visibility.Collapsed);
	}

	internal void OpenCommandPalette()
	{
		try
		{
			if ((object)_palette != null)
			{
				_palette.Activate();
				_palette.ResetQuery();
				return;
			}
			_palette = new CommandPaletteWindow(this);
			_palette.Closed += (object _, WindowEventArgs _) =>
			{
				_palette = null;
			};
			_palette.Activate();
		}
		catch
		{
			_palette = null;
		}
	}

	internal async Task RunPaletteKeyAsync(string key)
	{
		switch (key)
		{
		case "page-settings":
			ShowMainWindow();
			Section.SelectPage(NavPage.Settings);
			break;
		case "page-hotkeys":
			ShowMainWindow();
			Section.SelectPage(NavPage.Hotkeys);
			break;
		case "page-reinstall":
			ShowMainWindow();
			Section.SelectPage(NavPage.Reinstall);
			break;
		case "page-home":
			ShowMainWindow();
			Section.SelectPage(NavPage.Home);
			break;
		case "countdown":
			ShowMainWindow();
			Section.SelectPage(NavPage.Countdown);
			break;
		default:
			await RunKeyAsync(key, fromTray: true);
			break;
		}
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetForegroundWindow(nint handle);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetCursorPos(out CursorPoint point);

	private void OnRootLoaded(object sender, RoutedEventArgs e)
	{
		ApplyAppearance();
		TryInstallTray();
		ApplyTypography();
		ApplyWindowScale();
		if (_startHidden)
		{
			if (TrayService.VisibleCount > 0)
			{
				AppWindow.Hide();
				AppWindow.IsShownInSwitchers = false;
				MemoryTrim.TrimSoon();
			}
			else
			{
				ShowMainWindow();
			}
		}
	}

	[DllImport("user32.dll")]
	private static extern nint MonitorFromWindow(nint handle, uint flags);

	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(nint handle);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetMonitorInfo(nint monitor, ref MonitorInfo info);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetWindowPos(nint handle, nint insertAfter, int x, int y, int width, int height, uint flags);

	private void RefreshSystemState()
	{
	}

	private void RefreshDesktopState()
	{
		if (NativeCore.TryGetDesktopIconsVisible(out var visible))
		{
			ToolAction.DesktopIcons.StateNote = (visible ? "显示中" : "已隐藏");
		}
	}

	internal async Task RunKeyAsync(string key, bool fromTray = false)
	{
		ToolAction toolAction = ToolAction.All.FirstOrDefault((ToolAction candidate) => candidate.Key == key);
		if (toolAction != null)
		{
			await RunActionAsync(toolAction, fromTray);
		}
	}

	private async Task RunActionAsync(ToolAction action, bool fromTray = false)
	{
		if (_busy)
		{
			return;
		}
		switch (action.Key)
		{
		case "sysinfo":
		case "startup-items":
		case "tray":
		{
			SectionView section = Section;
			string key = action.Key;
			NavPage page;
			if (key == "sysinfo")
			{
				page = NavPage.SysInfo;
			}
			else
			{
				page = ((!(key == "startup-items")) ? NavPage.Tray : NavPage.Startup);
			}
			section.SelectPage(page);
			StatusText.Text = "✓ " + action.Title + "：见对应页面";
			return;
		}
		}
		if (action.Key == "desktop-icons")
		{
			if (!NativeCore.TryGetDesktopIconsVisible(out var visible))
			{
				ShowResult(action.Title, NativeResult.Failure("无法读取桌面图标当前状态"));
				if (fromTray)
				{
					TrayCoordinator.Notify(action.Key, action.Title, "无法读取桌面图标当前状态", failure: true);
				}
			}
			else
			{
				await ApplyDesktopIconsAsync(!visible, fromTray);
			}
			return;
		}
		if (action.Key == "countdown")
		{
			Section.SelectPage(NavPage.Countdown);
			StatusText.Text = "✓ " + action.Title + "：见对应页面";
			return;
		}
		if (ToolAction.IsPowerAction(action.Key))
		{
			StartCountdown(action, Section.Countdown.PreferredSeconds);
			if (fromTray)
			{
				TrayCoordinator.Notify(action.Key, action.Title, $"{Section.Countdown.PreferredSeconds} 秒后执行，可在倒计时面板取消");
			}
			return;
		}
		if (action.Key == "repair-icons")
		{
			await RunRepairIconsAsync(3, fromTray);
			return;
		}
		bool flag = action.RequiresConfirm;
		if (flag)
		{
			flag = !(await ConfirmAsync(action, fromTray));
		}
		if (flag)
		{
			StatusText.Text = "已取消：" + action.Title;
			return;
		}
		if (RestorePointService.ShouldGuard(action.Key))
		{
			SetBusy(busy: true, "正在创建系统还原点");
			NativeResult nativeResult = await RestorePointService.CreateAsync();
			SetBusy(busy: false, null);
			if (nativeResult.IsOk)
			{
				StatusText.Text = Localization.Fmt("已创建还原点，开始执行{0}", action.Title);
			}
			else
			{
				string text = RestorePointService.LastFailure switch
				{
					RestorePointFailure.ProtectionOff => Localization.T("，去「设置 → 安全兜底」打开系统保护"), 
					RestorePointFailure.FrequencyLimit => Localization.T("，也可以到「系统保护」里手动建一个"), 
					_ => string.Empty, 
				};
				StatusText.Text = Localization.Fmt("{0}{1}，仍继续执行{2}", nativeResult.Message, text, action.Title);
			}
		}
		SetBusy(busy: true, action.Title + "：正在处理");
		NativeResult nativeResult2;
		try
		{
			nativeResult2 = ((!action.RequiresAdmin || NativeCore.IsElevated) ? (await Task.Run(() => NativeCore.Execute(action.Key))) : (await ElevationService.RunElevatedAsync(action.Key)));
		}
		catch (Exception ex)
		{
			nativeResult2 = NativeResult.Failure((ex is DllNotFoundException) ? "未找到原生内核 YingLong.Core.dll，请确认它与主程序在同一目录" : ("操作失败：" + ex.Message));
		}
		SetBusy(busy: false, null);
		ShowResult(action.Title, nativeResult2);
		if (fromTray)
		{
			TrayCoordinator.Notify(action.Key, action.Title, nativeResult2.Message, !nativeResult2.IsOk);
		}
		RefreshSystemState();
		RefreshDesktopState();
	}

	private async Task RepairIconsAsync(bool fromTray)
	{
		await RunRepairIconsAsync(3, fromTray);
	}

	internal async Task RunRepairIconsAsync(int flags, bool fromTray = false)
	{
		bool shellIcons = (flags & 1) != 0;
		bool trayIcons = (flags & 2) != 0;
		if ((!shellIcons && !trayIcons) || _busy)
		{
			return;
		}
		string title;
		if (shellIcons & trayIcons)
		{
			title = "图标修复";
		}
		else
		{
			title = (shellIcons ? "修复桌面图标" : "修复托盘图标");
		}
		SetBusy(busy: true, title + "：正在处理");
		NativeResult nativeResult;
		try
		{
			nativeResult = await Task.Run(() => NativeCore.RepairShellIcons(shellIcons, trayIcons));
		}
		catch (Exception ex)
		{
			nativeResult = NativeResult.Failure((ex is DllNotFoundException) ? "未找到原生内核 YingLong.Core.dll，请确认它与主程序在同一目录" : ("操作失败：" + ex.Message));
		}
		SetBusy(busy: false, null);
		ShowResult(title, nativeResult);
		if (fromTray)
		{
			TrayCoordinator.Notify("repair-icons", Localization.T(title), Localization.T(nativeResult.Message), !nativeResult.IsOk);
		}
		RefreshDesktopState();
	}

	private async Task ApplyDesktopIconsAsync(bool visible, bool fromTray = false)
	{
		SetBusy(busy: true, visible ? "桌面图标：正在显示" : "桌面图标：正在隐藏");
		NativeResult nativeResult;
		try
		{
			nativeResult = await Task.Run(() => NativeCore.SetDesktopIconsVisible(visible));
		}
		catch (Exception ex)
		{
			nativeResult = NativeResult.Failure("操作失败：" + ex.Message);
		}
		SetBusy(busy: false, null);
		ShowResult("桌面图标", nativeResult);
		if (fromTray)
		{
			TrayCoordinator.Notify("desktop-icons", "桌面图标", visible ? "已显示桌面图标" : "已隐藏桌面图标", !nativeResult.IsOk);
		}
		RefreshDesktopState();
	}

	private async Task<bool> ConfirmAsync(ToolAction action, bool fromTray = false)
	{
		if (fromTray && !AppWindow.IsVisible)
		{
			return true;
		}
		(string, bool, string) tuple = RiskOf(action.Key);
		return await ConfirmDialog.AskAsync(Content.XamlRoot, action.Title, tuple.Item1, tuple.Item2, tuple.Item3);
	}

	private static (string Impact, bool Revertible, string Hint) RiskOf(string key)
	{
		return key switch
		{
			"shutdown" => (Impact: "计算机将立即关机，请先保存正在编辑的文件。", Revertible: false, Hint: ""), 
			"restart" => (Impact: "计算机将立即重启，未保存的内容可能丢失。", Revertible: false, Hint: ""), 
			"advanced-restart" => (Impact: "计算机将重启并停留在高级启动菜单，完成排查前无法正常进入系统。", Revertible: true, Hint: "可以撤回：再次重启即可回到正常系统。"), 
			"firmware" => (Impact: "计算机将重启并直接进入主板固件（BIOS/UEFI）设置界面。", Revertible: true, Hint: "可以撤回：不做改动直接退出，系统照常启动。"), 
			"repair-icons" => (Impact: "桌面与文件资源管理器窗口会被关闭，任务栏会短暂消失后自动恢复，未保存的对话框不受影响。", Revertible: true, Hint: "可以撤回：图标缓存会自动重建，不需要手工修复。"), 
			"reset-network" => (Impact: "将重置 Winsock 与 TCP/IP 协议栈，期间可能短暂断网，重启后完全生效。", Revertible: true, Hint: "可以撤回：重置前会记下原配置，可在设置里还原。"), 
			"lock" => (Impact: "将立即锁定当前会话并返回登录界面。", Revertible: true, Hint: "可以撤回：重新登录即可恢复。"), 
			_ => (Impact: "该操作会立即生效。", Revertible: false, Hint: ""), 
		};
	}

	private void OnNavToggleClick(object sender, RoutedEventArgs e)
	{
		Section.ToggleNav();
	}

	private void SetBusy(bool busy, string? message)
	{
		_busy = busy;
		BusyRing.IsActive = busy;
		BusyRing.Visibility = ((!busy) ? Visibility.Collapsed : Visibility.Visible);
		if (!string.IsNullOrEmpty(message))
		{
			StatusText.Text = message;
		}
	}

	private void ShowResult(string title, NativeResult result)
	{
		StatusText.Text = (result.IsOk ? ("✓ " + title + "：" + result.Message) : ("⚠ " + title + "：" + result.Message));
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///MainWindow.xaml");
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
			break;
		case 3:
			AppTitleBar = target.As<Grid>();
			break;
		case 4:
			Section = target.As<SectionView>();
			break;
		case 5:
			ScrollAnchorLayer = target.As<Canvas>();
			break;
		case 6:
			NavToggleButton = target.As<Button>();
			NavToggleButton.Click += OnNavToggleClick;
			break;
		case 7:
			BusyRing = target.As<ProgressRing>();
			break;
		case 8:
			StatusText = target.As<TextBlock>();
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

	static MainWindow()
	{
		Version version = typeof(MainWindow).Assembly.GetName().Version;
		AppVersion = (((object)version != null) ? $"{version.Major}.{version.Minor}.{version.Build}" : "0.0.0");
	}
}
