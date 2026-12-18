using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class TogglesView : UserControl, IComponentConnector
{
	private static readonly (string Id, string Title, string Description)[] Common = new (string, string, string)[6]
	{
		("show-ext", "显示文件扩展名", "文件名后面带上 .txt、.jpg 这类后缀，一眼看出是什么文件，也不容易被伪装文件骗到"),
		("show-hidden", "显示隐藏文件", "把隐藏的文件夹显示出来，找 AppData 这类目录时不用再翻设置"),
		("taskbar-left", "任务栏图标靠左", "Windows 11 默认把图标放中间，靠左跟 Windows 10 的习惯一样"),
		("win10-menu", "用回 Win10 右键菜单", "右键直接出全部选项，不用再点一次“显示更多选项”"),
		("track-docs", "不记录最近打开的文件", "开始菜单和资源管理器里不再显示你最近开过哪些文件"),
		("search-web", "关掉搜索里的网页结果", "开始菜单搜索只找本机的内容，不偷偷往网上跑")
	};

	private static readonly (string Id, string Title, string Description)[] Privacy = new (string, string, string)[6]
	{
		("start-suggest", "关掉开始菜单的推荐", "开始菜单不再推荐“建议”的应用和内容"),
		("start-subscribed", "关掉开始菜单里的推广", "微软塞进开始菜单的推广内容不再出现"),
		("settings-suggest", "关掉设置里的建议", "设置页面不再冒出“建议你试试”的卡片"),
		("welcome-experience", "关掉欢迎体验弹窗", "装完更新后不再自己弹窗介绍新功能"),
		("lock-ads", "关掉锁屏广告", "锁屏只显示图片和时间，不放推广内容"),
		("explorer-sync-ads", "关掉资源管理器里的同步提示", "文件夹顶部不再提示“同步你的设置”这类广告")
	};

	private readonly IReadOnlyList<(string Id, string Title, string Description)> _rows;

	private bool _loading;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel RowsPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RestartButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SubtitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	public TogglesView(bool privacy)
	{
		_rows = (privacy ? Privacy : Common);
		InitializeComponent();
		TitleText.Text = Localization.T(privacy ? "隐私与推荐" : "常用设置");
		SubtitleText.Text = Localization.T(privacy ? "把系统自带的推荐、广告和推销内容关掉，界面干净一点" : "装完系统先调这几项，用起来更顺手");
		RefreshButton.Content = Localization.T("刷新");
		RestartButton.Content = Localization.T("重启资源管理器");
		HintText.Text = Localization.T("改完任务栏和右键菜单，需要重启一次资源管理器才看得到效果。桌面会闪一下，属于正常现象。");
		Loaded += (object _, RoutedEventArgs _) =>
		{
			Refresh();
		};
	}

	private void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		Refresh();
	}

	private void Refresh()
	{
		_loading = true;
		RowsPanel.Children.Clear();
		var (nativeResult, json) = NativeCore.ReadTweaks();
		if (!nativeResult.IsOk)
		{
			RowsPanel.Children.Add(new TextBlock
			{
				Text = Localization.T("读不到设置状态，请稍后刷新"),
				FontSize = 12.5,
				Opacity = 0.72
			});
			_loading = false;
			return;
		}
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			foreach (JsonElement item in jsonDocument.RootElement.EnumerateArray())
			{
				string text = item.GetProperty("id").GetString();
				if (!string.IsNullOrEmpty(text))
				{
					dictionary[text] = item.GetProperty("on").GetBoolean();
				}
			}
		}
		catch (JsonException)
		{
			_loading = false;
			return;
		}
		foreach (var (text2, title, description) in _rows)
		{
			if (dictionary.TryGetValue(text2, out var value))
			{
				RowsPanel.Children.Add(CreateRow(text2, title, description, value));
			}
		}
		_loading = false;
	}

	private FrameworkElement CreateRow(string id, string title, string description, bool on)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 14.0,
			Padding = new Thickness(0.0, 4.0, 0.0, 4.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = Localization.T(title),
			FontSize = 13.5
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = Localization.T(description),
			FontSize = 11.5,
			TextWrapping = TextWrapping.Wrap,
			Opacity = 0.72
		});
		grid.Children.Add(stackPanel);
		ToggleSwitch toggleSwitch = new ToggleSwitch
		{
			IsOn = on,
			Tag = id,
			OnContent = string.Empty,
			OffContent = string.Empty,
			MinWidth = 0.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		toggleSwitch.Toggled += OnToggleChanged;
		Grid.SetColumn(toggleSwitch, 1);
		grid.Children.Add(toggleSwitch);
		return grid;
	}

	private void OnToggleChanged(object sender, RoutedEventArgs e)
	{
		if (!_loading && sender is ToggleSwitch { Tag: string tag } toggleSwitch && !NativeCore.SetTweak(tag, toggleSwitch.IsOn).IsOk)
		{
			_loading = true;
			toggleSwitch.IsOn = !toggleSwitch.IsOn;
			_loading = false;
		}
	}

	private async void OnRestartClick(object sender, RoutedEventArgs e)
	{
		RestartButton.IsEnabled = false;
		RestartButton.Content = Localization.T("正在重启…");
		await Task.Delay(200);
		NativeResult nativeResult = NativeCore.RestartExplorer();
		RestartButton.Content = Localization.T(nativeResult.IsOk ? "已重启" : "没能重启，请手动开一次资源管理器");
		await Task.Delay(1600);
		RestartButton.Content = Localization.T("重启资源管理器");
		RestartButton.IsEnabled = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/TogglesView.xaml");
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
			RowsPanel = target.As<StackPanel>();
			break;
		case 4:
			RestartButton = target.As<Button>();
			RestartButton.Click += OnRestartClick;
			break;
		case 5:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 6:
			TitleText = target.As<TextBlock>();
			break;
		case 7:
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
