using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.UI;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

public sealed partial class SettingsView
{
	private Border BuildFsBackupCard()
	{
		StackPanel body = new StackPanel();
		StackPanel tabBar = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 26.0,
			Margin = new Thickness(18.0, 4.0, 18.0, 0.0)
		};
		Border[] panels = new Border[3];
		StackPanel[] tabViews = new StackPanel[3];
		TextBlock[] labels = new TextBlock[3];
		Border[] lines = new Border[3];
		string[] titles = { "配置备份", "安全兜底", "自动维护" };
		for (int i = 0; i < 3; i++)
		{
			int index = i;
			StackPanel tab = new StackPanel { Spacing = 5.0 };
			TextBlock label = new TextBlock
			{
				Text = Localization.T(titles[i]),
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold
			};
			lines[i] = new Border
			{
				Height = 2.0,
				CornerRadius = new CornerRadius(1.0),
				Visibility = Visibility.Collapsed
			};
			tab.Children.Add(label);
			tab.Children.Add(lines[i]);
			Border hit = new Border
			{
				Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
				Padding = new Thickness(2.0, 4.0, 2.0, 0.0),
				Child = tab
			};
			hit.Tapped += delegate
			{
				FsShowBackupTab(index, panels, tabViews, labels, lines);
			};
			tabBar.Children.Add(hit);
			labels[i] = label;
		}
		body.Children.Add(tabBar);
		StackPanel host = new StackPanel { Padding = new Thickness(18.0, 6.0, 18.0, 16.0), Spacing = 8.0 };
		panels[0] = BuildFsBackupPanel();
		panels[1] = BuildFsSafetyPanel();
		panels[2] = BuildFsMaintenancePanel();
		for (int j = 0; j < 3; j++)
		{
			panels[j].Visibility = (j == 0 ? Visibility.Visible : Visibility.Collapsed);
			host.Children.Add(panels[j]);
		}
		body.Children.Add(host);
		Border card = FsOuterCard("备份与维护", "配置备份 · 安全兜底 · 自动维护", body);
		FsShowBackupTab(0, panels, tabViews, labels, lines);
		return card;
	}

	private void FsShowBackupTab(int index, Border[] panels, StackPanel[] tabViews, TextBlock[] labels, Border[] lines)
	{
		for (int i = 0; i < panels.Length && i < labels.Length; i++)
		{
			bool on = i == index;
			if (panels[i] != null)
			{
				panels[i].Visibility = (on ? Visibility.Visible : Visibility.Collapsed);
			}
			labels[i].Foreground = (on ? FsAccentBrush() : FsSecondaryTextBrush());
			lines[i].Background = FsAccentBrush();
			lines[i].Visibility = (on ? Visibility.Visible : Visibility.Collapsed);
		}
	}

	private Border FsFlatPanel()
	{
		return new Border
		{
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			BorderThickness = new Thickness(0.0),
			Padding = new Thickness(0.0)
		};
	}

	private Border BuildFsBackupPanel()
	{
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		stack.Children.Add(RsLabel("把当前主题、字体、颜色、导航顺序与启动设置一起导出为 JSON，换机或重装后可重新导入。", 12.0, 0.62, wrap: true));
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		Button export = FsTextButton("导出配置…");
		export.Click += async delegate
		{
			await ExportRsSettingsAsync();
		};
		Button import = FsTextButton("导入配置…");
		import.Click += async delegate
		{
			await ImportRsSettingsAsync();
		};
		buttons.Children.Add(export);
		buttons.Children.Add(import);
		stack.Children.Add(buttons);
		Border panel = FsFlatPanel();
		panel.Child = stack;
		return panel;
	}

	private Border BuildFsSafetyPanel()
	{
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		Grid header = new Grid { ColumnSpacing = 12.0 };
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		StackPanel text = new StackPanel { Spacing = 2.0 };
		text.Children.Add(RsLabel("高风险操作前自动创建系统还原点", 13.0, 0.92, semibold: true));
		text.Children.Add(RsLabel("改启动设置、重置网络这类不好回退的动作，执行前先建一个系统还原点。", 11.5, 0.52, wrap: true));
		header.Children.Add(text);
		ToggleButton toggle = CreateRsSwitch("自动创建还原点");
		Grid.SetColumn(toggle, 1);
		header.Children.Add(toggle);
		stack.Children.Add(header);
		TextBlock status = new TextBlock
		{
			FontSize = 11.5,
			Opacity = 0.68,
			TextWrapping = TextWrapping.Wrap
		};
		_rsProtectionStatus = status;
		stack.Children.Add(status);
		StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
		Button create = FsTextButton("立即建一个还原点");
		create.Click += async delegate
		{
			create.IsEnabled = false;
			SetStatus(Localization.T("正在创建系统还原点…"));
			try
			{
				NativeResult result = await RestorePointService.CreateAsync();
				SetStatus(result.IsOk ? Localization.T("已创建系统还原点") : result.Message);
			}
			catch (Exception ex)
			{
				SetStatus(Localization.T("创建还原点失败：") + ex.Message);
			}
			finally
			{
				create.IsEnabled = true;
				UpdateRsProtectionStatus();
			}
		};
		Button open = FsTextButton("系统保护设置");
		open.Click += delegate
		{
			try
			{
				RestorePointService.OpenProtectionPage();
				SetStatus(Localization.T("已打开系统保护设置：把系统盘的保护打开后再回来试"));
			}
			catch (Exception ex)
			{
				SetStatus(ex.Message);
			}
		};
		buttons.Children.Add(create);
		buttons.Children.Add(open);
		stack.Children.Add(buttons);
		stack.Children.Add(RsLabel("需要管理员权限；系统保护没开、或 24 小时内已经建过还原点时建不成，只会在状态栏提示，不会拦住动作。", 11.5, 0.5, wrap: true));
		_rsRestoreToggle = toggle;
		_rsSync = true;
		toggle.IsChecked = SettingsService.Current.AutoRestorePoint;
		UpdateRsSwitchVisual(toggle);
		_rsSync = false;
		toggle.Checked += delegate
		{
			if (!_rsSync)
			{
				SettingsService.SetAutoRestorePoint(true);
				SetStatus(Localization.T("已开启：改启动设置、重置网络前会先建还原点"));
				UpdateRsProtectionStatus();
			}
		};
		toggle.Unchecked += delegate
		{
			if (!_rsSync)
			{
				SettingsService.SetAutoRestorePoint(false);
				SetStatus(Localization.T("已关闭：高风险动作前不再建还原点"));
				UpdateRsProtectionStatus();
			}
		};
		UpdateRsProtectionStatus();
		Border panel = FsFlatPanel();
		panel.Child = stack;
		return panel;
	}

	private Border BuildFsMaintenancePanel()
	{
		AppSettings settings = SettingsService.Current;
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		Grid header = new Grid { ColumnSpacing = 12.0 };
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		StackPanel text = new StackPanel { Spacing = 2.0 };
		text.Children.Add(RsLabel("定期自动执行维护", 13.0, 0.92, semibold: true));
		text.Children.Add(RsLabel("按设定的间隔在后台刷新 DNS 缓存、清理图标缓存并刷新资源管理器。", 11.5, 0.52, wrap: true));
		header.Children.Add(text);
		ToggleButton toggle = CreateRsSwitch("自动维护");
		Grid.SetColumn(toggle, 1);
		header.Children.Add(toggle);
		stack.Children.Add(header);
		Border panel = FsFlatPanel();
		StackPanel panelStack = new StackPanel { Spacing = 10.0 };
		Grid intervalGrid = new Grid { ColumnSpacing = 12.0 };
		intervalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(96.0) });
		intervalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock intervalLabel = RsLabel("维护间隔", 12.5, 0.8);
		Grid.SetColumn(intervalLabel, 0);
		intervalGrid.Children.Add(intervalLabel);
		ComboBox interval = new ComboBox { Width = 160.0 };
		interval.Items.Add(Localization.T("每 3 天"));
		interval.Items.Add(Localization.T("每周"));
		interval.Items.Add(Localization.T("每两周"));
		interval.Items.Add(Localization.T("每月"));
		_rsSync = true;
		interval.SelectedIndex = settings.MaintenanceIntervalDays switch
		{
			3 => 0,
			14 => 2,
			30 => 3,
			_ => 1,
		};
		_rsSync = false;
		Grid.SetColumn(interval, 1);
		intervalGrid.Children.Add(interval);
		panelStack.Children.Add(intervalGrid);
		CheckBox dns = new CheckBox { Content = Localization.T("刷新 DNS 缓存"), IsChecked = settings.MaintenanceFlushDns };
		CheckBox icons = new CheckBox { Content = Localization.T("修复图标缓存（会重启资源管理器）"), IsChecked = settings.MaintenanceRepairIcons };
		string[] checkKeys = { "CheckBoxCheckBackgroundFillChecked", "CheckBoxCheckBackgroundFillCheckedPointerOver", "CheckBoxCheckBackgroundFillCheckedPressed", "CheckBoxCheckBackgroundStrokeChecked", "CheckBoxCheckBackgroundStrokeCheckedPointerOver", "CheckBoxCheckBackgroundStrokeCheckedPressed" };
		foreach (CheckBox box in new CheckBox[2] { dns, icons })
		{
			foreach (string key in checkKeys)
			{
				box.Resources[key] = FsAccentBrush();
			}
		}
		panelStack.Children.Add(dns);
		panelStack.Children.Add(icons);
		StackPanel runRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
		Button run = FsTextButton("立即维护一次");
		TextBlock last = new TextBlock
		{
			FontSize = 11.5,
			Opacity = 0.56,
			VerticalAlignment = VerticalAlignment.Center
		};
		last.Text = DescribeLastRun(MaintenanceService.ReadLastRunUtc());
		runRow.Children.Add(run);
		runRow.Children.Add(last);
		panelStack.Children.Add(runRow);
		panelStack.Children.Add(RsLabel("手动执行不会修改自动维护开关；上次执行时间会显示在按钮旁边。", 11.5, 0.5, wrap: true));
		panel.Child = panelStack;
		_rsMaintPanel = panel;
		_rsMaintToggle = toggle;
		_rsMaintInterval = interval;
		_rsDnsCheck = dns;
		_rsIconCheck = icons;
		_rsMaintLast = last;
		_rsMaintRunButton = run;
		panel.Opacity = (settings.MaintenanceEnabled ? 1.0 : 0.45);
		panel.IsHitTestVisible = settings.MaintenanceEnabled;
		_rsSync = true;
		toggle.IsChecked = settings.MaintenanceEnabled;
		UpdateRsSwitchVisual(toggle);
		_rsSync = false;
		stack.Children.Add(panel);

		void SaveMaint(string reason)
		{
			if (_rsSync)
			{
				return;
			}
			int days = interval.SelectedIndex switch
			{
				0 => 3,
				2 => 14,
				3 => 30,
				_ => 7,
			};
			bool enabled = toggle.IsChecked == true;
			SettingsService.SetMaintenance(enabled, days, dns.IsChecked == true, icons.IsChecked == true);
			panel.Opacity = (enabled ? 1.0 : 0.45);
			panel.IsHitTestVisible = enabled;
			SetStatus(enabled ? Localization.Fmt("自动维护已开启：{0}执行一次", Localization.T(interval.SelectedItem?.ToString() ?? "每周")) : Localization.T("自动维护已关闭"));
		}
		toggle.Checked += delegate { SaveMaint("自动维护"); };
		toggle.Unchecked += delegate { SaveMaint("自动维护"); };
		interval.SelectionChanged += delegate { SaveMaint("自动维护"); };
		dns.Checked += delegate { SaveMaint("自动维护"); };
		dns.Unchecked += delegate { SaveMaint("自动维护"); };
		icons.Checked += delegate { SaveMaint("自动维护"); };
		icons.Unchecked += delegate { SaveMaint("自动维护"); };
		run.Click += async delegate
		{
			run.IsEnabled = false;
			SetStatus(Localization.T("正在维护…"));
			try
			{
				string message = await MaintenanceService.RunAsync(manual: true);
				SetStatus(message);
				if (_rsMaintLast != null)
				{
					_rsMaintLast.Text = DescribeLastRun(MaintenanceService.ReadLastRunUtc());
				}
			}
			finally
			{
				run.IsEnabled = true;
			}
		};
		Border result = FsFlatPanel();
		result.Child = stack;
		return result;
	}

	private Border BuildFsStartupCard()
	{
		AppSettings current = SettingsService.Current;
		StackPanel body = new StackPanel { Padding = new Thickness(18.0, 6.0, 18.0, 16.0), Spacing = 10.0 };
		Grid header = new Grid { ColumnSpacing = 12.0 };
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		StackPanel text = new StackPanel { Spacing = 2.0 };
		text.Children.Add(RsLabel("登录 Windows 后自动启动应龙工具箱", 13.0, 0.92, semibold: true));
		text.Children.Add(RsLabel("关闭时不会写入启动项；隐藏启动需要托盘操作保持开启。设置写入当前用户启动项，不需要管理员权限。", 11.5, 0.52, wrap: true));
		header.Children.Add(text);
		ToggleButton autoToggle = CreateRsSwitch("开机自动启动");
		Grid.SetColumn(autoToggle, 1);
		header.Children.Add(autoToggle);
		body.Children.Add(header);
		_rsAutoStartToggle = autoToggle;

		Border modePanel = new Border
		{
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(0.0)
		};
		(bool, string, string?, string)[] starts = new (bool, string, string?, string)[2]
		{
			(false, "隐藏窗口启动", "后台驻留托盘", "\ue7b8"),
			(true, "打开窗口启动", "启动后直接显示界面", "\ue8a9")
		};
		(bool hidden, string label, string? sub, string glyph)[] startItems = new (bool, string, string?, string)[2]
		{
			(false, "隐藏窗口启动", "后台驻留托盘", "\ue7b8"),
			(true, "打开窗口启动", "启动后直接显示界面", "\ue8a9")
		};
		Dictionary<string, (Border Tile, FontIcon Icon, TextBlock Label, TextBlock? Sub)> tiles = new Dictionary<string, (Border, FontIcon, TextBlock, TextBlock?)>();
		Action<string> updateStart = delegate(string active)
		{
			foreach (KeyValuePair<string, (Border Tile, FontIcon Icon, TextBlock Label, TextBlock? Sub)> pair in tiles)
			{
				bool on = string.Equals(pair.Key, active, StringComparison.OrdinalIgnoreCase);
				pair.Value.Tile.BorderBrush = (on ? FsAccentBrush() : FsControlBorderBrush());
				pair.Value.Tile.BorderThickness = new Thickness(on ? 1.5 : 1.0);
				pair.Value.Icon.Foreground = (on ? FsAccentBrush() : FsSecondaryTextBrush());
				pair.Value.Label.Foreground = (on ? FsAccentBrush() : FsPrimaryTextBrush());
			}
		};
		Grid modeRow = new Grid { ColumnSpacing = 10.0 };
		for (int i = 0; i < 2; i++)
		{
			modeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
			string key = startItems[i].hidden ? "visible" : "hidden";
			Grid content = new Grid { ColumnSpacing = 10.0 };
			content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
			FontIcon icon = new FontIcon { Glyph = startItems[i].glyph, FontSize = 18.0, VerticalAlignment = VerticalAlignment.Center };
			Grid.SetColumn(icon, 0);
			content.Children.Add(icon);
			StackPanel labelStack = new StackPanel { Spacing = 1.0, VerticalAlignment = VerticalAlignment.Center };
			TextBlock label = new TextBlock { Text = Localization.T(startItems[i].label), FontSize = 13.0, FontWeight = FontWeights.SemiBold };
			TextBlock sub = new TextBlock { Text = Localization.T(startItems[i].sub ?? string.Empty), FontSize = 10.5, Opacity = 0.5 };
			labelStack.Children.Add(label);
			labelStack.Children.Add(sub);
			Grid.SetColumn(labelStack, 1);
			content.Children.Add(labelStack);
			Border tile = new Border
			{
				Background = FsControlBackgroundBrush(),
				BorderBrush = FsControlBorderBrush(),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(7.0),
				Padding = new Thickness(12.0, 8.0, 12.0, 8.0),
				MinHeight = 48.0,
				Child = content
			};
			Border captured = tile;
			tile.Tapped += delegate
			{
				if (_rsSync)
				{
					return;
				}
				AppSettings cur = SettingsService.Current;
				if (!cur.AutoStart)
				{
					return;
				}
				bool hidden = key == "hidden";
				if (hidden && !cur.TrayEnabled)
				{
					SetStatus(Localization.T("托盘操作已关闭，隐藏启动后就没有入口了，请先打开托盘"));
					return;
				}
				if (!AutoStartService.Apply(true, hidden))
				{
					SetStatus(Localization.T("写入开机启动项失败，可能被安全软件拦下了"));
					return;
				}
				SettingsService.SetAutoStart(true, hidden);
				updateStart(key);
				SetStatus(Localization.T(hidden ? "启动方式：隐藏窗口启动，已保存" : "启动方式：打开窗口启动，已保存"));
			};
			tile.PointerEntered += delegate
			{
				captured.Background = FsSoftAccentBrush(12);
			};
			tile.PointerExited += delegate
			{
				captured.Background = FsControlBackgroundBrush();
			};
			Grid.SetColumn(tile, i);
			modeRow.Children.Add(tile);
			tiles[key] = (tile, icon, label, sub);
		}
		modePanel.Child = modeRow;
		_rsStartModePanel = modePanel;
		body.Children.Add(modePanel);
		body.Children.Add(RsLabel("启动方式只会在开机自动启动开启后生效。", 11.5, 0.5, wrap: true));

		bool autoOn = AutoStartService.IsEnabled();
		_rsSync = true;
		autoToggle.IsChecked = autoOn;
		UpdateRsSwitchVisual(autoToggle);
		_rsSync = false;
		modePanel.Opacity = (autoOn ? 1.0 : 0.42);
		updateStart(current.StartHidden ? "hidden" : "visible");
		autoToggle.Checked += delegate
		{
			if (!_rsSync)
			{
				AppSettings cur = SettingsService.Current;
				bool hidden = cur.StartHidden;
				if (!AutoStartService.Apply(true, hidden))
				{
					_rsSync = true;
					SetRsSwitch(autoToggle, false);
					_rsSync = false;
					SetStatus(Localization.T("开机启动写启动项失败，可能被安全软件拦下了"));
					return;
				}
				if (hidden && !cur.TrayEnabled)
				{
					hidden = false;
					AutoStartService.Apply(true, false);
					updateStart("visible");
				}
				SettingsService.SetAutoStart(true, hidden);
				modePanel.Opacity = 1.0;
				SetStatus(Localization.Fmt("开机启动已打开：{0}", Localization.T(hidden ? "隐藏窗口启动" : "打开窗口启动")));
			}
		};
		autoToggle.Unchecked += delegate
		{
			if (!_rsSync)
			{
				AppSettings cur = SettingsService.Current;
				if (!AutoStartService.Apply(false, cur.StartHidden))
				{
					_rsSync = true;
					SetRsSwitch(autoToggle, true);
					_rsSync = false;
					SetStatus(Localization.T("关闭开机启动失败，可能被安全软件拦下了"));
					return;
				}
				SettingsService.SetAutoStart(false, cur.StartHidden);
				modePanel.Opacity = 0.42;
				SetStatus(Localization.T("开机启动已关闭"));
			}
		};
		return FsOuterCard("开机自动启动", autoOn ? "已开启" : "已关闭", body);
	}

	private Border BuildFsAboutCard()
	{
		Border card = new Border
		{
			Background = FsCardBackgroundBrush(),
			BorderBrush = FsCardBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(22.0, 18.0, 22.0, 20.0)
		};
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		Grid idRow = new Grid { ColumnSpacing = 14.0 };
		idRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		idRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		Image logo = new Image
		{
			Width = 54.0,
			Height = 54.0,
			Source = new BitmapImage(ThemeService.BrandGlyphUri(ThemeService.IsLight())),
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(logo, 0);
		idRow.Children.Add(logo);
		StackPanel idText = new StackPanel { Spacing = 3.0, VerticalAlignment = VerticalAlignment.Center };
		idText.Children.Add(new TextBlock
		{
			Text = Localization.T("应龙工具箱"),
			FontSize = 20.0,
			FontWeight = FontWeights.SemiBold
		});
		string versionText = string.IsNullOrEmpty(_version) ? Localization.T("版本 1.1.0") : Localization.Fmt("版本 {0}", _version);
		TextBlock version = new TextBlock { Text = versionText, FontSize = 12.5, Opacity = 0.62 };
		_rsAboutVersion = version;
		idText.Children.Add(version);
		idText.Children.Add(new TextBlock
		{
			Text = Localization.T("面向 Windows 10 或 11 的本地桌面工具箱"),
			FontSize = 12.5,
			Opacity = 0.68,
			TextWrapping = TextWrapping.Wrap
		});
		Grid.SetColumn(idText, 1);
		idRow.Children.Add(idText);
		stack.Children.Add(idRow);
		stack.Children.Add(RsLabel("应龙工具箱把电源与启动、桌面与工具、常用与隐私、上网与电池、硬件与重装、开机启动项、系统维护和快捷设定集中在一个窗口里，让常用的系统操作更快、更直观。", 12.5, 0.72, wrap: true));
		stack.Children.Add(RsLabel("界面基于 WinUI 3，支持明暗主题、云母与亚克力窗口材质、自定义主题颜色、字体和导航布局；导航项和分组页签都可以拖动排序。配置保存在本机，并支持导出、导入备份。", 12.5, 0.72, wrap: true));
		stack.Children.Add(RsLabel("系统能力由 Rust 内核提供，界面层只负责展示与调用；启动检测、系统维护等操作都会给出明确的结果和失败提示。", 12.5, 0.72, wrap: true));
		StackPanel info = new StackPanel { Spacing = 5.0, Margin = new Thickness(0.0, 2.0, 0.0, 0.0) };
		info.Children.Add(FsAboutInfoRow("运行环境", "Windows 10 或 11 64 位"));
		info.Children.Add(FsAboutInfoRow("界面 · 内核", "WinUI 3 · Rust"));
		info.Children.Add(FsAboutInfoRow("开源仓库", "github.com/YingLong-YANGGE/YingLongToolbox"));
		stack.Children.Add(info);
		Button github = FsTextButton("项目主页与问题反馈  ›");
		github.HorizontalAlignment = HorizontalAlignment.Left;
		github.Click += delegate
		{
			try
			{
				Process.Start(new ProcessStartInfo("https://github.com/YingLong-YANGGE/YingLongToolbox")
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				SetStatus(Localization.T("打开主页失败：") + ex.Message);
			}
		};
		stack.Children.Add(github);
		card.Child = stack;
		return card;
	}

	private Grid FsAboutInfoRow(string label, string value)
	{
		Grid row = new Grid { ColumnSpacing = 14.0 };
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(88.0) });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		TextBlock left = new TextBlock { Text = Localization.T(label), FontSize = 12.0, Opacity = 0.5 };
		TextBlock right = new TextBlock { Text = Localization.T(value), FontSize = 12.0, Opacity = 0.78, TextWrapping = TextWrapping.Wrap };
		Grid.SetColumn(left, 0);
		Grid.SetColumn(right, 1);
		row.Children.Add(left);
		row.Children.Add(right);
		return row;
	}
}