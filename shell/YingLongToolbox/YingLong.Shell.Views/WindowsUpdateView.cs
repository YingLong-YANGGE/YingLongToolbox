using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class WindowsUpdateView : UserControl, IComponentConnector
{
	private enum UpdateMode
	{
		Default,
		Pause,
		Off
	}

	private bool _applying;

	private DateTime _pauseDate = DateTime.Today.AddYears(1);

	private UpdateMode _mode = UpdateMode.Pause;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock MedicState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock UsoSvcState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock WuauservState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StateText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel PausePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock PauseHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button ApplyButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock PauseUntilText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button PauseThreeMonthsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button PauseSixMonthsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button PauseYearButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private CalendarDatePicker PauseDatePicker;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ModeDefaultButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ModePauseButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton ModeOffButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SubtitleText;

	private bool _repairSetup;

	private bool _repairing;

	private Button? _repairButton;

	private TextBlock? _repairResult;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	public WindowsUpdateView()
	{
		InitializeComponent();
		TitleText.Text = Localization.T("Windows 更新");
		SubtitleText.Text = Localization.T("决定系统补丁什么时候装进来：默认、暂停到某天、彻底暂停，三选一");
		RefreshButton.Content = Localization.T("刷新");
		ModeDefaultButton.Content = Localization.T("默认");
		ModePauseButton.Content = Localization.T("暂停到某天");
		ModeOffButton.Content = Localization.T("彻底暂停");
		PauseThreeMonthsButton.Content = Localization.T("3 个月");
		PauseSixMonthsButton.Content = Localization.T("6 个月");
		PauseYearButton.Content = Localization.T("1 年");
		PauseDatePicker.PlaceholderText = Localization.T("指定日期");
		PauseHint.Text = Localization.T("系统自己最多只肯暂停 5 周，这里直接写到期时间，停一年甚至更久都行；暂停只拦下载和安装，「彻底暂停」则是把下面的更新服务整个停掉。");
		HintText.Text = Localization.T("「彻底暂停」不设到期日：Windows 更新、更新 Orchestrator 服务与底层体检服务一起停掉并置为禁用，所以系统设置里的更新页会报「出现错误」，属正常；要打补丁时切回「默认」。这一步要管理员权限。");
		PauseDatePicker.Date = _pauseDate;
		SelectMode(UpdateMode.Pause, silent: true);
		Loaded += (object _, RoutedEventArgs _) =>
		{
			RefreshState();
			SetupRepairSection();
		};
	}

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	internal void RefreshNow()
	{
		RefreshState();
	}

	private void SetupRepairSection()
	{
		if (_repairSetup)
		{
			return;
		}
		_repairSetup = true;
		DependencyObject? current = HintText;
		StackPanel? host = null;
		while (current != null)
		{
			DependencyObject? parent = VisualTreeHelper.GetParent(current);
			if (parent is ScrollViewer)
			{
				break;
			}
			if (parent is StackPanel stackPanel)
			{
				host = stackPanel;
			}
			current = parent;
		}
		if (host == null)
		{
			return;
		}
		Border card = new Border
		{
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(16.0, 14.0, 16.0, 14.0),
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Border? referenceCard = null;
		foreach (UIElement child in host.Children)
		{
			if (child is Border border && border.Background != null && !(border.Background is SolidColorBrush transparent && transparent.Color.A == 0))
			{
				referenceCard = border;
				break;
			}
		}
		ApplyRepairCardTheme(card, referenceCard);
		card.ActualThemeChanged += (FrameworkElement _, object _) =>
		{
			DispatcherQueue.TryEnqueue(() => ApplyRepairCardTheme(card, referenceCard));
		};
		StackPanel panel = new StackPanel
		{
			Spacing = 8.0
		};
		panel.Children.Add(new TextBlock
		{
			Text = Localization.T("更新组件修复"),
			FontSize = 14.0,
			FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
		});
		panel.Children.Add(new TextBlock
		{
			Text = Localization.T("更新卡住、反复失败或一直转圈时用：会停掉更新相关服务，把 SoftwareDistribution 和 catroot2 改名备份，再把原本在运行的服务重新拉起来。过程中更新会暂时不可用，最长约两分钟。"),
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			Opacity = 0.78
		});
		Button button = new Button
		{
			Content = Localization.T("修复更新组件"),
			HorizontalAlignment = HorizontalAlignment.Left,
			Padding = new Thickness(14.0, 6.0, 14.0, 6.0)
		};
		button.Click += OnRepairComponentsClick;
		panel.Children.Add(button);
		TextBlock result = new TextBlock
		{
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			Visibility = Visibility.Collapsed
		};
		panel.Children.Add(result);
		card.Child = panel;
		host.Children.Add(card);
		_repairButton = button;
		_repairResult = result;
	}

	private static void ApplyRepairCardTheme(Border card, Border? referenceCard)
	{
		if (referenceCard != null)
		{
			card.Background = referenceCard.Background;
			card.BorderBrush = referenceCard.BorderBrush;
			return;
		}
		bool dark = card.ActualTheme == ElementTheme.Dark;
		card.Background = new SolidColorBrush(dark ? Windows.UI.Color.FromArgb(13, 255, 255, 255) : Windows.UI.Color.FromArgb(179, 255, 255, 255));
		card.BorderBrush = new SolidColorBrush(dark ? Windows.UI.Color.FromArgb(25, 255, 255, 255) : Windows.UI.Color.FromArgb(15, 0, 0, 0));
	}

	private async void OnRepairComponentsClick(object sender, RoutedEventArgs e)
	{
		if (_repairing)
		{
			return;
		}
		_repairing = true;
		if (_repairButton != null)
		{
			_repairButton.IsEnabled = false;
		}
		if (_repairResult != null)
		{
			_repairResult.Visibility = Visibility.Visible;
			_repairResult.Text = Localization.T("正在修复更新组件，可能需要一两分钟，请不要关闭窗口…");
		}
		NativeResult result;
		if (NativeCore.IsElevated)
		{
			result = await Task.Run(() => NativeCore.RepairUpdateComponents());
		}
		else
		{
			result = await ElevationService.RunElevatedAsync("repair-update-components", 180);
		}
		if (_repairResult != null)
		{
			_repairResult.Text = Localization.T(result.Message);
		}
		_repairing = false;
		if (_repairButton != null)
		{
			_repairButton.IsEnabled = true;
		}
		RefreshState();
	}

	private void SelectMode(UpdateMode mode, bool silent = false)
	{
		_mode = mode;
		ModeDefaultButton.IsChecked = mode == UpdateMode.Default;
		ModePauseButton.IsChecked = mode == UpdateMode.Pause;
		ModeOffButton.IsChecked = mode == UpdateMode.Off;
		PausePanel.Visibility = ((mode != UpdateMode.Pause) ? Visibility.Collapsed : Visibility.Visible);
		Button applyButton = ApplyButton;
		applyButton.Content = Localization.T(mode switch
		{
			UpdateMode.Pause => "暂停到此日期", 
			UpdateMode.Off => "彻底暂停更新", 
			_ => "恢复默认", 
		});
		if (mode == UpdateMode.Pause && !silent)
		{
			RefreshPauseUntilText();
		}
	}

	private void OnModeDefaultClick(object sender, RoutedEventArgs e)
	{
		SelectMode(UpdateMode.Default);
	}

	private void OnModePauseClick(object sender, RoutedEventArgs e)
	{
		SelectMode(UpdateMode.Pause);
	}

	private void OnModeOffClick(object sender, RoutedEventArgs e)
	{
		SelectMode(UpdateMode.Off);
	}

	private void OnPausePresetClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: string tag } && int.TryParse(tag, out var result))
		{
			_pauseDate = DateTime.Today.AddMonths(result);
			PauseDatePicker.Date = _pauseDate;
			RefreshPauseUntilText();
		}
	}

	private void OnPauseDateChanged(CalendarDatePicker sender, CalendarDatePickerDateChangedEventArgs args)
	{
		DateTimeOffset? newDate = args.NewDate;
		if (newDate.HasValue)
		{
			_pauseDate = newDate.GetValueOrDefault().LocalDateTime.Date;
			RefreshPauseUntilText();
		}
	}

	private void RefreshPauseUntilText()
	{
		PauseUntilText.Text = Localization.T("将暂停到 ") + _pauseDate.ToString(Localization.T("yyyy/M/d"));
	}

	private void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		RefreshState();
	}

	private void RefreshState()
	{
		WuauservState.Text = Localization.T(UpdateService.ServiceStateText("wuauserv"));
		UsoSvcState.Text = Localization.T(UpdateService.ServiceStateText("UsoSvc"));
		MedicState.Text = Localization.T(UpdateService.ServiceStateText("WaaSMedicSvc"));
		DateTime? dateTime = UpdateService.PausedUntil();
		UpdateState updateState = UpdateService.CurrentState();
		if (updateState == UpdateState.Off)
		{
			StateText.Text = Localization.T("更新已彻底暂停，更新服务永久停用，需要补丁时切回「默认」");
			SelectMode(UpdateMode.Off, silent: true);
		}
		else if (dateTime.HasValue)
		{
			StateText.Text = Localization.T("更新已暂停，直到 ") + dateTime.Value.ToString(Localization.T("yyyy/M/d")) + Localization.T(" 为止");
			_pauseDate = dateTime.Value.Date;
			PauseDatePicker.Date = dateTime;
			SelectMode(UpdateMode.Pause, silent: true);
		}
		else if (updateState == UpdateState.ServiceDown)
		{
			StateText.Text = Localization.T("启动类型已恢复，更新服务还没起来，重启后自动起来");
			SelectMode(UpdateMode.Default, silent: true);
		}
		else
		{
			StateText.Text = Localization.T("更新按系统默认走");
			SelectMode(UpdateMode.Default, silent: true);
		}
		RefreshPauseUntilText();
	}

	private async void OnApplyClick(object sender, RoutedEventArgs e)
	{
		if (!_applying)
		{
			_applying = true;
			ApplyButton.IsEnabled = false;
			StateText.Text = Localization.T("正在等管理员确认…");
			NativeResult nativeResult = _mode switch
			{
				UpdateMode.Pause => await ElevationService.RunElevatedAsync(UpdateService.PauseActionFor(_pauseDate)), 
				UpdateMode.Off => await ElevationService.RunElevatedAsync("windows-update-off"), 
				_ => await ElevationService.RunElevatedAsync("windows-update-on"), 
			};
			StateText.Text = Localization.T(nativeResult.Message);
			_applying = false;
			ApplyButton.IsEnabled = true;
			if (nativeResult.IsOk)
			{
				RefreshState();
				StateText.Text = Localization.T(nativeResult.Message);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/WindowsUpdateView.xaml");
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
			HintText = target.As<TextBlock>();
			break;
		case 3:
			MedicState = target.As<TextBlock>();
			break;
		case 4:
			UsoSvcState = target.As<TextBlock>();
			break;
		case 5:
			WuauservState = target.As<TextBlock>();
			break;
		case 6:
			StateText = target.As<TextBlock>();
			break;
		case 7:
			PausePanel = target.As<StackPanel>();
			break;
		case 8:
			PauseHint = target.As<TextBlock>();
			break;
		case 9:
			ApplyButton = target.As<Button>();
			ApplyButton.Click += OnApplyClick;
			break;
		case 10:
			PauseUntilText = target.As<TextBlock>();
			break;
		case 11:
			PauseThreeMonthsButton = target.As<Button>();
			PauseThreeMonthsButton.Click += OnPausePresetClick;
			break;
		case 12:
			PauseSixMonthsButton = target.As<Button>();
			PauseSixMonthsButton.Click += OnPausePresetClick;
			break;
		case 13:
			PauseYearButton = target.As<Button>();
			PauseYearButton.Click += OnPausePresetClick;
			break;
		case 14:
			PauseDatePicker = target.As<CalendarDatePicker>();
			PauseDatePicker.DateChanged += OnPauseDateChanged;
			break;
		case 15:
			ModeDefaultButton = target.As<ToggleButton>();
			ModeDefaultButton.Click += OnModeDefaultClick;
			break;
		case 16:
			ModePauseButton = target.As<ToggleButton>();
			ModePauseButton.Click += OnModePauseClick;
			break;
		case 17:
			ModeOffButton = target.As<ToggleButton>();
			ModeOffButton.Click += OnModeOffClick;
			break;
		case 18:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 19:
			TitleText = target.As<TextBlock>();
			break;
		case 20:
			SubtitleText = target.As<TextBlock>();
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
