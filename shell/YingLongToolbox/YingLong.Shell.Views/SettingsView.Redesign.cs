using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI;
using WinRT.Interop;
using YingLong.Shell.Backdrops;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

public sealed partial class SettingsView
{
	private enum RsPage
	{
		WindowTheme,
		Typography,
		Navigation,
		Startup,
		About
	}

	private sealed class RsNavEntry
	{
		public RsPage Page { get; init; }

		public Button Button { get; init; } = null!;

		public Border Background { get; init; } = null!;

		public Border Indicator { get; init; } = null!;

		public TextBlock Label { get; init; } = null!;

		public FontIcon Icon { get; init; } = null!;
	}

	private bool _rsBuilt;

	private RsPage _rsPage = RsPage.WindowTheme;

	private readonly List<RsNavEntry> _rsNavEntries = new List<RsNavEntry>();

	private readonly List<(TextBlock Block, string Key)> _rsLocalized = new List<(TextBlock, string)>();

	private readonly Dictionary<string, Border> _rsThemeTiles = new Dictionary<string, Border>();

	private readonly Dictionary<string, Border> _rsMaterialTiles = new Dictionary<string, Border>();

	private readonly Dictionary<string, Border> _rsWeightTiles = new Dictionary<string, Border>();

	private readonly Dictionary<string, Border> _rsPlacementTiles = new Dictionary<string, Border>();

	private readonly Dictionary<string, Border> _rsSizeTiles = new Dictionary<string, Border>();

	private readonly Dictionary<string, Border> _rsLanguageTiles = new Dictionary<string, Border>();

	private readonly Dictionary<string, Border> _rsStartTiles = new Dictionary<string, Border>();

	private readonly Dictionary<string, TextBlock> _rsChecks = new Dictionary<string, TextBlock>();

	private Grid? _rsRoot;

	private StackPanel? _rsNavStack;

	private ScrollViewer? _rsScroll;

	private StackPanel? _rsContent;

	private TextBlock? _rsStatus;

	private TextBlock? _rsAboutVersion;

	private Border? _rsTintPanel;

	private ToggleButton? _rsTintToggle;

	private ColorPicker? _rsTintPicker;

	private Border? _rsTintDot;

	private TextBlock? _rsTintHex;

	private Slider? _rsTintOpacity;

	private Slider? _rsLuminosity;

	private TextBlock? _rsTintOpacityValue;

	private TextBlock? _rsLumValue;

	private readonly List<Border> _rsTintSwatches = new List<Border>();

	private Border? _rsTrayPanel;

	private ToggleButton? _rsTrayToggle;

	private ColorPicker? _rsTrayPicker;

	private Border? _rsTrayDot;

	private TextBlock? _rsTrayHex;

	private TextBlock? _rsTrayHint;

	private readonly List<Border> _rsTraySwatches = new List<Border>();

	private Border? _rsFontColorPanel;

	private ToggleButton? _rsFontToggle;

	private ColorPicker? _rsFontPicker;

	private Border? _rsFontDot;

	private TextBlock? _rsFontHex;

	private readonly List<Border> _rsFontSwatches = new List<Border>();

	private ComboBox? _rsFontCombo;

	private readonly List<string> _rsFontKeys = new List<string>();

	private Slider? _rsWindowScale;

	private TextBlock? _rsWindowScaleValue;

	private Slider? _rsNavCustom;

	private TextBlock? _rsNavCustomValue;

	private Border? _rsNavCustomRow;

	private ToggleButton? _rsAutoStartToggle;

	private Border? _rsStartModePanel;

	private ToggleButton? _rsRestoreToggle;

	private TextBlock? _rsProtectionStatus;

	private ToggleButton? _rsMaintToggle;

	private Border? _rsMaintPanel;

	private ComboBox? _rsMaintInterval;

	private CheckBox? _rsDnsCheck;

	private CheckBox? _rsIconCheck;

	private TextBlock? _rsMaintLast;

	private Button? _rsMaintRunButton;

	private readonly DispatcherQueueTimer?[] _rsTimers = new DispatcherQueueTimer?[3];

	private readonly string?[] _rsPendingHex = new string?[3];

	private bool _rsSync;

	private static readonly string[] RsTintSwatchHexes = new string[12] { "#1B1B1F", "#FFFFFF", "#5C5C5C", "#8A8A8A", "#0078D4", "#00A2FF", "#0099BC", "#00B294", "#4CD964", "#FFD60A", "#FF8C00", "#E81123" };

	private static readonly string[] RsTraySwatchHexes = new string[12] { "#1B1B1F", "#FFFFFF", "#5C5C5C", "#8A8A8A", "#0078D4", "#00A2FF", "#0099BC", "#00B294", "#4CD964", "#FFD60A", "#FF8C00", "#E81123" };

	private static readonly string[] RsFontSwatchHexes = new string[10] { "#FFFFFF", "#111111", "#D0D0D0", "#8A8A8A", "#D9B26C", "#8AB4F8", "#7FD1AE", "#F2C94C", "#F2A7A7", "#FF8C00" };

	private static readonly FontFamily RsIconFont = new FontFamily("Segoe Fluent Icons,Segoe MDL2 Assets");

	private bool RsDark => ActualTheme == ElementTheme.Dark;

	private Brush RsGoldBrush()
	{
		return new SolidColorBrush(ThemeService.AccentColor(!RsDark));
	}

	private Brush RsTextBrush()
	{
		return new SolidColorBrush(RsDark ? Color.FromArgb(255, 238, 238, 238) : Color.FromArgb(255, 28, 28, 28));
	}

	private Brush RsMutedBrush()
	{
		return new SolidColorBrush(RsDark ? Color.FromArgb(160, 255, 255, 255) : Color.FromArgb(165, 30, 30, 30));
	}

	private Brush RsCardBrush()
	{
		return new SolidColorBrush(RsDark ? Color.FromArgb(130, 32, 33, 36) : Color.FromArgb(220, 255, 255, 255));
	}

	private Brush RsInnerCardBrush()
	{
		return new SolidColorBrush(RsDark ? Color.FromArgb(150, 38, 40, 46) : Color.FromArgb(160, 255, 255, 255));
	}

	private Brush RsBorderBrush()
	{
		return new SolidColorBrush(RsDark ? Color.FromArgb(26, 255, 255, 255) : Color.FromArgb(24, 0, 0, 0));
	}

	private Brush RsTransparent()
	{
		return new SolidColorBrush(Microsoft.UI.Colors.Transparent);
	}

	private TextBlock RsLabel(string key, double size = 13.0, double opacity = 1.0, bool semibold = false, bool wrap = false)
	{
		TextBlock block = new TextBlock
		{
			Text = Localization.T(key),
			FontSize = size,
			Opacity = opacity,
			FontWeight = (semibold ? FontWeights.SemiBold : FontWeights.Normal),
			TextWrapping = (wrap ? TextWrapping.Wrap : TextWrapping.NoWrap),
			VerticalAlignment = VerticalAlignment.Center
		};
		_rsLocalized.Add((block, key));
		return block;
	}

	private static Border RsSeparator()
	{
		return new Border
		{
			Height = 1.0,
			Background = new SolidColorBrush(Color.FromArgb(22, 128, 128, 128)),
			Margin = new Thickness(0.0, 0.0, 0.0, 0.0)
		};
	}

	private void SetStatus(string text)
	{
		if (StatusText != null)
		{
			StatusText.Text = text;
		}
		if (_rsStatus != null)
		{
			_rsStatus.Text = text;
		}
	}

	private void BuildRedesignedSettings()
	{
		if (_rsBuilt)
		{
			return;
		}
		_rsBuilt = true;
		if (Environment.GetEnvironmentVariable("YL_OLD_SETTINGS_UI") != "1")
		{
			BuildFinalSettings();
			return;
		}
		Grid root = new Grid
		{
			Margin = new Thickness(20.0, 2.0, 20.0, 6.0),
			RowSpacing = 10.0
		};
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });
		Grid header = new Grid
		{
			ColumnSpacing = 12.0
		};
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		StackPanel titleStack = new StackPanel { Spacing = 2.0 };
		titleStack.Children.Add(new TextBlock
		{
			Text = Localization.T("设置"),
			FontSize = 26.0,
			FontWeight = FontWeights.SemiBold
		});
		titleStack.Children.Add(RsLabel("界面、导航、启动与维护都在这里调整；所有更改立即生效并保存。", 12.0, 0.56));
		Grid.SetColumn(titleStack, 0);
		header.Children.Add(titleStack);
		_rsStatus = new TextBlock
		{
			Text = Localization.T("所有更改会立即保存"),
			FontSize = 11.5,
			Opacity = 0.46,
			VerticalAlignment = VerticalAlignment.Bottom,
			HorizontalAlignment = HorizontalAlignment.Right,
			TextAlignment = TextAlignment.Right
		};
		Grid.SetColumn(_rsStatus, 1);
		header.Children.Add(_rsStatus);
		Grid.SetRow(header, 0);
		root.Children.Add(header);

		Grid shell = new Grid
		{
			ColumnSpacing = 14.0
		};
		shell.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(226.0) });
		shell.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		Border navCard = new Border
		{
			Background = RsCardBrush(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(10.0)
		};
		Grid navGrid = new Grid
		{
			RowSpacing = 8.0
		};
		navGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });
		navGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		_rsNavStack = new StackPanel { Spacing = 4.0 };
		AddRsNav(RsPage.WindowTheme, "\ue790", "窗口与主题");
		AddRsNav(RsPage.Typography, "\ue8d2", "文字与比例");
		AddRsNav(RsPage.Navigation, "\ue8fd", "导航与排序");
		AddRsNav(RsPage.Startup, "\ue7b8", "启动与维护");
		AddRsNav(RsPage.About, "\ue946", "关于");
		Grid.SetRow(_rsNavStack, 0);
		navGrid.Children.Add(_rsNavStack);
		Border footerHint = new Border
		{
			Background = RsInnerCardBrush(),
			CornerRadius = new CornerRadius(7.0),
			Padding = new Thickness(10.0, 9.0, 10.0, 9.0)
		};
		StackPanel footerStack = new StackPanel { Spacing = 4.0 };
		footerStack.Children.Add(RsLabel("直接拖动排序", 12.0, 0.92, semibold: true));
		footerStack.Children.Add(RsLabel("在导航栏和分组页签上按住拖动即可调整顺序。设置入口固定在右侧或底部，不参与排序；托盘菜单不参与排序。", 11.0, 0.58, wrap: true));
		footerHint.Child = footerStack;
		Grid.SetRow(footerHint, 1);
		navGrid.Children.Add(footerHint);
		navCard.Child = navGrid;
		Grid.SetColumn(navCard, 0);
		shell.Children.Add(navCard);

		Border contentCard = new Border
		{
			Background = RsCardBrush(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(10.0)
		};
		_rsContent = new StackPanel
		{
			Padding = new Thickness(26.0, 22.0, 26.0, 26.0),
			Spacing = 0.0
		};
		_rsScroll = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			HorizontalScrollMode = ScrollMode.Disabled,
			Content = _rsContent
		};
		contentCard.Child = _rsScroll;
		_rsScroll.Loaded += delegate
		{
			_rsScroll?.ChangeView(null, 0.0, null, true);
		};
		Grid.SetColumn(contentCard, 1);
		shell.Children.Add(contentCard);
		Grid.SetRow(shell, 1);
		root.Children.Add(shell);
		_rsRoot = root;
		Content = root;
		ActualThemeChanged += delegate
		{
			if (_rsBuilt)
			{
				UpdateRsNavVisuals();
				ShowRsPage();
			}
		};
		UpdateRsNavVisuals();
		ShowRsPage();
	}

	private void AddRsNav(RsPage page, string glyph, string titleKey)
	{
		if (_rsNavStack == null)
		{
			return;
		}
		Grid content = new Grid
		{
			ColumnSpacing = 10.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3.0) });
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		Border indicator = new Border
		{
			Width = 3.0,
			Height = 18.0,
			CornerRadius = new CornerRadius(1.5),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center,
			Visibility = Visibility.Collapsed
		};
		Grid.SetColumn(indicator, 0);
		content.Children.Add(indicator);
		FontIcon icon = new FontIcon
		{
			Glyph = glyph,
			FontFamily = RsIconFont,
			FontSize = 16.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(icon, 1);
		content.Children.Add(icon);
		TextBlock label = RsLabel(titleKey, 13.5, 0.92);
		label.HorizontalAlignment = HorizontalAlignment.Left;
		Grid.SetColumn(label, 2);
		content.Children.Add(label);
		Border background = new Border
		{
			CornerRadius = new CornerRadius(6.0),
			Child = content,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		Button button = new Button
		{
			Content = background,
			Height = 42.0,
			Padding = new Thickness(8.0, 0.0, 8.0, 0.0),
			Background = RsTransparent(),
			BorderThickness = new Thickness(0.0),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			HorizontalContentAlignment = HorizontalAlignment.Stretch,
			VerticalContentAlignment = VerticalAlignment.Stretch,
			CornerRadius = new CornerRadius(6.0)
		};
		button.Resources["ButtonBackground"] = RsTransparent();
		button.Resources["ButtonBackgroundPointerOver"] = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));
		button.Resources["ButtonBackgroundPressed"] = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255));
		button.Resources["ButtonBorderBrush"] = RsTransparent();
		button.Resources["ButtonBorderBrushPointerOver"] = RsTransparent();
		button.Resources["ButtonBorderBrushPressed"] = RsTransparent();
		RsPage pageCopy = page;
		button.Click += delegate
		{
			if (_rsPage == pageCopy && _rsPage == RsPage.WindowTheme && _rsBuilt)
			{
				return;
			}
			_rsPage = pageCopy;
			UpdateRsNavVisuals();
			ShowRsPage();
		};
		_rsNavEntries.Add(new RsNavEntry
		{
			Page = page,
			Button = button,
			Background = background,
			Indicator = indicator,
			Label = label,
			Icon = icon
		});
		_rsNavStack.Children.Add(button);
	}

	private void UpdateRsNavVisuals()
	{
		Brush gold = RsGoldBrush();
		Brush text = RsTextBrush();
		Brush selectedBg = new SolidColorBrush(RsDark ? Color.FromArgb(40, 228, 190, 123) : Color.FromArgb(28, 166, 124, 58));
		foreach (RsNavEntry entry in _rsNavEntries)
		{
			bool selected = entry.Page == _rsPage;
			entry.Background.Background = (selected ? selectedBg : RsTransparent());
			entry.Indicator.Background = gold;
			entry.Indicator.Visibility = (selected ? Visibility.Visible : Visibility.Collapsed);
			entry.Label.Foreground = (selected ? gold : text);
			entry.Label.FontWeight = (selected ? FontWeights.SemiBold : FontWeights.Normal);
			entry.Label.Tag = (selected ? "yl-accent" : null);
			entry.Icon.Foreground = (selected ? gold : text);
			entry.Icon.Tag = (selected ? "yl-accent" : null);
		}
	}

	private void ShowRsPage()
	{
		if (_rsContent == null)
		{
			return;
		}
		_rsContent.Children.Clear();
		_rsThemeTiles.Clear();
		_rsMaterialTiles.Clear();
		_rsWeightTiles.Clear();
		_rsPlacementTiles.Clear();
		_rsSizeTiles.Clear();
		_rsLanguageTiles.Clear();
		_rsStartTiles.Clear();
		_rsChecks.Clear();
		_rsTintSwatches.Clear();
		_rsTraySwatches.Clear();
		_rsFontSwatches.Clear();
		_rsNavCustomRow = null;
		_rsNavCustom = null;
		_rsNavCustomValue = null;
		_rsTintPanel = null;
		_rsTrayPanel = null;
		_rsFontColorPanel = null;
		_rsStartModePanel = null;
		_rsMaintPanel = null;
		_rsProtectionStatus = null;
		_rsMaintLast = null;
		_rsAboutVersion = null;
		switch (_rsPage)
		{
		case RsPage.WindowTheme:
			BuildRsWindowThemePage();
			break;
		case RsPage.Typography:
			BuildRsTypographyPage();
			break;
		case RsPage.Navigation:
			BuildRsNavigationPage();
			break;
		case RsPage.Startup:
			BuildRsStartupPage();
			break;
		case RsPage.About:
			BuildRsAboutPage();
			break;
		}
		_rsScroll?.ChangeView(null, 0.0, null, true);
	}

	private void AddRsPageHeading(string titleKey, string descKey)
	{
		if (_rsContent == null)
		{
			return;
		}
		StackPanel heading = new StackPanel { Spacing = 4.0, Margin = new Thickness(0.0, 0.0, 0.0, 6.0) };
		TextBlock title = RsLabel(titleKey, 21.0, 1.0, semibold: true);
		heading.Children.Add(title);
		heading.Children.Add(RsLabel(descKey, 12.5, 0.58, wrap: true));
		_rsContent.Children.Add(heading);
	}

	private void AddRsSection(string titleKey, string descKey, FrameworkElement content, bool addSeparator = true)
	{
		if (_rsContent == null)
		{
			return;
		}
		Grid row = new Grid
		{
			ColumnSpacing = 22.0,
			Padding = new Thickness(0.0, 16.0, 0.0, 16.0)
		};
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170.0) });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		StackPanel left = new StackPanel { Spacing = 4.0 };
		TextBlock title = RsLabel(titleKey, 14.0, 0.96, semibold: true);
		title.VerticalAlignment = VerticalAlignment.Top;
		left.Children.Add(title);
		if (!string.IsNullOrEmpty(descKey))
		{
			TextBlock desc = RsLabel(descKey, 11.5, 0.52, wrap: true);
			desc.VerticalAlignment = VerticalAlignment.Top;
			desc.LineHeight = 17.0;
			left.Children.Add(desc);
		}
		Grid.SetColumn(left, 0);
		row.Children.Add(left);
		content.VerticalAlignment = VerticalAlignment.Top;
		Grid.SetColumn(content, 1);
		row.Children.Add(content);
		_rsContent.Children.Add(row);
		if (addSeparator)
		{
			_rsContent.Children.Add(RsSeparator());
		}
	}

	private static Border CreateRsOptionTile(string key, string labelKey, string? subtitle, Action onClick)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		StackPanel textStack = new StackPanel
		{
			Spacing = 1.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock label = new TextBlock
		{
			Text = Localization.T(labelKey),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		textStack.Children.Add(label);
		if (!string.IsNullOrEmpty(subtitle))
		{
			textStack.Children.Add(new TextBlock
			{
				Text = subtitle,
				FontSize = 10.5,
				Opacity = 0.5,
				VerticalAlignment = VerticalAlignment.Center
			});
		}
		Grid.SetColumn(textStack, 0);
		grid.Children.Add(textStack);
		TextBlock check = new TextBlock
		{
			Text = "✓",
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center,
			Visibility = Visibility.Collapsed
		};
		Grid.SetColumn(check, 1);
		grid.Children.Add(check);
		Border tile = new Border
		{
			Tag = key,
			CornerRadius = new CornerRadius(7.0),
			Padding = new Thickness(12.0, 8.0, 10.0, 8.0),
			MinHeight = 46.0,
			Child = grid,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		tile.Tapped += delegate
		{
			onClick();
		};
		return tile;
	}

	private Border RegisterRsOptionTile(Dictionary<string, Border> dict, Border tile, string key)
	{
		tile.Tag = key;
		dict[key] = tile;
		if (tile.Child is Grid grid && grid.Children.Count > 1 && grid.Children[1] is TextBlock check)
		{
			_rsChecks[key] = check;
		}
		return tile;
	}

	private void StyleRsOptionDictionary(Dictionary<string, Border> dict, string? selectedKey)
	{
		Brush gold = RsGoldBrush();
		Brush border = RsBorderBrush();
		Brush card = RsCardBrush();
		Brush selectedBg = new SolidColorBrush(RsDark ? Color.FromArgb(38, 228, 190, 123) : Color.FromArgb(28, 166, 124, 58));
		foreach (KeyValuePair<string, Border> pair in dict)
		{
			bool selected = string.Equals(pair.Key, selectedKey, StringComparison.OrdinalIgnoreCase);
			pair.Value.BorderBrush = (selected ? gold : border);
			pair.Value.BorderThickness = new Thickness(selected ? 1.5 : 1.0);
			pair.Value.Background = (selected ? selectedBg : card);
			if (_rsChecks.TryGetValue(pair.Key, out TextBlock? check))
			{
				check.Foreground = gold;
				check.Visibility = (selected ? Visibility.Visible : Visibility.Collapsed);
				check.Tag = (selected ? "yl-accent" : null);
			}
		}
	}

	private static void UpdateRsOptionDictionarySelection(Dictionary<string, Border> dict, Dictionary<string, TextBlock> checks, string key, bool dark)
	{
		Color goldColor = dark ? Color.FromArgb(255, 228, 190, 123) : Color.FromArgb(255, 166, 124, 58);
		SolidColorBrush gold = new SolidColorBrush(goldColor);
		SolidColorBrush border = new SolidColorBrush(dark ? Color.FromArgb(26, 255, 255, 255) : Color.FromArgb(24, 0, 0, 0));
		SolidColorBrush card = new SolidColorBrush(dark ? Color.FromArgb(130, 32, 33, 36) : Color.FromArgb(220, 255, 255, 255));
		SolidColorBrush selectedBg = new SolidColorBrush(dark ? Color.FromArgb(38, 228, 190, 123) : Color.FromArgb(28, 166, 124, 58));
		foreach (KeyValuePair<string, Border> pair in dict)
		{
			bool selected = string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase);
			pair.Value.BorderBrush = (selected ? gold : border);
			pair.Value.BorderThickness = new Thickness(selected ? 1.5 : 1.0);
			pair.Value.Background = (selected ? selectedBg : card);
			if (checks.TryGetValue(pair.Key, out TextBlock? check))
			{
				check.Foreground = gold;
				check.Visibility = (selected ? Visibility.Visible : Visibility.Collapsed);
				check.Tag = (selected ? "yl-accent" : null);
			}
		}
	}

	private static ToggleButton CreateRsSwitch(string name)
	{
		Border track = new Border
		{
			Width = 36.0,
			Height = 20.0,
			CornerRadius = new CornerRadius(10.0)
		};
		Border knob = new Border
		{
			Width = 14.0,
			Height = 14.0,
			CornerRadius = new CornerRadius(7.0),
			Background = new SolidColorBrush(Color.FromArgb(255, 255, 255, 255)),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(3.0, 0.0, 0.0, 0.0)
		};
		Grid content = new Grid
		{
			Width = 36.0,
			Height = 20.0
		};
		content.Children.Add(track);
		content.Children.Add(knob);
		ToggleButton toggle = new ToggleButton
		{
			Content = content,
			Width = 38.0,
			Height = 24.0,
			MinWidth = 0.0,
			Padding = new Thickness(0.0),
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			BorderThickness = new Thickness(0.0),
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center
		};
		string[] keys = { "ToggleButtonBackground", "ToggleButtonBackgroundPointerOver", "ToggleButtonBackgroundPressed", "ToggleButtonBackgroundChecked", "ToggleButtonBackgroundCheckedPointerOver", "ToggleButtonBackgroundCheckedPressed", "ToggleButtonBorderBrush", "ToggleButtonBorderBrushPointerOver", "ToggleButtonBorderBrushPressed", "ToggleButtonBorderBrushChecked", "ToggleButtonBorderBrushCheckedPointerOver", "ToggleButtonBorderBrushCheckedPressed" };
		foreach (string key in keys)
		{
			toggle.Resources[key] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		}
		toggle.Checked += delegate
		{
			UpdateRsSwitchVisual(toggle);
		};
		toggle.Unchecked += delegate
		{
			UpdateRsSwitchVisual(toggle);
		};
		AutomationProperties.SetName(toggle, Localization.T(name));
		UpdateRsSwitchVisual(toggle);
		return toggle;
	}

	private static bool IsRsDarkElement(FrameworkElement element)
	{
		return element.ActualTheme == ElementTheme.Dark;
	}

	private static void UpdateRsSwitchVisual(ToggleButton toggle)
	{
		if (toggle.Content is Grid content && content.Children.Count >= 2 && content.Children[0] is Border track && content.Children[1] is Border knob)
		{
			bool on = toggle.IsChecked == true;
			bool dark = IsRsDarkElement(toggle);
			track.Background = new SolidColorBrush(on ? ThemeService.AccentColor(!dark) : (dark ? Color.FromArgb(255, 86, 88, 92) : Color.FromArgb(255, 196, 198, 202)));
			knob.HorizontalAlignment = (on ? HorizontalAlignment.Right : HorizontalAlignment.Left);
			knob.Margin = (on ? new Thickness(0.0, 0.0, 3.0, 0.0) : new Thickness(3.0, 0.0, 0.0, 0.0));
		}
	}

	private void SetRsSwitch(ToggleButton? toggle, bool value)
	{
		if (toggle != null)
		{
			toggle.IsChecked = value;
			UpdateRsSwitchVisual(toggle);
		}
	}

	private static string RsHex(Color color)
	{
		return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
	}

	private static bool RsTryHex(string? text, out Color color)
	{
		color = Color.FromArgb(255, 255, 255, 255);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string value = text.Trim().TrimStart('#');
		if (value.Length != 6 || !int.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int parsed))
		{
			return false;
		}
		color = Color.FromArgb(255, (byte)((parsed >> 16) & 0xFF), (byte)((parsed >> 8) & 0xFF), (byte)(parsed & 0xFF));
		return true;
	}

	private Border CreateRsColorSwatch(string hex, Action<Color> onPick, List<Border> list)
	{
		RsTryHex(hex, out Color color);
		Border swatch = new Border
		{
			Width = 24.0,
			Height = 24.0,
			CornerRadius = new CornerRadius(12.0),
			Background = new SolidColorBrush(color),
			BorderThickness = new Thickness(2.0),
			BorderBrush = new SolidColorBrush(Color.FromArgb(64, 128, 128, 128)),
			Tag = hex
		};
		ToolTipService.SetToolTip(swatch, hex);
		swatch.Tapped += delegate
		{
			onPick(color);
		};
		list.Add(swatch);
		return swatch;
	}

	private void UpdateRsSwatches(List<Border> swatches, Color current)
	{
		string hex = RsHex(current);
		Color gold = ThemeService.AccentColor(!RsDark);
		foreach (Border swatch in swatches)
		{
			bool selected = string.Equals(swatch.Tag?.ToString(), hex, StringComparison.OrdinalIgnoreCase);
			swatch.BorderBrush = new SolidColorBrush(selected ? gold : Color.FromArgb(64, 128, 128, 128));
		}
	}

	private Button CreateRsColorButton(string labelKey, ColorPicker picker, out Border dot, out TextBlock hexText)
	{
		Grid content = new Grid
		{
			ColumnSpacing = 8.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Border previewDot = new Border
		{
			Width = 16.0,
			Height = 16.0,
			CornerRadius = new CornerRadius(8.0),
			BorderThickness = new Thickness(1.0),
			BorderBrush = new SolidColorBrush(Color.FromArgb(80, 128, 128, 128))
		};
		Grid.SetColumn(previewDot, 0);
		content.Children.Add(previewDot);
		TextBlock text = new TextBlock
		{
			Text = "#FFFFFF",
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(text, 1);
		content.Children.Add(text);
		TextBlock chevron = new TextBlock
		{
			Text = "›",
			FontSize = 15.0,
			Opacity = 0.55,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0)
		};
		Grid.SetColumn(chevron, 2);
		content.Children.Add(chevron);
		Button button = new Button
		{
			Content = content,
			Padding = new Thickness(10.0, 5.0, 8.0, 5.0),
			CornerRadius = new CornerRadius(6.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			MinWidth = 120.0,
			Background = RsInnerCardBrush(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0)
		};
		button.Resources["ButtonBackgroundPointerOver"] = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255));
		button.Resources["ButtonBackgroundPressed"] = new SolidColorBrush(Color.FromArgb(34, 255, 255, 255));
		Flyout flyout = new Flyout
		{
			Content = new ScrollViewer
			{
				MaxHeight = 330.0,
				Content = picker
			}
		};
		button.Flyout = flyout;
		AutomationProperties.SetName(button, Localization.T(labelKey));
		dot = previewDot;
		hexText = text;
		return button;
	}

	private static void UpdateRsColorPreview(Border? dot, TextBlock? text, Color color)
	{
		if (dot != null)
		{
			dot.Background = new SolidColorBrush(color);
		}
		if (text != null)
		{
			text.Text = RsHex(color);
		}
	}

	private static TextBlock RsValueText(string text)
	{
		return new TextBlock
		{
			Text = text,
			FontSize = 12.5,
			MinWidth = 44.0,
			TextAlignment = TextAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center
		};
	}

	private static Grid RsSliderRow(string labelKey, Slider slider, TextBlock value)
	{
		Grid row = new Grid
		{
			ColumnSpacing = 8.0
		};
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(92.0) });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock label = new TextBlock
		{
			Text = Localization.T(labelKey),
			FontSize = 12.0,
			Opacity = 0.78,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(label, 0);
		row.Children.Add(label);
		slider.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(slider, 1);
		row.Children.Add(slider);
		Grid.SetColumn(value, 2);
		row.Children.Add(value);
		return row;
	}

	private void BuildRsWindowThemePage()
	{
		AddRsPageHeading("窗口与主题", "先选明暗和材质，再决定窗口着色与托盘图标颜色。所有改动立即保存。");

		StackPanel themeStack = new StackPanel();
		Grid themeRow = new Grid { ColumnSpacing = 10.0 };
		themeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		for (int i = 0; i < 3; i++)
		{
			themeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		}
		(string Key, string Label)[] themes = new (string, string)[3] { ("light", "浅色"), ("dark", "深色"), ("system", "跟随系统") };
		for (int j = 0; j < themes.Length; j++)
		{
			string key = themes[j].Key;
			Border tile = CreateRsOptionTile(key, themes[j].Label, null, delegate
			{
				SettingsService.SetTheme(key);
				Host?.ApplyAppearance();
				UpdateRsOptionDictionarySelection(_rsThemeTiles, _rsChecks, key, RsDark);
				SetStatus("外观主题：" + Localization.T(themes[j].Label) + "，已保存");
			});
			themeRow.Children.Add(tile);
			Grid.SetColumn(tile, j);
			RegisterRsOptionTile(_rsThemeTiles, tile, key);
		}
		themeStack.Children.Add(themeRow);
		AddRsSection("外观主题", "决定界面文字、控件和窗口底色的明暗。", themeStack);
		StyleRsOptionDictionary(_rsThemeTiles, SettingsService.Current.Theme);

		Grid materialGrid = new Grid { ColumnSpacing = 10.0, RowSpacing = 10.0 };
		materialGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		materialGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		materialGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		materialGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		(string Key, string Label, string Sub)[] mats = new (string, string, string)[4]
		{
			("mica", "云母", "Mica"),
			("mica-alt", "云母 Alt", "Mica Alt"),
			("acrylic", "亚克力", "Acrylic"),
			("acrylic-thin", "细亚克力", "Acrylic Thin")
		};
		for (int k = 0; k < mats.Length; k++)
		{
			string key = mats[k].Key;
			Border tile = CreateRsOptionTile(key, mats[k].Label, mats[k].Sub, delegate
			{
				SettingsService.SetMaterial(key);
				Host?.ApplyMaterial(key);
				UpdateRsOptionDictionarySelection(_rsMaterialTiles, _rsChecks, key, RsDark);
				SetStatus("窗口材质：" + Localization.T(mats[k].Label) + "，已保存");
			});
			Grid.SetRow(tile, k / 2);
			Grid.SetColumn(tile, k % 2);
			materialGrid.Children.Add(tile);
			RegisterRsOptionTile(_rsMaterialTiles, tile, key);
		}
		AddRsSection("窗口材质", "材质越轻薄，透出的桌面背景越多。", materialGrid);
		StyleRsOptionDictionary(_rsMaterialTiles, SettingsService.Current.Material);

		Grid tintGrid = new Grid { ColumnSpacing = 18.0 };
		tintGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		tintGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		Border tintColumn = BuildRsTintColumn();
		Grid.SetColumn(tintColumn, 0);
		tintGrid.Children.Add(tintColumn);
		Border trayColumn = BuildRsTrayColumn();
		Grid.SetColumn(trayColumn, 1);
		tintGrid.Children.Add(trayColumn);
		AddRsSection("着色与亮度", "左边管窗口底色，右边管托盘图标，互不影响。", tintGrid);

		AddRsSection("预览提示", "更改着色或托盘图标后，窗口和托盘图标会立即刷新；如果窗口材质过暗，可到“文字与比例”里自定义字体颜色。", new Border(), addSeparator: false);
	}

	private Border BuildRsTintColumn()
	{
		AppSettings settings = SettingsService.Current;
		Border card = new Border
		{
			Background = RsInnerCardBrush(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(14.0)
		};
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		Grid header = new Grid();
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock title = RsLabel("窗口着色", 13.0, 0.96, semibold: true);
		Grid.SetColumn(title, 0);
		header.Children.Add(title);
		ToggleButton toggle = CreateRsSwitch("自定义窗口着色");
		Grid.SetColumn(toggle, 1);
		header.Children.Add(toggle);
		stack.Children.Add(header);
		StackPanel swatchRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7.0 };
		foreach (string hex in RsTintSwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				if (_rsSync)
				{
					return;
				}
				_rsSync = true;
				SetRsSwitch(_rsTintToggle, true);
				if (_rsTintPicker != null)
				{
					_rsTintPicker.Color = color;
				}
				_rsSync = false;
				UpdateRsColorPreview(_rsTintDot, _rsTintHex, color);
				UpdateRsSwatches(_rsTintSwatches, color);
				SetRsTintEnabled(true);
				SaveRsTint(color, SettingsService.Current.TintOpacity, SettingsService.Current.LuminosityOpacity, true);
			}, _rsTintSwatches);
			swatchRow.Children.Add(swatch);
		}
		stack.Children.Add(swatchRow);
		ColorPicker picker = new ColorPicker
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			Width = 300.0,
			Height = 280.0,
			IsAlphaEnabled = false
		};
		Button colorButton = CreateRsColorButton("自定义颜色", picker, out Border dot, out TextBlock hexText);
		stack.Children.Add(colorButton);
		Slider tintSlider = new Slider { Minimum = 0.0, Maximum = 100.0, StepFrequency = 1.0, IsThumbToolTipEnabled = false };
		TextBlock tintValue = RsValueText("0%");
		stack.Children.Add(RsSliderRow("着色不透明度", tintSlider, tintValue));
		Slider lumSlider = new Slider { Minimum = 0.0, Maximum = 100.0, StepFrequency = 1.0, IsThumbToolTipEnabled = false };
		TextBlock lumValue = RsValueText("0%");
		stack.Children.Add(RsSliderRow("亮度不透明度", lumSlider, lumValue));
		stack.Children.Add(RsLabel("色板只改色调；两条滑杆分别控制着色层与亮度层的浓淡。", 11.0, 0.5, wrap: true));
		card.Child = stack;
		_rsTintPanel = card;
		_rsTintToggle = toggle;
		_rsTintPicker = picker;
		_rsTintDot = dot;
		_rsTintHex = hexText;
		_rsTintOpacity = tintSlider;
		_rsLuminosity = lumSlider;
		_rsTintOpacityValue = tintValue;
		_rsLumValue = lumValue;

		Color saved = BackdropSettings.ParseColor(settings.TintColor, BackdropSettings.DefaultTintColor);
		_rsSync = true;
		toggle.IsChecked = settings.UseCustomTint;
		UpdateRsSwitchVisual(toggle);
		picker.Color = saved;
		tintSlider.Value = settings.TintOpacity * 100.0;
		lumSlider.Value = settings.LuminosityOpacity * 100.0;
		tintValue.Text = $"{(int)Math.Round(settings.TintOpacity * 100.0)}%";
		lumValue.Text = $"{(int)Math.Round(settings.LuminosityOpacity * 100.0)}%";
		UpdateRsColorPreview(dot, hexText, saved);
		UpdateRsSwatches(_rsTintSwatches, saved);
		_rsSync = false;
		SetRsTintEnabled(settings.UseCustomTint);

		toggle.Checked += delegate
		{
			if (!_rsSync)
			{
				SetRsTintEnabled(true);
				Color current = picker.Color;
				SaveRsTint(current, SettingsService.Current.TintOpacity, SettingsService.Current.LuminosityOpacity, true);
			}
		};
		toggle.Unchecked += delegate
		{
			if (!_rsSync)
			{
				SetRsTintEnabled(false);
				Color current = picker.Color;
				SaveRsTint(current, SettingsService.Current.TintOpacity, SettingsService.Current.LuminosityOpacity, false);
			}
		};
		picker.ColorChanged += delegate(ColorPicker _, ColorChangedEventArgs args)
		{
			if (!_rsSync)
			{
				UpdateRsColorPreview(dot, hexText, args.NewColor);
				UpdateRsSwatches(_rsTintSwatches, args.NewColor);
				if (toggle.IsChecked == true)
				{
					QueueRsTintSave(args.NewColor);
				}
			}
		};
		tintSlider.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			tintValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!_rsSync)
			{
				SaveRsTint(picker.Color, args.NewValue / 100.0, SettingsService.Current.LuminosityOpacity, toggle.IsChecked == true);
			}
		};
		lumSlider.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			lumValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!_rsSync)
			{
				SaveRsTint(picker.Color, SettingsService.Current.TintOpacity, args.NewValue / 100.0, toggle.IsChecked == true);
			}
		};
		return card;
	}

	private void SetRsTintEnabled(bool enabled)
	{
		if (_rsTintPanel != null)
		{
			_rsTintPanel.Opacity = (enabled ? 1.0 : 0.48);
		}
	}

	private void QueueRsTintSave(Color color)
	{
		_rsPendingHex[0] = RsHex(color);
		if (_rsTimers[0] == null)
		{
			DispatcherQueueTimer timer = DispatcherQueue.CreateTimer();
			timer.Interval = TimeSpan.FromMilliseconds(160L);
			timer.IsRepeating = false;
			timer.Tick += delegate
			{
				string? hex = _rsPendingHex[0];
				if (!string.IsNullOrEmpty(hex) && RsTryHex(hex, out Color color2))
				{
					SaveRsTint(color2, SettingsService.Current.TintOpacity, SettingsService.Current.LuminosityOpacity, true);
				}
			};
			_rsTimers[0] = timer;
		}
		_rsTimers[0]!.Stop();
		_rsTimers[0]!.Start();
	}

	private void SaveRsTint(Color color, double tintOpacity, double luminosityOpacity, bool useCustomTint)
	{
		SettingsService.SetTint(useCustomTint, RsHex(color), tintOpacity, luminosityOpacity);
		Host?.UpdateTint();
		SetStatus("窗口着色 " + RsHex(color) + " · " + (int)Math.Round(tintOpacity * 100.0) + "% / " + (int)Math.Round(luminosityOpacity * 100.0) + "%，已保存");
	}

	private Border BuildRsTrayColumn()
	{
		AppSettings settings = SettingsService.Current;
		Border card = new Border
		{
			Background = RsInnerCardBrush(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(14.0)
		};
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		Grid header = new Grid();
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock title = RsLabel("托盘图标颜色", 13.0, 0.96, semibold: true);
		Grid.SetColumn(title, 0);
		header.Children.Add(title);
		ToggleButton toggle = CreateRsSwitch("自定义托盘图标颜色");
		Grid.SetColumn(toggle, 1);
		header.Children.Add(toggle);
		stack.Children.Add(header);
		StackPanel swatchRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7.0 };
		foreach (string hex in RsTraySwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				if (_rsSync)
				{
					return;
				}
				_rsSync = true;
				SetRsSwitch(_rsTrayToggle, true);
				if (_rsTrayPicker != null)
				{
					_rsTrayPicker.Color = color;
				}
				_rsSync = false;
				UpdateRsColorPreview(_rsTrayDot, _rsTrayHex, color);
				UpdateRsSwatches(_rsTraySwatches, color);
				SetRsTrayEnabled(true);
				SaveRsTrayColor(color);
			}, _rsTraySwatches);
			swatchRow.Children.Add(swatch);
		}
		stack.Children.Add(swatchRow);
		ColorPicker picker = new ColorPicker
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			Width = 300.0,
			Height = 280.0,
			IsAlphaEnabled = false
		};
		Button colorButton = CreateRsColorButton("自定义颜色", picker, out Border dot, out TextBlock hexText);
		stack.Children.Add(colorButton);
		TextBlock hint = RsLabel("", 11.0, 0.52, wrap: true);
		_rsLocalized.RemoveAll(((TextBlock Block, string Key) item) => ReferenceEquals(item.Block, hint));
		stack.Children.Add(hint);
		stack.Children.Add(RsLabel("托盘图标会跟随任务栏明暗自动选深浅；自定义颜色在深浅任务栏上都按对比度补足亮度。", 11.0, 0.48, wrap: true));
		card.Child = stack;
		_rsTrayPanel = card;
		_rsTrayToggle = toggle;
		_rsTrayPicker = picker;
		_rsTrayDot = dot;
		_rsTrayHex = hexText;
		_rsTrayHint = hint;

		RsTryHex(settings.TrayIconColor, out Color saved);
		_rsSync = true;
		toggle.IsChecked = settings.TrayIconCustomColor;
		UpdateRsSwitchVisual(toggle);
		picker.Color = saved;
		UpdateRsColorPreview(dot, hexText, saved);
		UpdateRsSwatches(_rsTraySwatches, saved);
		UpdateRsTrayHint(saved);
		_rsSync = false;
		SetRsTrayEnabled(settings.TrayIconCustomColor);

		toggle.Checked += delegate
		{
			if (!_rsSync)
			{
				SetRsTrayEnabled(true);
				SaveRsTrayColor(picker.Color);
			}
		};
		toggle.Unchecked += delegate
		{
			if (!_rsSync)
			{
				SetRsTrayEnabled(false);
				SettingsService.SetTrayIconColor(false, RsHex(picker.Color));
				Host?.ApplyTrayIcons();
				SetStatus("托盘图标已改为跟随任务栏明暗");
			}
		};
		picker.ColorChanged += delegate(ColorPicker _, ColorChangedEventArgs args)
		{
			if (!_rsSync)
			{
				UpdateRsColorPreview(dot, hexText, args.NewColor);
				UpdateRsSwatches(_rsTraySwatches, args.NewColor);
				UpdateRsTrayHint(args.NewColor);
				if (toggle.IsChecked == true)
				{
					QueueRsTraySave(args.NewColor);
				}
			}
		};
		return card;
	}

	private void SetRsTrayEnabled(bool enabled)
	{
		if (_rsTrayPanel != null)
		{
			_rsTrayPanel.Opacity = (enabled ? 1.0 : 0.48);
		}
	}

	private void QueueRsTraySave(Color color)
	{
		_rsPendingHex[1] = RsHex(color);
		if (_rsTimers[1] == null)
		{
			DispatcherQueueTimer timer = DispatcherQueue.CreateTimer();
			timer.Interval = TimeSpan.FromMilliseconds(160L);
			timer.IsRepeating = false;
			timer.Tick += delegate
			{
				string? hex = _rsPendingHex[1];
				if (!string.IsNullOrEmpty(hex) && RsTryHex(hex, out Color color2))
				{
					SaveRsTrayColor(color2);
				}
			};
			_rsTimers[1] = timer;
		}
		_rsTimers[1]!.Stop();
		_rsTimers[1]!.Start();
	}

	private void SaveRsTrayColor(Color color)
	{
		string hex = RsHex(color);
		SettingsService.SetTrayIconColor(true, hex);
		Host?.ApplyTrayIcons();
		UpdateRsTrayHint(color);
		SetStatus("托盘图标颜色 " + hex + "，已应用");
	}

	private void UpdateRsTrayHint(Color color)
	{
		if (_rsTrayHint == null)
		{
			return;
		}
		double contrastLight = RsContrast(color, 243, 243, 243);
		double contrastDark = RsContrast(color, 32, 32, 32);
		double min = Math.Min(contrastLight, contrastDark);
		string verdict = ((min >= 4.5) ? "深浅任务栏上都清楚。" : ((min >= 3.0) ? "勉强能看清，浅色任务栏下偏淡。" : "太接近任务栏底色，会自动补亮。"));
		_rsTrayHint.Text = $"对比度：浅色任务栏 {contrastLight:0.0}:1 · 深色任务栏 {contrastDark:0.0}:1。{verdict}";
	}

	private static double RsContrast(Color color, int r, int g, int b)
	{
		double l1 = RsLuminance(color.R, color.G, color.B);
		double l2 = RsLuminance((byte)r, (byte)g, (byte)b);
		return (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
	}

	private static double RsLuminance(byte r, byte g, byte b)
	{
		return 0.2126 * RsChannel(r) + 0.7152 * RsChannel(g) + 0.0722 * RsChannel(b);
		static double RsChannel(byte value)
		{
			double v = (double)(int)value / 255.0;
			return (v <= 0.03928) ? (v / 12.92) : Math.Pow((v + 0.055) / 1.055, 2.4);
		}
	}

	private void BuildRsTypographyPage()
	{
		AddRsPageHeading("文字与比例", "字体、粗细、字体颜色、窗口缩放和界面语言集中在这里。");

		ComboBox combo = new ComboBox
		{
			Width = 280.0,
			HorizontalAlignment = HorizontalAlignment.Left
		};
		_rsFontCombo = combo;
		_rsFontKeys.Clear();
		combo.Items.Add(Localization.T("系统默认（微软雅黑 / Segoe UI）"));
		_rsFontKeys.Add(string.Empty);
		foreach (string key in _fontKeys)
		{
			if (!string.IsNullOrEmpty(key))
			{
				_rsFontKeys.Add(key);
				combo.Items.Add(key);
			}
		}
		int selectedFont = _rsFontKeys.FindIndex((string k) => string.Equals(k, SettingsService.Current.FontFamily, StringComparison.OrdinalIgnoreCase));
		_rsSync = true;
		combo.SelectedIndex = ((selectedFont >= 0) ? selectedFont : 0);
		_rsSync = false;
		combo.SelectionChanged += delegate
		{
			if (!_rsSync && combo.SelectedIndex >= 0 && combo.SelectedIndex < _rsFontKeys.Count)
			{
				string key = _rsFontKeys[combo.SelectedIndex];
				SettingsService.SetTypography(key, SettingsService.Current.FontWeightLevel);
				Host?.ApplyTypography();
				SetStatus((key.Length == 0) ? "界面字体：跟随系统，已保存" : ("界面字体：" + key + "，已保存"));
			}
		};
		AddRsSection("界面字体", "只影响界面文字；图标继续使用各自的内置图标字体。", combo);

		Grid weightRow = new Grid { ColumnSpacing = 10.0 };
		for (int i = 0; i < 3; i++)
		{
			weightRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		}
		(string Key, string Label)[] weights = new (string, string)[3] { ("normal", "常规"), ("medium", "中等"), ("bold", "粗体") };
		for (int j = 0; j < weights.Length; j++)
		{
			string key = weights[j].Key;
			Border tile = CreateRsOptionTile(key, weights[j].Label, null, delegate
			{
				SettingsService.SetTypography(SettingsService.Current.FontFamily, key);
				Host?.ApplyTypography();
				UpdateRsOptionDictionarySelection(_rsWeightTiles, _rsChecks, key, RsDark);
				SetStatus("字体粗细：" + Localization.T(weights[j].Label) + "，已保存");
			});
			Grid.SetColumn(tile, j);
			weightRow.Children.Add(tile);
			RegisterRsOptionTile(_rsWeightTiles, tile, key);
		}
		AddRsSection("字体粗细", "常规最清爽；中等与粗体会同时加粗标题和正文。", weightRow);
		StyleRsOptionDictionary(_rsWeightTiles, SettingsService.Current.FontWeightLevel);

		AddRsSection("字体颜色", "遇到深色材质看不清文字时，可打开自定义颜色；品牌标识、导航图标、强调色和危险色保持原样。", BuildRsFontColorCard());

		Slider scale = new Slider
		{
			Minimum = 80.0,
			Maximum = 130.0,
			StepFrequency = 5.0,
			IsThumbToolTipEnabled = false,
			Width = 300.0
		};
		TextBlock scaleValue = RsValueText("");
		Grid scaleRow = new Grid
		{
			ColumnSpacing = 10.0
		};
		scaleRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		scaleRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		scaleRow.Children.Add(scale);
		Grid.SetColumn(scaleValue, 1);
		scaleRow.Children.Add(scaleValue);
		_rsWindowScale = scale;
		_rsWindowScaleValue = scaleValue;
		_rsSync = true;
		scale.Value = Math.Round(SettingsService.Current.WindowScale * 100.0);
		scaleValue.Text = $"{(int)Math.Round(scale.Value)}%";
		_rsSync = false;
		scale.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			scaleValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!_rsSync)
			{
				SettingsService.SetWindowScale(args.NewValue / 100.0);
				Host?.ApplyWindowScale();
				SetStatus($"窗口尺寸 {(int)Math.Round(args.NewValue)}%，已保存");
			}
		};
		AddRsSection("窗口缩放", "让整个窗口在 80%–130% 之间缩放，适合小屏幕或高分屏。", scaleRow);

		Grid langRow = new Grid { ColumnSpacing = 10.0 };
		for (int i = 0; i < 3; i++)
		{
			langRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		}
		(string Key, string Label)[] langs = new (string, string)[3] { ("zh-Hans", "简体中文"), ("zh-Hant", "繁體中文"), ("en-US", "English") };
		for (int k = 0; k < langs.Length; k++)
		{
			string key = langs[k].Key;
			Border tile = CreateRsOptionTile(key, langs[k].Label, null, delegate
			{
				if (string.Equals(key, SettingsService.Current.Language, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
				SettingsService.SetLanguage(key);
				Host?.ApplyLanguage(Localization.Parse(key));
				SetStatus("界面语言已切换");
			});
			Grid.SetColumn(tile, k);
			langRow.Children.Add(tile);
			RegisterRsOptionTile(_rsLanguageTiles, tile, key);
		}
		AddRsSection("界面语言", "切换后菜单、导航与设置文字会立即更新。", langRow, addSeparator: false);
		StyleRsOptionDictionary(_rsLanguageTiles, SettingsService.Current.Language);
	}

	private Border BuildRsFontColorCard()
	{
		AppSettings settings = SettingsService.Current;
		Border card = new Border
		{
			Background = RsInnerCardBrush(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(14.0)
		};
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		Grid header = new Grid();
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock title = RsLabel("自定义字体颜色", 13.0, 0.96, semibold: true);
		Grid.SetColumn(title, 0);
		header.Children.Add(title);
		ToggleButton toggle = CreateRsSwitch("自定义字体颜色");
		Grid.SetColumn(toggle, 1);
		header.Children.Add(toggle);
		stack.Children.Add(header);
		StackPanel swatchRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7.0 };
		foreach (string hex in RsFontSwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				if (_rsSync)
				{
					return;
				}
				_rsSync = true;
				SetRsSwitch(_rsFontToggle, true);
				if (_rsFontPicker != null)
				{
					_rsFontPicker.Color = color;
				}
				_rsSync = false;
				UpdateRsColorPreview(_rsFontDot, _rsFontHex, color);
				UpdateRsSwatches(_rsFontSwatches, color);
				SetRsFontColorEnabled(true);
				SaveRsFontColor(color);
			}, _rsFontSwatches);
			swatchRow.Children.Add(swatch);
		}
		stack.Children.Add(swatchRow);
		ColorPicker picker = new ColorPicker
		{
			HorizontalAlignment = HorizontalAlignment.Left,
			Width = 300.0,
			Height = 280.0,
			IsAlphaEnabled = false
		};
		Button colorButton = CreateRsColorButton("自定义颜色", picker, out Border dot, out TextBlock hexText);
		stack.Children.Add(colorButton);
		Button reset = new Button
		{
			Content = Localization.T("恢复跟随主题"),
			Padding = new Thickness(10.0, 5.0, 10.0, 5.0),
			CornerRadius = new CornerRadius(6.0),
			Background = RsTransparent(),
			BorderThickness = new Thickness(0.0),
			HorizontalAlignment = HorizontalAlignment.Left
		};
		reset.Resources["ButtonBackground"] = RsTransparent();
		reset.Resources["ButtonBackgroundPointerOver"] = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));
		reset.Resources["ButtonBackgroundPressed"] = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255));
		reset.Resources["ButtonBorderBrush"] = RsTransparent();
		reset.Resources["ButtonBorderBrushPointerOver"] = RsTransparent();
		reset.Resources["ButtonBorderBrushPressed"] = RsTransparent();
		stack.Children.Add(reset);
		card.Child = stack;
		_rsFontColorPanel = card;
		_rsFontToggle = toggle;
		_rsFontPicker = picker;
		_rsFontDot = dot;
		_rsFontHex = hexText;

		Color saved = Color.FromArgb(255, 255, 255, 255);
		if (RsTryHex(settings.FontColor, out Color parsed))
		{
			saved = parsed;
		}
		_rsSync = true;
		toggle.IsChecked = settings.UseCustomFontColor;
		UpdateRsSwitchVisual(toggle);
		picker.Color = saved;
		UpdateRsColorPreview(dot, hexText, saved);
		UpdateRsSwatches(_rsFontSwatches, saved);
		_rsSync = false;
		SetRsFontColorEnabled(settings.UseCustomFontColor);

		toggle.Checked += delegate
		{
			if (_rsSync)
			{
				return;
			}
			SetRsFontColorEnabled(true);
			Color color = picker.Color;
			UpdateRsColorPreview(dot, hexText, color);
			SaveRsFontColor(color);
		};
		toggle.Unchecked += delegate
		{
			if (_rsSync)
			{
				return;
			}
			SetRsFontColorEnabled(false);
			SettingsService.SetFontColor(false, SettingsService.Current.FontColor);
			Host?.ApplyFontColor();
			SetStatus("字体颜色：已恢复跟随明暗主题");
		};
		picker.ColorChanged += delegate(ColorPicker _, ColorChangedEventArgs args)
		{
			if (_rsSync)
			{
				return;
			}
			UpdateRsColorPreview(dot, hexText, args.NewColor);
			UpdateRsSwatches(_rsFontSwatches, args.NewColor);
			if (toggle.IsChecked == true)
			{
				QueueRsFontSave(args.NewColor);
			}
		};
		reset.Click += delegate
		{
			_rsSync = true;
			SetRsSwitch(toggle, false);
			_rsSync = false;
			SetRsFontColorEnabled(false);
			SettingsService.SetFontColor(false, SettingsService.Current.FontColor);
			Host?.ApplyFontColor();
			SetStatus("字体颜色：已恢复跟随明暗主题");
		};
		return card;
	}

	private void SetRsFontColorEnabled(bool enabled)
	{
		if (_rsFontColorPanel != null)
		{
			_rsFontColorPanel.Opacity = (enabled ? 1.0 : 0.55);
		}
	}

	private void QueueRsFontSave(Color color)
	{
		_rsPendingHex[2] = RsHex(color);
		if (_rsTimers[2] == null)
		{
			DispatcherQueueTimer timer = DispatcherQueue.CreateTimer();
			timer.Interval = TimeSpan.FromMilliseconds(160L);
			timer.IsRepeating = false;
			timer.Tick += delegate
			{
				string? hex = _rsPendingHex[2];
				if (!string.IsNullOrEmpty(hex) && RsTryHex(hex, out Color color2))
				{
					SaveRsFontColor(color2);
				}
			};
			_rsTimers[2] = timer;
		}
		_rsTimers[2]!.Stop();
		_rsTimers[2]!.Start();
	}

	private void SaveRsFontColor(Color color)
	{
		string hex = RsHex(color);
		SettingsService.SetFontColor(true, hex);
		Host?.ApplyFontColor();
		SetStatus("字体颜色：" + hex + "，已应用");
	}

	private void BuildRsNavigationPage()
	{
		AddRsPageHeading("导航与排序", "导航栏的布局、尺寸、直接拖动排序都在这里；设置入口固定不动，托盘菜单不参与排序。");

		Grid placementRow = new Grid { ColumnSpacing = 10.0 };
		for (int i = 0; i < 3; i++)
		{
			placementRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		}
		(string Key, string Label)[] placements = new (string, string)[3] { ("left", "左侧竖排"), ("top", "顶部横排"), ("menu", "菜单栏") };
		for (int j = 0; j < placements.Length; j++)
		{
			string key = placements[j].Key;
			Border tile = CreateRsOptionTile(key, placements[j].Label, null, delegate
			{
				SettingsService.SetNavPlacement(key);
				Host?.ApplyNavPlacement();
				UpdateRsOptionDictionarySelection(_rsPlacementTiles, _rsChecks, key, RsDark);
				SetStatus("导航栏：" + Localization.T(placements[j].Label) + "，已保存");
			});
			Grid.SetColumn(tile, j);
			placementRow.Children.Add(tile);
			RegisterRsOptionTile(_rsPlacementTiles, tile, key);
		}
		AddRsSection("布局", "顶部横排把导航放到窗口顶栏下面，更省横向空间；菜单栏更紧凑并透出窗口材质。设置入口始终固定：顶部布局固定在右侧，左侧和菜单栏固定在底部。", placementRow);
		StyleRsOptionDictionary(_rsPlacementTiles, SettingsService.NavPlacement);

		StackPanel sizeStack = new StackPanel { Spacing = 10.0 };
		Grid sizeRow = new Grid { ColumnSpacing = 10.0 };
		for (int i = 0; i < 3; i++)
		{
			sizeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		}
		(string Key, string Label)[] sizes = new (string, string)[3] { ("standard", "标准"), ("large", "加大"), ("custom", "自定义") };
		for (int k = 0; k < sizes.Length; k++)
		{
			string key = sizes[k].Key;
			Border tile = CreateRsOptionTile(key, sizes[k].Label, null, delegate
			{
				SettingsService.SetNavSize(key);
				Host?.ApplyNavSize();
				UpdateRsOptionDictionarySelection(_rsSizeTiles, _rsChecks, key, RsDark);
				if (_rsNavCustomRow != null)
				{
					_rsNavCustomRow.Visibility = ((key == "custom") ? Visibility.Visible : Visibility.Collapsed);
				}
				SetStatus("导航尺寸：" + Localization.T(sizes[k].Label) + "，已保存");
			});
			Grid.SetColumn(tile, k);
			sizeRow.Children.Add(tile);
			RegisterRsOptionTile(_rsSizeTiles, tile, key);
		}
		sizeStack.Children.Add(sizeRow);
		Border customRowBorder = new Border
		{
			Visibility = Visibility.Collapsed,
			Padding = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		Slider customSlider = new Slider
		{
			Minimum = 100.0,
			Maximum = 250.0,
			StepFrequency = 5.0,
			IsThumbToolTipEnabled = false,
			Width = 300.0
		};
		TextBlock customValue = RsValueText("");
		Grid customGrid = new Grid { ColumnSpacing = 10.0 };
		customGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		customGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock customLabel = RsLabel("自定义大小", 12.0, 0.7);
		customLabel.Margin = new Thickness(0.0, 0.0, 4.0, 0.0);
		customGrid.Children.Add(customLabel);
		Grid.SetColumn(customSlider, 0);
		customSlider.Margin = new Thickness(88.0, 0.0, 0.0, 0.0);
		customGrid.Children.Add(customSlider);
		customSlider.HorizontalAlignment = HorizontalAlignment.Stretch;
		customGrid.ColumnDefinitions[0].Width = new GridLength(1.0, GridUnitType.Star);
		Grid.SetColumn(customValue, 1);
		customGrid.Children.Add(customValue);
		customRowBorder.Child = customGrid;
		_rsNavCustomRow = customRowBorder;
		_rsNavCustom = customSlider;
		_rsNavCustomValue = customValue;
		_rsSync = true;
		customSlider.Value = Math.Round(SettingsService.NavCustomScale * 100.0);
		customValue.Text = $"{(int)Math.Round(customSlider.Value)}%";
		_rsSync = false;
		customRowBorder.Visibility = ((SettingsService.NavSize == "custom") ? Visibility.Visible : Visibility.Collapsed);
		customSlider.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			customValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!_rsSync)
			{
				SettingsService.SetNavCustomScale(args.NewValue / 100.0);
				if (SettingsService.NavSize == "custom")
				{
					Host?.ApplyNavSize();
				}
				SetStatus($"导航尺寸：自定义 {(int)Math.Round(args.NewValue)}%，已保存");
			}
		};
		sizeStack.Children.Add(customRowBorder);
		AddRsSection("导航尺寸", "只影响导航栏的尺寸、字号和间距，三种布局通用。", sizeStack);
		StyleRsOptionDictionary(_rsSizeTiles, SettingsService.NavSize);

		Border dragCard = new Border
		{
			Background = RsInnerCardBrush(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(14.0)
		};
		StackPanel dragStack = new StackPanel { Spacing = 8.0 };
		dragStack.Children.Add(RsLabel("按住直接拖动", 13.0, 0.95, semibold: true));
		dragStack.Children.Add(RsLabel("在导航栏里按住任意导航项拖动，半透明浮层会跟着指针移动，暖金插入线表示落点；松手后立即保存，下次启动保持同样顺序。", 12.0, 0.62, wrap: true));
		dragStack.Children.Add(RsLabel("进入“常用与隐私”“上网与电池”“系统维护”“快捷设定”“硬件与重装”等分组页后，顶部页签同样可以按住拖动排序。", 12.0, 0.62, wrap: true));
		dragStack.Children.Add(RsLabel("不能拖动：设置入口、托盘菜单，以及设置页里的其他内容。拖动时按 Esc 或把指针拖出导航区域即可取消。", 11.5, 0.5, wrap: true));
		Button reset = new Button
		{
			Content = Localization.T("恢复默认顺序"),
			Padding = new Thickness(12.0, 6.0, 12.0, 6.0),
			CornerRadius = new CornerRadius(6.0),
			Background = RsTransparent(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		reset.Resources["ButtonBackground"] = RsTransparent();
		reset.Resources["ButtonBackgroundPointerOver"] = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));
		reset.Resources["ButtonBackgroundPressed"] = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255));
		reset.Click += delegate
		{
			SettingsService.ResetCustomOrders();
			Host?.ApplyCustomOrder();
			SetStatus("导航项与分组页签顺序已恢复默认");
		};
		dragStack.Children.Add(reset);
		dragCard.Child = dragStack;
		AddRsSection("自定义排序", "导航项和分组子页签支持直接拖动排序，按住需要移动的那一项拖动即可。", dragCard, addSeparator: false);
	}

	private void BuildRsStartupPage()
	{
		AddRsPageHeading("启动与维护", "开机启动、还原点保护、自动维护与配置备份。");

		StackPanel startStack = new StackPanel { Spacing = 12.0 };
		Grid startHeader = new Grid { ColumnSpacing = 12.0 };
		startHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		startHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		StackPanel startText = new StackPanel { Spacing = 2.0 };
		startText.Children.Add(RsLabel("登录 Windows 后自动启动应龙工具箱", 13.0, 0.92));
		startText.Children.Add(RsLabel("关闭时不会写入启动项；隐藏启动需要托盘操作保持开启。", 11.5, 0.52, wrap: true));
		startHeader.Children.Add(startText);
		ToggleButton autoToggle = CreateRsSwitch("开机自动启动");
		Grid.SetColumn(autoToggle, 1);
		startHeader.Children.Add(autoToggle);
		startStack.Children.Add(startHeader);
		_rsAutoStartToggle = autoToggle;

		Border modePanel = new Border
		{
			Background = RsInnerCardBrush(),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(10.0)
		};
		Grid modeRow = new Grid { ColumnSpacing = 10.0 };
		modeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		modeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		(string Key, string Label, string Sub)[] starts = new (string, string, string)[2]
		{
			("hidden", "隐藏窗口启动", "后台驻留托盘"),
			("visible", "打开主窗口", "启动后直接显示界面")
		};
		for (int i = 0; i < starts.Length; i++)
		{
			string key = starts[i].Key;
			Border tile = CreateRsOptionTile(key, starts[i].Label, starts[i].Sub, delegate
			{
				if (_rsSync)
				{
					return;
				}
				AppSettings current = SettingsService.Current;
				if (!current.AutoStart)
				{
					return;
				}
				bool hidden = key == "hidden";
				if (hidden && !current.TrayEnabled)
				{
					SetStatus("托盘操作已关闭，隐藏启动后就没有入口了，请先打开托盘");
					return;
				}
				if (!AutoStartService.Apply(true, hidden))
				{
					SetStatus("写入开机启动项失败，可能被安全软件拦下了");
					return;
				}
				SettingsService.SetAutoStart(true, hidden);
				UpdateRsOptionDictionarySelection(_rsStartTiles, _rsChecks, key, RsDark);
				SetStatus(hidden ? "启动方式：隐藏窗口启动，已保存" : "启动方式：打开主窗口，已保存");
			});
			Grid.SetColumn(tile, i);
			modeRow.Children.Add(tile);
			RegisterRsOptionTile(_rsStartTiles, tile, key);
		}
		modePanel.Child = modeRow;
		_rsStartModePanel = modePanel;
		startStack.Children.Add(modePanel);
		AddRsSection("开机自动启动", "设置写入当前用户启动项，不需要管理员权限。", startStack);

		bool autoOn = AutoStartService.IsEnabled();
		_rsSync = true;
		autoToggle.IsChecked = autoOn;
		UpdateRsSwitchVisual(autoToggle);
		_rsSync = false;
		modePanel.Opacity = (autoOn ? 1.0 : 0.42);
		StyleRsOptionDictionary(_rsStartTiles, SettingsService.Current.StartHidden ? "hidden" : "visible");
		autoToggle.Checked += delegate
		{
			if (_rsSync)
			{
				return;
			}
			AppSettings current = SettingsService.Current;
			bool hidden = current.StartHidden;
			if (!AutoStartService.Apply(true, hidden))
			{
				_rsSync = true;
				SetRsSwitch(autoToggle, false);
				_rsSync = false;
				SetStatus("开机启动写启动项失败，可能被安全软件拦下了");
				return;
			}
			if (hidden && !current.TrayEnabled)
			{
				hidden = false;
				AutoStartService.Apply(true, false);
				UpdateRsOptionDictionarySelection(_rsStartTiles, _rsChecks, "visible", RsDark);
			}
			SettingsService.SetAutoStart(true, hidden);
			modePanel.Opacity = 1.0;
			SetStatus("开机启动已打开：" + (hidden ? "隐藏窗口启动" : "打开窗口启动"));
		};
		autoToggle.Unchecked += delegate
		{
			if (_rsSync)
			{
				return;
			}
			AppSettings current = SettingsService.Current;
			if (!AutoStartService.Apply(false, current.StartHidden))
			{
				_rsSync = true;
				SetRsSwitch(autoToggle, true);
				_rsSync = false;
				SetStatus("关闭开机启动失败，可能被安全软件拦下了");
				return;
			}
			SettingsService.SetAutoStart(false, current.StartHidden);
			modePanel.Opacity = 0.42;
			SetStatus("开机启动已关闭");
		};

		BuildRsSafetySection();
		BuildRsMaintenanceSection();

		StackPanel backupStack = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0
		};
		Button export = CreateRsTextButton("导出设置…");
		export.Click += async delegate
		{
			await ExportRsSettingsAsync();
		};
		Button import = CreateRsTextButton("导入设置…");
		import.Click += async delegate
		{
			await ImportRsSettingsAsync();
		};
		backupStack.Children.Add(export);
		backupStack.Children.Add(import);
		AddRsSection("配置备份", "把当前主题、字体、导航顺序与启动设置一起导出为 JSON，换机或重装后可重新导入。", backupStack, addSeparator: false);
	}

	private static Button CreateRsTextButton(string text)
	{
		Button button = new Button
		{
			Content = Localization.T(text),
			Padding = new Thickness(14.0, 7.0, 14.0, 7.0),
			CornerRadius = new CornerRadius(6.0),
			BorderThickness = new Thickness(1.0)
		};
		return button;
	}

	private void BuildRsSafetySection()
	{
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		Grid header = new Grid { ColumnSpacing = 12.0 };
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		StackPanel text = new StackPanel { Spacing = 2.0 };
		text.Children.Add(RsLabel("高风险操作前自动创建系统还原点", 13.0, 0.92));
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
		Button create = CreateRsTextButton("立即建一个还原点");
		create.Click += async delegate
		{
			create.IsEnabled = false;
			SetStatus("正在创建系统还原点…");
			try
			{
				NativeResult result = await RestorePointService.CreateAsync();
				SetStatus(result.IsOk ? "已创建系统还原点" : result.Message);
			}
			catch (Exception ex)
			{
				SetStatus("创建还原点失败：" + ex.Message);
			}
			finally
			{
				create.IsEnabled = true;
				UpdateRsProtectionStatus();
			}
		};
		Button open = CreateRsTextButton("系统保护设置");
		open.Click += delegate
		{
			try
			{
				RestorePointService.OpenProtectionPage();
				SetStatus("已打开系统保护设置：把系统盘的保护打开后再回来试");
			}
			catch (Exception ex)
			{
				SetStatus(ex.Message);
			}
		};
		buttons.Children.Add(create);
		buttons.Children.Add(open);
		stack.Children.Add(buttons);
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
				SetStatus("已开启：改启动设置、重置网络前会先建还原点");
				UpdateRsProtectionStatus();
			}
		};
		toggle.Unchecked += delegate
		{
			if (!_rsSync)
			{
				SettingsService.SetAutoRestorePoint(false);
				SetStatus("已关闭：高风险动作前不再建还原点");
				UpdateRsProtectionStatus();
			}
		};
		AddRsSection("安全兜底", "需要管理员权限；系统保护没开、或 24 小时内已经建过还原点时建不成，只会在状态栏提示，不会拦住动作。", stack);
		UpdateRsProtectionStatus();
	}

	private void UpdateRsProtectionStatus()
	{
		if (_rsProtectionStatus == null)
		{
			return;
		}
		string? failure = RestorePointService.LastFailure switch
		{
			RestorePointFailure.ProtectionOff => "上次没建成：系统保护没开启，点「系统保护设置」把它打开再试。", 
			RestorePointFailure.FrequencyLimit => "上次没建成：Windows 每 24 小时只允许建一个还原点，可以到「系统保护」里手动建。", 
			_ => null, 
		};
		bool? enabled = RestorePointService.IsProtectionEnabled();
		string text = failure ?? ((!enabled.HasValue) ? "系统保护：读不到状态，可点「系统保护设置」查看。" : ((enabled == true) ? "系统保护：已开启。" : "系统保护：未开启，还原点建不出来，点「系统保护设置」去打开。"));
		_rsProtectionStatus.Text = text;
		_rsProtectionStatus.Foreground = ((failure != null || enabled == false) ? new SolidColorBrush(Color.FromArgb(255, 214, 164, 74)) : RsMutedBrush());
	}

	private void BuildRsMaintenanceSection()
	{
		AppSettings settings = SettingsService.Current;
		StackPanel stack = new StackPanel { Spacing = 10.0 };
		Grid header = new Grid { ColumnSpacing = 12.0 };
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		StackPanel text = new StackPanel { Spacing = 2.0 };
		text.Children.Add(RsLabel("定期自动执行维护", 13.0, 0.92));
		text.Children.Add(RsLabel("按设定的间隔在后台刷新 DNS 缓存、清理图标缓存并刷新资源管理器。", 11.5, 0.52, wrap: true));
		header.Children.Add(text);
		ToggleButton toggle = CreateRsSwitch("自动维护");
		Grid.SetColumn(toggle, 1);
		header.Children.Add(toggle);
		stack.Children.Add(header);
		Border panel = new Border
		{
			Background = RsInnerCardBrush(),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(12.0)
		};
		StackPanel panelStack = new StackPanel { Spacing = 8.0 };
		Grid intervalGrid = new Grid { ColumnSpacing = 10.0 };
		intervalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(96.0) });
		intervalGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock intervalLabel = RsLabel("维护间隔", 12.5, 0.8);
		Grid.SetColumn(intervalLabel, 0);
		intervalGrid.Children.Add(intervalLabel);
		ComboBox interval = new ComboBox { Width = 160.0 };
		interval.Items.Add(Localization.Fmt("每 {0} 天", 3));
		interval.Items.Add(Localization.Fmt("每 {0} 天", 7));
		interval.Items.Add(Localization.Fmt("每 {0} 天", 14));
		interval.Items.Add(Localization.Fmt("每 {0} 天", 30));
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
		CheckBox icons = new CheckBox { Content = Localization.T("修复图标缓存"), IsChecked = settings.MaintenanceRepairIcons };
		panelStack.Children.Add(dns);
		panelStack.Children.Add(icons);
		StackPanel runRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
		Button run = CreateRsTextButton("立即执行一次");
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
			SetStatus(enabled ? $"已开启{reason}：每 {days} 天跑一次，勾选的项在后台执行" : (reason + "已关闭"));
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
			SetStatus("正在维护…");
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
		AddRsSection("自动维护", "手动执行不会修改自动维护开关；上次执行时间会显示在按钮旁边。", stack);
	}

	private async Task ExportRsSettingsAsync()
	{
		try
		{
			FileSavePicker picker = new FileSavePicker
			{
				SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
				SuggestedFileName = $"应龙工具箱配置-{DateTime.Now:yyyyMMdd}",
				FileTypeChoices = { { "JSON 配置", (IList<string>)new List<string> { ".json" } } }
			};
			if (Host != null)
			{
				InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(Host));
			}
			StorageFile file = await picker.PickSaveFileAsync();
			if (file != null)
			{
				string result = SettingsService.ExportTo(file.Path);
				SetStatus(string.IsNullOrEmpty(result) ? ("已导出配置：" + file.Path) : ("导出失败：" + result));
			}
		}
		catch (Exception ex)
		{
			SetStatus("导出失败：" + ex.Message);
		}
	}

	private async Task ImportRsSettingsAsync()
	{
		try
		{
			FileOpenPicker picker = new FileOpenPicker
			{
				SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
				FileTypeFilter = { ".json" }
			};
			if (Host != null)
			{
				InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(Host));
			}
			StorageFile file = await picker.PickSingleFileAsync();
			if (file == null)
			{
				return;
			}
			string result = SettingsService.ImportFrom(file.Path);
			if (!string.IsNullOrEmpty(result))
			{
				SetStatus("导入失败，" + result);
				return;
			}
			AppSettings current = SettingsService.Current;
			Host?.ApplyAppearance();
			Host?.ApplyTypography();
			Host?.ApplyWindowScale();
			Host?.ApplyTrayIcons();
			Host?.ApplyLanguage(Localization.Parse(current.Language));
			HotkeyService.ApplyAll();
			AutoStartService.Apply(current.AutoStart, current.StartHidden);
			if (_fsBuilt)
			{
				RebuildFinalSettings();
			}
			else
			{
				ShowRsPage();
			}
			SetStatus("配置已导入，界面已按新设置重排");
		}
		catch (Exception ex)
		{
			SetStatus("导入失败：" + ex.Message);
		}
	}

	private void BuildRsAboutPage()
	{
		AddRsPageHeading("关于", "应龙工具箱 —— 轻量、克制、面向日常的 Windows 工具箱。");
		Border card = new Border
		{
			Background = RsInnerCardBrush(),
			BorderBrush = RsBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(9.0),
			Padding = new Thickness(24.0),
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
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
			Text = "应龙工具箱",
			FontSize = 20.0,
			FontWeight = FontWeights.SemiBold
		});
		TextBlock version = new TextBlock
		{
			Text = (string.IsNullOrEmpty(_version) ? string.Empty : (Localization.T("版本") + " " + _version)),
			FontSize = 12.5,
			Opacity = 0.62
		};
		_rsAboutVersion = version;
		idText.Children.Add(version);
		Grid.SetColumn(idText, 1);
		idRow.Children.Add(idText);
		stack.Children.Add(idRow);
		stack.Children.Add(RsLabel("把日常高频的 Windows 操作收进一个窗口：电源与启动、桌面与工具、隐私与推荐、上网与电池、系统维护、快捷设定、硬件与重装，都在左侧或顶部的导航中随时可达。", 12.5, 0.68, wrap: true));
		stack.Children.Add(RsLabel("界面采用深色液态玻璃观感、暖金强调色和小圆角矩形卡片；品牌标识使用应龙五爪形象。所有设置改动都会立即保存到本机的 settings.json。", 12.5, 0.68, wrap: true));
		StackPanel links = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0, Margin = new Thickness(0.0, 4.0, 0.0, 0.0) };
		Button github = CreateRsTextButton("项目主页");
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
				SetStatus("打开主页失败：" + ex.Message);
			}
		};
		links.Children.Add(github);
		stack.Children.Add(links);
		card.Child = stack;
		if (_rsContent != null)
		{
			_rsContent.Children.Add(card);
		}
	}

	private void RefreshRedesignLanguage()
	{
		if (_fsBuilt)
		{
			RebuildFinalSettings();
			return;
		}
		if (!_rsBuilt)
		{
			return;
		}
		foreach ((TextBlock block, string key) in _rsLocalized)
		{
			block.Text = Localization.T(key);
		}
		ShowRsPage();
	}
}