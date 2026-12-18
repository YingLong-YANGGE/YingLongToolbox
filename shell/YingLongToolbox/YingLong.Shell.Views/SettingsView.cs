using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.Interop;
using WinRT.YingLongToolboxVtableClasses;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI;
using YingLong.Shell.Backdrops;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class SettingsView : UserControl, IComponentConnector
{
	private static readonly string[] SwatchHexes = new string[8] { "#202020", "#FFFFFF", "#0078D4", "#7F5AF0", "#00B294", "#FF8C00", "#E81123", "#F2F2F2" };

	private readonly (string Key, Border Tile)[] _tiles;

	private readonly (string Key, Border Tile)[] _themeTiles;

	private readonly (string Key, Border Tile)[] _weightTiles;

	private readonly (string Key, Border Tile)[] _languageTiles;

	private readonly (string Key, Border Tile)[] _startTiles;

	private readonly List<Border> _swatches = new List<Border>();

	private readonly List<Border> _traySwatches = new List<Border>();

	private static readonly string[] TraySwatchHexes = new string[12]
	{
		"#1B1B1F", "#FFFFFF", "#5C5C5C", "#8A8A8A", "#0078D4", "#00A2FF", "#0099BC", "#00B294", "#4CD964", "#FFD60A",
		"#FF8C00", "#E81123"
	};

	private readonly Microsoft.UI.Xaml.Media.Brush _accentBrush;

	private readonly Microsoft.UI.Xaml.Media.Brush _normalBrush;

	private readonly List<string> _fontKeys = new List<string>();

	private bool _initializing;

	private string _version = string.Empty;

	private (string Key, Border Tile, TextBlock Label)[] _navTiles = Array.Empty<(string, Border, TextBlock)>();

	private (string Key, Border Tile, TextBlock Label)[] _navSizeTiles = Array.Empty<(string, Border, TextBlock)>();

	private TextBlock? _themeRowLabel;

	private TextBlock? _navRowLabel;

	private TextBlock? _navHintText;

	private TextBlock? _navSizeRowLabel;

	private TextBlock? _navSizeHintText;

	private TextBlock? _navCustomLabel;

	private FrameworkElement? _navCustomRow;

	private Slider? _navCustomSlider;

	private TextBlock? _navCustomValue;

	private bool _syncingNavCustom;

	private bool _navCardBuilt;

	private string? _pendingTrayHex;

	private DispatcherQueueTimer? _traySaveTimer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ScrollViewer SettingsScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Expander BackupMaintenanceExpander;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border AboutCard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Microsoft.UI.Xaml.Controls.Image AboutIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock AboutNameText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock AboutVersionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock AboutEnvText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleSwitch AutoStartToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel StartModePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileStartHidden;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileStartVisible;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel BmPanelBackup;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel BmPanelSafety;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel BmPanelMaintenance;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleSwitch MaintenanceToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel MaintenancePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox MaintenanceIntervalCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private CheckBox MaintenanceDnsCheck;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private CheckBox MaintenanceIconCheck;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button MaintenanceRunButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock MaintenanceLastText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SafetyDesc;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleSwitch RestorePointToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock ProtectionStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SafetyNote;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RestoreNowButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button ProtectionButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button ExportSettingsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button ImportSettingsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton BmTabBackup;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton BmTabSafety;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleButton BmTabMaintenance;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleSwitch TrayIconCustomToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel TrayIconColorPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ColorPicker TrayIconPicker;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TrayContrastHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel TrayIconSwatchPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileLangSimplified;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileLangTraditional;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileLangEnglish;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileWeightNormal;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileWeightMedium;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileWeightBold;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox FontFamilyCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Slider WindowScaleSlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock WindowScaleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileThemeLight;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileThemeDark;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileThemeSystem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleSwitch CustomTintToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel TintPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Slider LuminositySlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock LuminosityText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Slider TintOpacitySlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TintOpacityText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ColorPicker TintPicker;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel SwatchPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileMica;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileMicaAlt;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileAcrylic;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border TileAcrylicThin;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	internal MainWindow? Host { get; set; }

	public SettingsView()
	{
		_initializing = true;
		InitializeComponent();
		ActualThemeChanged += (FrameworkElement _, object _) =>
		{
			ApplyAboutIcon();
		};
		ApplyAboutIcon();
		_accentBrush = ((Application.Current.Resources.TryGetValue("AccentFillColorDefaultBrush", out var value) && value is Microsoft.UI.Xaml.Media.Brush brush) ? brush : new SolidColorBrush(Windows.UI.Color.FromArgb(byte.MaxValue, 0, 120, 212)));
		_normalBrush = ((Application.Current.Resources.TryGetValue("CardStrokeColorDefaultBrush", out var value2) && value2 is Microsoft.UI.Xaml.Media.Brush brush2) ? brush2 : new SolidColorBrush(Windows.UI.Color.FromArgb(byte.MaxValue, 64, 64, 64)));
		_tiles = new (string, Border)[4]
		{
			("mica", TileMica),
			("mica-alt", TileMicaAlt),
			("acrylic", TileAcrylic),
			("acrylic-thin", TileAcrylicThin)
		};
		_themeTiles = new (string, Border)[3]
		{
			("light", TileThemeLight),
			("dark", TileThemeDark),
			("system", TileThemeSystem)
		};
		_weightTiles = new (string, Border)[3]
		{
			("normal", TileWeightNormal),
			("medium", TileWeightMedium),
			("bold", TileWeightBold)
		};
		_languageTiles = new (string, Border)[3]
		{
			("zh-Hans", TileLangSimplified),
			("zh-Hant", TileLangTraditional),
			("en-US", TileLangEnglish)
		};
		_startTiles = new (string, Border)[2]
		{
			("hidden", TileStartHidden),
			("visible", TileStartVisible)
		};
		Loaded += OnSettingsViewLoaded;
		BuildFontList();
		BuildSwatches();
		BuildTraySwatches();
		SyncUi();
		SelectBmTab("backup");
		FontFamilyCombo.PointerWheelChanged += OnFontComboWheel;
		WindowScaleSlider.PointerWheelChanged += OnScaleWheel;
		TrayIconColorPanel.PointerWheelChanged += OnTrayPanelWheel;
		TrayIconPicker.PointerWheelChanged += OnTrayPanelWheel;
	}

	private void SelectBmTab(string tag)
	{
		BmTabBackup.IsChecked = tag == "backup";
		BmTabSafety.IsChecked = tag == "safety";
		BmTabMaintenance.IsChecked = tag == "maintenance";
		BmPanelBackup.Visibility = ((!(tag == "backup")) ? Visibility.Collapsed : Visibility.Visible);
		BmPanelSafety.Visibility = ((!(tag == "safety")) ? Visibility.Collapsed : Visibility.Visible);
		BmPanelMaintenance.Visibility = ((!(tag == "maintenance")) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnBmTabClick(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleButton { Tag: string tag })
		{
			SelectBmTab(tag);
		}
	}

	private void ApplyAboutIcon()
	{
		bool light = ThemeService.IsLight();
		AboutIcon.Source = new BitmapImage(ThemeService.BrandGlyphUri(light));
	}

	internal void SetVersion(string text)
	{
		_version = text;
		ApplyVersion();
	}

	internal void RefreshLanguage()
	{
		ApplyVersion();
		ApplyAboutIcon();
		RefreshProtectionStatus();
		if (_themeRowLabel != null)
		{
			_themeRowLabel.Text = Localization.T("外观主题");
		}
		if (_navRowLabel != null)
		{
			_navRowLabel.Text = Localization.T("导航栏");
		}
		if (_navHintText != null)
		{
			_navHintText.Text = Localization.T("左侧竖排固定侧栏；顶部横排把导航放到窗口顶部，更省横向空间；菜单栏更紧凑，并透出窗口材质。");
		}
		if (_navSizeRowLabel != null)
		{
			_navSizeRowLabel.Text = Localization.T("导航尺寸");
		}
		if (_navSizeHintText != null)
		{
			_navSizeHintText.Text = Localization.T("只影响导航栏的尺寸、字号和间距，三套导航布局通用；标准更紧凑，加大更醒目，自定义可继续调大。");
		}
		if (_navCustomLabel != null)
		{
			_navCustomLabel.Text = Localization.T("自定义大小");
		}
		foreach (var navTile in _navTiles)
		{
			navTile.Label.Text = Localization.T(NavPlacementName(navTile.Key));
		}
		foreach (var sizeTile in _navSizeTiles)
		{
			sizeTile.Label.Text = Localization.T(NavSizeName(sizeTile.Key));
		}
	}

	private void OnSettingsViewLoaded(object sender, RoutedEventArgs e)
	{
		ApplyAboutIcon();
		if (!_navCardBuilt)
		{
			_navCardBuilt = true;
			SetupNavAndThemeCard();
			UpdateNavSelection(SettingsService.NavPlacement);
			UpdateNavSizeSelection(SettingsService.NavSize);
		}
	}

	private void SetupNavAndThemeCard()
	{
		DependencyObject? current = TileThemeLight;
		Border? card = null;
		while (current != null)
		{
			current = VisualTreeHelper.GetParent(current);
			if (current is Border border)
			{
				card = border;
				break;
			}
		}
		if (card == null)
		{
			return;
		}
		foreach (Border tile in new Border[3] { TileThemeLight, TileThemeDark, TileThemeSystem })
		{
			if (VisualTreeHelper.GetParent(tile) is Panel panel)
			{
				panel.Children.Remove(tile);
			}
		}
		Grid root = new Grid();
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		root.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		_themeRowLabel = new TextBlock
		{
			Text = Localization.T("外观主题"),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid themeTiles = new Grid
		{
			ColumnSpacing = 8.0
		};
		AddStarColumns(themeTiles, 3);
		Border[] array = new Border[3] { TileThemeLight, TileThemeDark, TileThemeSystem };
		for (int i = 0; i < array.Length; i++)
		{
			Grid.SetColumn(array[i], i);
			themeTiles.Children.Add(array[i]);
		}
		Grid.SetRow(themeTiles, 0);
		root.Children.Add(BuildCardRow(_themeRowLabel, themeTiles, 0));
		Border divider = new Border
		{
			Height = 1.0,
			Background = ResourceBrush("DividerStrokeColorDefaultBrush", "CardStrokeColorDefaultBrush"),
			Opacity = 0.6,
			Margin = new Thickness(0.0, 10.0, 0.0, 10.0)
		};
		Grid.SetRow(divider, 1);
		root.Children.Add(divider);
		_navRowLabel = new TextBlock
		{
			Text = Localization.T("导航栏"),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid navTiles = new Grid
		{
			ColumnSpacing = 8.0
		};
		AddStarColumns(navTiles, 3);
		(string Key, string Label)[] defs = new (string, string)[3]
		{
			("left", "左侧竖排"),
			("top", "顶部横排"),
			("menu", "菜单栏")
		};
		List<(string, Border, TextBlock)> list = new List<(string, Border, TextBlock)>();
		for (int j = 0; j < defs.Length; j++)
		{
			Border tile = new Border
			{
				Style = TileThemeDark.Style,
				Tag = defs[j].Key
			};
			TextBlock label = new TextBlock
			{
				Text = Localization.T(defs[j].Label),
				FontSize = 13.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				TextAlignment = TextAlignment.Center
			};
			tile.Child = label;
			tile.Tapped += OnNavTileTapped;
			Grid.SetColumn(tile, j);
			navTiles.Children.Add(tile);
			list.Add((defs[j].Key, tile, label));
		}
		_navTiles = list.ToArray();
		Grid.SetRow(navTiles, 2);
		root.Children.Add(BuildCardRow(_navRowLabel, navTiles, 2));
		_navHintText = new TextBlock
		{
			Text = Localization.T("左侧竖排固定侧栏；顶部横排把导航放到窗口顶部，更省横向空间；菜单栏更紧凑，并透出窗口材质。"),
			FontSize = 11.5,
			Opacity = 0.65,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		Grid.SetRow(_navHintText, 3);
		root.Children.Add(_navHintText);
		_navSizeRowLabel = new TextBlock
		{
			Text = Localization.T("导航尺寸"),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Grid sizeTiles = new Grid
		{
			ColumnSpacing = 8.0,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		AddStarColumns(sizeTiles, 3);
		(string Key, string Label)[] sizeDefs = new (string, string)[3]
		{
			("standard", "标准"),
			("large", "加大"),
			("custom", "自定义")
		};
		List<(string, Border, TextBlock)> sizeList = new List<(string, Border, TextBlock)>();
		for (int k = 0; k < sizeDefs.Length; k++)
		{
			Border tile = new Border
			{
				Style = TileThemeDark.Style,
				Tag = sizeDefs[k].Key
			};
			TextBlock label = new TextBlock
			{
				Text = Localization.T(sizeDefs[k].Label),
				FontSize = 13.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				TextAlignment = TextAlignment.Center
			};
			tile.Child = label;
			tile.Tapped += OnNavSizeTileTapped;
			Grid.SetColumn(tile, k);
			sizeTiles.Children.Add(tile);
			sizeList.Add((sizeDefs[k].Key, tile, label));
		}
		_navSizeTiles = sizeList.ToArray();
		Grid.SetRow(sizeTiles, 4);
		root.Children.Add(BuildCardRow(_navSizeRowLabel, sizeTiles, 4));
		_navCustomLabel = new TextBlock
		{
			Text = Localization.T("自定义大小"),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid customContent = new Grid
		{
			ColumnSpacing = 10.0,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		customContent.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		customContent.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		_navCustomSlider = new Slider
		{
			Minimum = 100.0,
			Maximum = 250.0,
			StepFrequency = 5.0,
			Value = Math.Round(SettingsService.NavCustomScale * 100.0),
			VerticalAlignment = VerticalAlignment.Center,
			IsThumbToolTipEnabled = false
		};
		AutomationProperties.SetName(_navCustomSlider, Localization.T("自定义大小"));
		_navCustomSlider.ValueChanged += OnNavCustomSliderChanged;
		Grid.SetColumn(_navCustomSlider, 0);
		customContent.Children.Add(_navCustomSlider);
		_navCustomValue = new TextBlock
		{
			Text = $"{(int)Math.Round(_navCustomSlider.Value)}%",
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right,
			MinWidth = 44.0,
			TextAlignment = TextAlignment.Right
		};
		Grid.SetColumn(_navCustomValue, 1);
		customContent.Children.Add(_navCustomValue);
		Grid customRow = BuildCardRow(_navCustomLabel, customContent, 5);
		customRow.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		_navCustomRow = customRow;
		root.Children.Add(_navCustomRow);
		_navSizeHintText = new TextBlock
		{
			Text = Localization.T("只影响导航栏的尺寸、字号和间距，三套导航布局通用；标准更紧凑，加大更醒目，自定义可继续调大。"),
			FontSize = 11.5,
			Opacity = 0.65,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		Grid.SetRow(_navSizeHintText, 6);
		root.Children.Add(_navSizeHintText);
		card.Child = root;
	}

	private void OnNavCustomSliderChanged(object sender, RangeBaseValueChangedEventArgs e)
	{
		if (_syncingNavCustom || _navCustomSlider == null)
		{
			return;
		}
		double scale = SettingsService.NormalizeNavCustomScale(e.NewValue / 100.0);
		if (_navCustomValue != null)
		{
			_navCustomValue.Text = $"{(int)Math.Round(_navCustomSlider.Value)}%";
		}
		SettingsService.SetNavCustomScale(scale);
		if (SettingsService.NavSize == "custom")
		{
			Host?.ApplyNavSize();
			StatusText.Text = "导航尺寸：自定义 " + (int)Math.Round(_navCustomSlider.Value) + "%，已保存";
		}
	}

	private static void AddStarColumns(Grid grid, int count)
	{
		for (int i = 0; i < count; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
		}
	}

	private static Grid BuildCardRow(TextBlock label, FrameworkElement content, int row)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 16.0
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(84.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		Grid.SetRow(grid, row);
		Grid.SetColumn(label, 0);
		Grid.SetColumn(content, 1);
		grid.Children.Add(label);
		grid.Children.Add(content);
		return grid;
	}

	private static Microsoft.UI.Xaml.Media.Brush ResourceBrush(string key, string? fallbackKey = null)
	{
		if (Application.Current.Resources.TryGetValue(key, out object value) && value is Microsoft.UI.Xaml.Media.Brush brush)
		{
			return brush;
		}
		if (fallbackKey != null && Application.Current.Resources.TryGetValue(fallbackKey, out object value2) && value2 is Microsoft.UI.Xaml.Media.Brush brush2)
		{
			return brush2;
		}
		return new SolidColorBrush(Windows.UI.Color.FromArgb(byte.MaxValue, 64, 64, 64));
	}

	private static string NavPlacementName(string key)
	{
		return key switch
		{
			"top" => "顶部横排", 
			"menu" => "菜单栏", 
			_ => "左侧竖排", 
		};
	}

	private static string NavSizeName(string key)
	{
		return key switch
		{
			"large" => "加大", 
			"custom" => "自定义", 
			_ => "标准", 
		};
	}

	private void UpdateNavSelection(string placement)
	{
		var array = _navTiles;
		for (int i = 0; i < array.Length; i++)
		{
			var item = array[i];
			bool flag = string.Equals(item.Key, placement, StringComparison.OrdinalIgnoreCase);
			item.Tile.BorderBrush = (flag ? _accentBrush : _normalBrush);
			item.Tile.BorderThickness = new Thickness(flag ? 2 : 1);
		}
	}

	private void UpdateNavSizeSelection(string size)
	{
		var array = _navSizeTiles;
		for (int i = 0; i < array.Length; i++)
		{
			var item = array[i];
			bool flag = string.Equals(item.Key, size, StringComparison.OrdinalIgnoreCase);
			item.Tile.BorderBrush = (flag ? _accentBrush : _normalBrush);
			item.Tile.BorderThickness = new Thickness(flag ? 2 : 1);
		}
		bool custom = string.Equals(size, "custom", StringComparison.OrdinalIgnoreCase);
		if (_navCustomRow != null)
		{
			_navCustomRow.Visibility = (custom ? Visibility.Visible : Visibility.Collapsed);
		}
		if (custom && _navCustomSlider != null)
		{
			_syncingNavCustom = true;
			try
			{
				_navCustomSlider.Value = Math.Round(SettingsService.NavCustomScale * 100.0);
				if (_navCustomValue != null)
				{
					_navCustomValue.Text = $"{(int)Math.Round(_navCustomSlider.Value)}%";
				}
			}
			finally
			{
				_syncingNavCustom = false;
			}
		}
	}

	private void OnNavSizeTileTapped(object sender, TappedRoutedEventArgs e)
	{
		if (sender is Border { Tag: string tag })
		{
			SettingsService.SetNavSize(tag);
			UpdateNavSizeSelection(tag);
			Host?.ApplyNavSize();
			string text = ((tag == "custom") ? (NavSizeName(tag) + " " + (int)Math.Round(SettingsService.NavCustomScale * 100.0) + "%") : NavSizeName(tag));
			StatusText.Text = "导航尺寸：" + text + "，已保存";
		}
	}

	private void OnNavTileTapped(object sender, TappedRoutedEventArgs e)
	{
		if (sender is Border { Tag: string tag })
		{
			SettingsService.SetNavPlacement(tag);
			UpdateNavSelection(tag);
			Host?.ApplyNavPlacement();
			StatusText.Text = "导航栏：" + NavPlacementName(tag) + "，已保存";
		}
	}

	private void ApplyVersion()
	{
		AboutVersionText.Text = (string.IsNullOrEmpty(_version) ? string.Empty : (Localization.T("版本") + " " + _version));
	}

	private void OnTrayPanelWheel(object sender, PointerRoutedEventArgs e)
	{
		e.Handled = true;
		int mouseWheelDelta = e.GetCurrentPoint(SettingsScroll).Properties.MouseWheelDelta;
		SettingsScroll.ChangeView(null, SettingsScroll.VerticalOffset - (double)mouseWheelDelta, null);
	}

	private void OnScaleWheel(object sender, PointerRoutedEventArgs e)
	{
		e.Handled = true;
		int mouseWheelDelta = e.GetCurrentPoint(WindowScaleSlider).Properties.MouseWheelDelta;
		SettingsScroll.ChangeView(null, SettingsScroll.VerticalOffset - (double)mouseWheelDelta, null);
	}

	private void OnFontComboWheel(object sender, PointerRoutedEventArgs e)
	{
		if (!FontFamilyCombo.IsDropDownOpen)
		{
			e.Handled = true;
			int mouseWheelDelta = e.GetCurrentPoint(FontFamilyCombo).Properties.MouseWheelDelta;
			SettingsScroll.ChangeView(null, SettingsScroll.VerticalOffset - (double)mouseWheelDelta, null);
		}
	}

	private void BuildFontList()
	{
		string[] array = new string[15]
		{
			"Microsoft YaHei UI", "Microsoft YaHei", "微软雅黑", "等线", "DengXian", "SimSun", "宋体", "SimHei", "黑体", "KaiTi",
			"楷体", "FangSong", "仿宋", "Segoe UI", "Segoe UI Variable Text"
		};
		List<string> add = new List<string> { string.Empty };
		FontFamilyCombo.Items.Add("系统默认（微软雅黑 / Segoe UI）");
		List<string> list = new List<string>();
		try
		{
			System.Drawing.FontFamily[] families = System.Drawing.FontFamily.Families;
			for (int i = 0; i < families.Length; i++)
			{
				string name = families[i].Name;
				if (!string.IsNullOrWhiteSpace(name) && !name.StartsWith('@'))
				{
					list.Add(name);
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			string[] array2 = array;
			foreach (string name2 in array2)
			{
				Add(name2);
			}
		}
		else
		{
			string[] array2 = array;
			foreach (string name3 in array2)
			{
				string text = list.FirstOrDefault((string x) => string.Equals(x, name3, StringComparison.OrdinalIgnoreCase));
				if (text != null)
				{
					Add(text);
				}
			}
			foreach (string item in list.OrderBy((string x) => x, StringComparer.OrdinalIgnoreCase))
			{
				Add(item);
			}
		}
		_fontKeys.AddRange(add);
		void Add(string text2)
		{
			if (FontSupport.IsUsableForUi(text2) && !add.Any((string x) => string.Equals(x, text2, StringComparison.OrdinalIgnoreCase)))
			{
				add.Add(text2);
				FontFamilyCombo.Items.Add(text2);
			}
		}
	}

	private void BuildSwatches()
	{
		string[] swatchHexes = SwatchHexes;
		foreach (string text in swatchHexes)
		{
			Windows.UI.Color color = BackdropSettings.ParseColor(text, BackdropSettings.DefaultTintColor);
			Border border = new Border
			{
				Width = 28.0,
				Height = 28.0,
				CornerRadius = new CornerRadius(14.0),
				Background = new SolidColorBrush(color),
				BorderThickness = new Thickness(2.0),
				BorderBrush = new SolidColorBrush(Windows.UI.Color.FromArgb(0, 0, 0, 0)),
				Tag = text
			};
			ToolTipService.SetToolTip(border, text);
			border.Tapped += OnSwatchTapped;
			SwatchPanel.Children.Add(border);
			_swatches.Add(border);
		}
	}

	private void BuildTraySwatches()
	{
		string[] traySwatchHexes = TraySwatchHexes;
		foreach (string text in traySwatchHexes)
		{
			if (TryParseHex(text, out var color))
			{
				Border border = new Border
				{
					Width = 28.0,
					Height = 28.0,
					CornerRadius = new CornerRadius(14.0),
					Background = new SolidColorBrush(color),
					BorderThickness = new Thickness(2.0),
					BorderBrush = new SolidColorBrush(Windows.UI.Color.FromArgb(0, 0, 0, 0)),
					Tag = text
				};
				ToolTipService.SetToolTip(border, text);
				border.Tapped += OnTraySwatchTapped;
				TrayIconSwatchPanel.Children.Add(border);
				_traySwatches.Add(border);
			}
		}
	}

	private void SyncUi()
	{
		_initializing = true;
		AppSettings settings = SettingsService.Current;
		CustomTintToggle.IsOn = settings.UseCustomTint;
		TintPanel.Opacity = (settings.UseCustomTint ? 1.0 : 0.4);
		TintPanel.IsHitTestVisible = settings.UseCustomTint;
		TintOpacitySlider.Value = settings.TintOpacity * 100.0;
		LuminositySlider.Value = settings.LuminosityOpacity * 100.0;
		TintOpacityText.Text = $"{(int)Math.Round(settings.TintOpacity * 100.0)}%";
		LuminosityText.Text = $"{(int)Math.Round(settings.LuminosityOpacity * 100.0)}%";
		TintPicker.Color = BackdropSettings.ParseColor(settings.TintColor, BackdropSettings.DefaultTintColor);
		UpdateSwatchSelection(TintPicker.Color);
		UpdateTileSelection(settings.Material);
		UpdateThemeSelection(settings.Theme);
		UpdateNavSelection(SettingsService.NavPlacement);
		UpdateNavSizeSelection(SettingsService.NavSize);
		WindowScaleSlider.Value = Math.Round(settings.WindowScale * 100.0);
		WindowScaleText.Text = $"{(int)Math.Round(settings.WindowScale * 100.0)}%";
		UpdateWeightSelection(settings.FontWeightLevel);
		UpdateLanguageSelection(settings.Language);
		TrayIconCustomToggle.IsOn = settings.TrayIconCustomColor;
		TrayIconColorPanel.Opacity = (settings.TrayIconCustomColor ? 1.0 : 0.4);
		TrayIconColorPanel.IsHitTestVisible = settings.TrayIconCustomColor;
		TryParseHex(settings.TrayIconColor, out var color);
		TrayIconPicker.Color = color;
		UpdateTraySwatchSelection(color);
		int num = _fontKeys.FindIndex((string k) => string.Equals(k, settings.FontFamily, StringComparison.OrdinalIgnoreCase));
		FontFamilyCombo.SelectedIndex = ((num >= 0) ? num : 0);
		RestorePointToggle.IsOn = settings.AutoRestorePoint;
		RefreshProtectionStatus();
		MaintenanceToggle.IsOn = settings.MaintenanceEnabled;
		MaintenancePanel.Opacity = (settings.MaintenanceEnabled ? 1.0 : 0.45);
		MaintenancePanel.IsHitTestVisible = settings.MaintenanceEnabled;
		MaintenanceDnsCheck.IsChecked = settings.MaintenanceFlushDns;
		MaintenanceIconCheck.IsChecked = settings.MaintenanceRepairIcons;
		ComboBox maintenanceIntervalCombo = MaintenanceIntervalCombo;
		maintenanceIntervalCombo.SelectedIndex = settings.MaintenanceIntervalDays switch
		{
			3 => 0, 
			14 => 2, 
			30 => 3, 
			_ => 1, 
		};
		MaintenanceLastText.Text = DescribeLastRun(settings.LastMaintenanceUtc);
		bool flag = AutoStartService.IsEnabled();
		settings.AutoStart = flag;
		AutoStartToggle.IsOn = flag;
		StartModePanel.Opacity = (flag ? 1.0 : 0.4);
		StartModePanel.IsHitTestVisible = flag;
		UpdateStartModeSelection(settings.StartHidden);
		_initializing = false;
	}

	private async void OnExportSettingsClick(object sender, RoutedEventArgs e)
	{
		try
		{
			FileSavePicker fileSavePicker = new FileSavePicker
			{
				SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
				SuggestedFileName = $"应龙工具箱配置-{DateTime.Now:yyyyMMdd}",
				FileTypeChoices = { 
				{
					"JSON 配置",
					(IList<string>)new List<string> { ".json" }
				} }
			};
			InitializeWithWindow.Initialize(fileSavePicker, WindowNative.GetWindowHandle(Host));
			StorageFile storageFile = await fileSavePicker.PickSaveFileAsync();
			if ((object)storageFile != null)
			{
				string text = SettingsService.ExportTo(storageFile.Path);
				StatusText.Text = (string.IsNullOrEmpty(text) ? ("已导出配置：" + storageFile.Path) : ("导出失败，" + text));
			}
		}
		catch (Exception ex)
		{
			StatusText.Text = "导出失败：" + ex.Message;
		}
	}

	private async void OnImportSettingsClick(object sender, RoutedEventArgs e)
	{
		try
		{
			FileOpenPicker fileOpenPicker = new FileOpenPicker
			{
				SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
				FileTypeFilter = { ".json" }
			};
			InitializeWithWindow.Initialize(fileOpenPicker, WindowNative.GetWindowHandle(Host));
			StorageFile storageFile = await fileOpenPicker.PickSingleFileAsync();
			if ((object)storageFile != null)
			{
				string text = SettingsService.ImportFrom(storageFile.Path);
				if (!string.IsNullOrEmpty(text))
				{
					StatusText.Text = "导入失败，" + text;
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
				SyncUi();
				StatusText.Text = "配置已导入，界面已按新设置重排";
			}
		}
		catch (Exception ex)
		{
			StatusText.Text = "导入失败：" + ex.Message;
		}
	}

	private void UpdateStartModeSelection(bool startHidden)
	{
		(string, Border)[] startTiles = _startTiles;
		for (int i = 0; i < startTiles.Length; i++)
		{
			(string, Border) tuple = startTiles[i];
			string item = tuple.Item1;
			Border item2 = tuple.Item2;
			bool flag = string.Equals(item, startHidden ? "hidden" : "visible", StringComparison.OrdinalIgnoreCase);
			item2.BorderBrush = (flag ? _accentBrush : _normalBrush);
			item2.BorderThickness = new Thickness((!flag) ? 1 : 2);
		}
	}

	private void UpdateWeightSelection(string level)
	{
		(string, Border)[] weightTiles = _weightTiles;
		for (int i = 0; i < weightTiles.Length; i++)
		{
			(string, Border) tuple = weightTiles[i];
			string item = tuple.Item1;
			Border item2 = tuple.Item2;
			bool flag = string.Equals(item, level, StringComparison.OrdinalIgnoreCase);
			item2.BorderBrush = (flag ? _accentBrush : _normalBrush);
			item2.BorderThickness = new Thickness((!flag) ? 1 : 2);
		}
	}

	private void UpdateLanguageSelection(string code)
	{
		(string, Border)[] languageTiles = _languageTiles;
		for (int i = 0; i < languageTiles.Length; i++)
		{
			(string, Border) tuple = languageTiles[i];
			string item = tuple.Item1;
			Border item2 = tuple.Item2;
			bool flag = string.Equals(item, code, StringComparison.OrdinalIgnoreCase);
			item2.BorderBrush = (flag ? _accentBrush : _normalBrush);
			item2.BorderThickness = new Thickness((!flag) ? 1 : 2);
		}
	}

	private void UpdateTileSelection(string key)
	{
		(string, Border)[] tiles = _tiles;
		for (int i = 0; i < tiles.Length; i++)
		{
			(string, Border) tuple = tiles[i];
			string item = tuple.Item1;
			Border item2 = tuple.Item2;
			bool flag = string.Equals(item, key, StringComparison.OrdinalIgnoreCase);
			item2.BorderBrush = (flag ? _accentBrush : _normalBrush);
			item2.BorderThickness = new Thickness((!flag) ? 1 : 2);
		}
	}

	private void UpdateThemeSelection(string theme)
	{
		(string, Border)[] themeTiles = _themeTiles;
		for (int i = 0; i < themeTiles.Length; i++)
		{
			(string, Border) tuple = themeTiles[i];
			string item = tuple.Item1;
			Border item2 = tuple.Item2;
			bool flag = string.Equals(item, theme, StringComparison.OrdinalIgnoreCase);
			item2.BorderBrush = (flag ? _accentBrush : _normalBrush);
			item2.BorderThickness = new Thickness((!flag) ? 1 : 2);
		}
	}

	private void UpdateSwatchSelection(Windows.UI.Color color)
	{
		foreach (Border swatch in _swatches)
		{
			Windows.UI.Color color2 = BackdropSettings.ParseColor(swatch.Tag?.ToString(), Windows.UI.Color.FromArgb(0, 0, 0, 0));
			swatch.BorderBrush = new SolidColorBrush((color2 == color) ? Windows.UI.Color.FromArgb(byte.MaxValue, 0, 120, 212) : Windows.UI.Color.FromArgb(0, 0, 0, 0));
		}
	}

	private void OnMaterialTapped(object sender, TappedRoutedEventArgs e)
	{
		if (sender is Border { Tag: string tag } && !string.Equals(tag, SettingsService.Current.Material, StringComparison.OrdinalIgnoreCase))
		{
			SettingsService.SetMaterial(tag);
			Host?.ApplyMaterial(tag);
			UpdateTileSelection(tag);
			StatusText.Text = "已切换到" + MaterialName(tag) + "，已保存";
		}
	}

	private void OnThemeTapped(object sender, TappedRoutedEventArgs e)
	{
		if (sender is Border { Tag: string tag })
		{
			SettingsService.SetTheme(tag);
			Host?.ApplyAppearance();
			UpdateThemeSelection(tag);
			StatusText.Text = "外观主题：" + ThemeName(tag) + "，已保存";
		}
	}

	private void OnCustomTintToggled(object sender, RoutedEventArgs e)
	{
		if (!_initializing)
		{
			AppSettings current = SettingsService.Current;
			SettingsService.SetTint(CustomTintToggle.IsOn, current.TintColor, current.TintOpacity, current.LuminosityOpacity);
			TintPanel.Opacity = (CustomTintToggle.IsOn ? 1.0 : 0.4);
			TintPanel.IsHitTestVisible = CustomTintToggle.IsOn;
			Host?.ApplyMaterial(current.Material);
			StatusText.Text = (CustomTintToggle.IsOn ? "已打开自定义着色" : "已跟随系统默认着色");
		}
	}

	private void OnSwatchTapped(object sender, TappedRoutedEventArgs e)
	{
		if (!_initializing && sender is Border { Tag: string tag })
		{
			Windows.UI.Color color = BackdropSettings.ParseColor(tag, BackdropSettings.DefaultTintColor);
			TintPicker.Color = color;
			UpdateSwatchSelection(color);
			SaveTint(color, SettingsService.Current.TintOpacity, SettingsService.Current.LuminosityOpacity, useCustomTint: true);
		}
	}

	private void OnTintColorChanged(ColorPicker sender, ColorChangedEventArgs args)
	{
		if (!_initializing)
		{
			UpdateSwatchSelection(args.NewColor);
			SaveTint(args.NewColor, SettingsService.Current.TintOpacity, SettingsService.Current.LuminosityOpacity, useCustomTint: true);
		}
	}

	private void OnTintOpacityChanged(object sender, RangeBaseValueChangedEventArgs e)
	{
		TintOpacityText.Text = $"{(int)Math.Round(e.NewValue)}%";
		if (!_initializing)
		{
			SaveTint(TintPicker.Color, e.NewValue / 100.0, SettingsService.Current.LuminosityOpacity, SettingsService.Current.UseCustomTint);
		}
	}

	private void OnLuminosityChanged(object sender, RangeBaseValueChangedEventArgs e)
	{
		LuminosityText.Text = $"{(int)Math.Round(e.NewValue)}%";
		if (!_initializing)
		{
			SaveTint(TintPicker.Color, SettingsService.Current.TintOpacity, e.NewValue / 100.0, SettingsService.Current.UseCustomTint);
		}
	}

	private void SaveTint(Windows.UI.Color color, double tintOpacity, double luminosityOpacity, bool useCustomTint)
	{
		SettingsService.SetTint(useCustomTint, BackdropSettings.FormatColor(color), tintOpacity, luminosityOpacity);
		Host?.UpdateTint();
		StatusText.Text = Localization.T($"着色 {BackdropSettings.FormatColor(color)} · {(int)Math.Round(tintOpacity * 100.0)}% / {(int)Math.Round(luminosityOpacity * 100.0)}%，已保存");
	}

	private static string MaterialName(string key)
	{
		return key switch
		{
			"mica" => "云母", 
			"mica-alt" => "云母 Alt", 
			"acrylic" => "亚克力", 
			_ => "细亚克力", 
		};
	}

	private static string ThemeName(string theme)
	{
		if (!(theme == "light"))
		{
			if (theme == "dark")
			{
				return "深色";
			}
			return "跟随系统";
		}
		return "浅色";
	}

	private void OnWindowScaleChanged(object sender, RangeBaseValueChangedEventArgs e)
	{
		WindowScaleText.Text = $"{(int)Math.Round(e.NewValue)}%";
		if (!_initializing)
		{
			SettingsService.SetWindowScale(e.NewValue / 100.0);
			Host?.ApplyWindowScale();
			StatusText.Text = $"窗口尺寸 {(int)Math.Round(e.NewValue)}%，已保存";
		}
	}

	private void OnFontFamilyChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_initializing && FontFamilyCombo.SelectedIndex >= 0 && FontFamilyCombo.SelectedIndex < _fontKeys.Count)
		{
			string text = _fontKeys[FontFamilyCombo.SelectedIndex];
			SettingsService.SetTypography(text, SettingsService.Current.FontWeightLevel);
			Host?.ApplyTypography();
			StatusText.Text = ((text.Length == 0) ? "界面字体：跟随系统，已保存" : ("界面字体：" + text + "，已保存"));
		}
	}

	private void OnWeightTapped(object sender, TappedRoutedEventArgs e)
	{
		if (!_initializing && sender is Border { Tag: string tag })
		{
			SettingsService.SetTypography(SettingsService.Current.FontFamily, tag);
			UpdateWeightSelection(tag);
			Host?.ApplyTypography();
			StatusText.Text = "字体加粗：" + WeightName(tag) + "，已保存";
		}
	}

	private static string WeightName(string level)
	{
		if (!(level == "medium"))
		{
			if (level == "bold")
			{
				return "加粗";
			}
			return "常规";
		}
		return "中等";
	}

	private void OnLanguageTapped(object sender, TappedRoutedEventArgs e)
	{
		if (!_initializing && sender is Border { Tag: string tag } && !string.Equals(tag, SettingsService.Current.Language, StringComparison.OrdinalIgnoreCase))
		{
			SettingsService.SetLanguage(tag);
			UpdateLanguageSelection(tag);
			Host?.ApplyLanguage(Localization.Parse(tag));
		}
	}

	private static bool TryParseHex(string? text, out Windows.UI.Color color)
	{
		color = Windows.UI.Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = text.Trim().TrimStart('#');
		if (text2.Length != 6 || !int.TryParse(text2, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		color = Windows.UI.Color.FromArgb(byte.MaxValue, (byte)((result >> 16) & 0xFF), (byte)((result >> 8) & 0xFF), (byte)(result & 0xFF));
		return true;
	}

	private static string HexOf(Windows.UI.Color color)
	{
		return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
	}

	private void OnRestorePointToggled(object sender, RoutedEventArgs e)
	{
		if (!_initializing)
		{
			SettingsService.SetAutoRestorePoint(RestorePointToggle.IsOn);
			StatusText.Text = (RestorePointToggle.IsOn ? "已开启：改启动设置、重置网络前会先建还原点" : "已关闭：高风险动作前不再建还原点");
			RefreshProtectionStatus();
		}
	}

	private void RefreshProtectionStatus()
	{
		SolidColorBrush foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(byte.MaxValue, 199, 122, 0));
		string header = Localization.T("备份与维护");
		BackupMaintenanceExpander.Header = header;
		string text = Localization.T("配置备份");
		BmTabBackup.Content = text;
		AutomationProperties.SetName(BmTabBackup, text);
		string text2 = Localization.T("安全兜底");
		BmTabSafety.Content = text2;
		AutomationProperties.SetName(BmTabSafety, text2);
		string text3 = Localization.T("自动维护");
		BmTabMaintenance.Content = text3;
		AutomationProperties.SetName(BmTabMaintenance, text3);
		SafetyDesc.Text = Localization.T("改启动设置、重置网络这类事后不好回退的动作，执行前先建一个系统还原点。");
		SafetyNote.Text = Localization.T("需要管理员权限；系统保护没开、或 24 小时内已经建过还原点时建不成，这时只会在状态栏提示，不会拦住动作。");
		string text4 = Localization.T("立即建一个还原点");
		RestoreNowButton.Content = text4;
		AutomationProperties.SetName(RestoreNowButton, text4);
		string text5 = Localization.T("系统保护设置");
		ProtectionButton.Content = text5;
		AutomationProperties.SetName(ProtectionButton, text5);
		string text6 = Localization.T("执行前自动创建还原点");
		RestorePointToggle.Header = text6;
		AutomationProperties.SetName(RestorePointToggle, text6);
		switch (RestorePointService.LastFailure)
		{
		case RestorePointFailure.ProtectionOff:
			ProtectionStatusText.Text = Localization.T("上次没建成：系统保护没开启，点「系统保护设置」把它打开再试");
			ProtectionStatusText.Foreground = foreground;
			return;
		case RestorePointFailure.FrequencyLimit:
			ProtectionStatusText.Text = Localization.T("上次没建成：Windows 每 24 小时只允许建一个还原点，可以到「系统保护」里手动建");
			ProtectionStatusText.Foreground = foreground;
			return;
		}
		bool? flag = RestorePointService.IsProtectionEnabled();
		TextBlock protectionStatusText = ProtectionStatusText;
		string text7;
		if (flag.HasValue)
		{
			text7 = ((flag != true) ? Localization.T("系统保护：未开启，还原点建不出来，点「系统保护设置」去打开") : Localization.T("系统保护：已开启"));
		}
		else
		{
			text7 = Localization.T("系统保护：读不到状态，可点「系统保护设置」查看");
		}
		protectionStatusText.Text = text7;
		if (flag == false)
		{
			ProtectionStatusText.Foreground = foreground;
		}
		else
		{
			ProtectionStatusText.ClearValue(TextBlock.ForegroundProperty);
		}
	}

	private async void OnRestoreNowClick(object sender, RoutedEventArgs e)
	{
		RestoreNowButton.IsEnabled = false;
		StatusText.Text = Localization.T("正在创建系统还原点…");
		try
		{
			NativeResult nativeResult = await RestorePointService.CreateAsync();
			StatusText.Text = (nativeResult.IsOk ? Localization.T("已创建系统还原点") : nativeResult.Message);
		}
		catch (Exception ex)
		{
			StatusText.Text = Localization.Fmt("创建还原点失败：{0}", ex.Message);
		}
		finally
		{
			RestoreNowButton.IsEnabled = true;
			RefreshProtectionStatus();
		}
	}

	private void OnProtectionClick(object sender, RoutedEventArgs e)
	{
		try
		{
			RestorePointService.OpenProtectionPage();
			StatusText.Text = Localization.T("已打开系统保护设置：把系统盘的保护打开后再回来试");
		}
		catch (Exception ex)
		{
			StatusText.Text = ex.Message;
		}
	}

	private void OnMaintenanceToggled(object sender, RoutedEventArgs e)
	{
		if (!_initializing)
		{
			MaintenancePanel.Opacity = (MaintenanceToggle.IsOn ? 1.0 : 0.45);
			MaintenancePanel.IsHitTestVisible = MaintenanceToggle.IsOn;
			SaveMaintenance("自动维护");
		}
	}

	private void OnMaintenanceIntervalChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_initializing)
		{
			SaveMaintenance("自动维护");
		}
	}

	private void OnMaintenanceOptionChanged(object sender, RoutedEventArgs e)
	{
		if (!_initializing)
		{
			SaveMaintenance("自动维护");
		}
	}

	private async void OnMaintenanceRunClick(object sender, RoutedEventArgs e)
	{
		MaintenanceRunButton.IsEnabled = false;
		StatusText.Text = Localization.T("正在维护…");
		try
		{
			string text = await MaintenanceService.RunAsync(manual: true);
			StatusText.Text = text;
			MaintenanceLastText.Text = DescribeLastRun(MaintenanceService.ReadLastRunUtc());
		}
		finally
		{
			MaintenanceRunButton.IsEnabled = true;
		}
	}

	private void SaveMaintenance(string reason)
	{
		int num = MaintenanceIntervalCombo.SelectedIndex switch
		{
			0 => 3, 
			2 => 14, 
			3 => 30, 
			_ => 7, 
		};
		SettingsService.SetMaintenance(MaintenanceToggle.IsOn, num, MaintenanceDnsCheck.IsChecked == true, MaintenanceIconCheck.IsChecked == true);
		StatusText.Text = (MaintenanceToggle.IsOn ? Localization.Fmt("已开启{0}：每 {1} 天跑一次，勾选的项在后台执行", reason, num) : Localization.Fmt("{0}已关闭", reason));
	}

	private static string DescribeLastRun(string utc)
	{
		if (string.IsNullOrWhiteSpace(utc) || !DateTime.TryParse(utc, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return Localization.T("上次维护：还没跑过");
		}
		return Localization.Fmt("上次维护：{0}", result.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
	}

	private void OnTrayIconCustomToggled(object sender, RoutedEventArgs e)
	{
		if (!_initializing)
		{
			Windows.UI.Color color = TrayIconPicker.Color;
			SettingsService.SetTrayIconColor(TrayIconCustomToggle.IsOn, HexOf(color));
			TrayIconColorPanel.Opacity = (TrayIconCustomToggle.IsOn ? 1.0 : 0.4);
			TrayIconColorPanel.IsHitTestVisible = TrayIconCustomToggle.IsOn;
			Host?.ApplyTrayIcons();
			StatusText.Text = (TrayIconCustomToggle.IsOn ? ("托盘图标颜色：" + HexOf(color) + "，已应用") : "托盘图标已改为跟随任务栏明暗");
		}
	}

	private void OnTraySwatchTapped(object sender, TappedRoutedEventArgs e)
	{
		if (!_initializing && sender is Border { Tag: string tag } && TryParseHex(tag, out var color))
		{
			TrayIconPicker.Color = color;
			UpdateTraySwatchSelection(color);
			if (!TrayIconCustomToggle.IsOn)
			{
				_initializing = true;
				TrayIconCustomToggle.IsOn = true;
				_initializing = false;
				TrayIconColorPanel.Opacity = 1.0;
				TrayIconColorPanel.IsHitTestVisible = true;
			}
			SaveTrayIconColor(color);
		}
	}

	private void OnTrayIconColorChanged(ColorPicker sender, ColorChangedEventArgs args)
	{
		if (!_initializing)
		{
			UpdateTraySwatchSelection(args.NewColor);
			if (TrayIconCustomToggle.IsOn)
			{
				SaveTrayIconColor(args.NewColor);
			}
		}
	}

	private void SaveTrayIconColor(Windows.UI.Color color)
	{
		string text = HexOf(color);
		UpdateTrayContrastHint(color);
		AppSettings current = SettingsService.Current;
		if (current.TrayIconCustomColor && string.Equals(text, current.TrayIconColor, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		_pendingTrayHex = text;
		if (_traySaveTimer == null)
		{
			_traySaveTimer = DispatcherQueue.CreateTimer();
			_traySaveTimer.Interval = TimeSpan.FromMilliseconds(180L);
			_traySaveTimer.IsRepeating = false;
			_traySaveTimer.Tick += (DispatcherQueueTimer _, object _) =>
			{
				CommitTrayIconColor();
			};
		}
		_traySaveTimer.Stop();
		_traySaveTimer.Start();
		StatusText.Text = "托盘图标颜色 " + text;
	}

	private void CommitTrayIconColor()
	{
		if (!string.IsNullOrEmpty(_pendingTrayHex))
		{
			string pendingTrayHex = _pendingTrayHex;
			SettingsService.SetTrayIconColor(useCustom: true, pendingTrayHex);
			Host?.ApplyTrayIcons();
			StatusText.Text = "托盘图标颜色 " + pendingTrayHex + "，已应用";
		}
	}

	private void UpdateTrayContrastHint(Windows.UI.Color color)
	{
		if (!(TrayContrastHint == null))
		{
			double num = ContrastRatio(color, 243, 243, 243);
			double num2 = ContrastRatio(color, 32, 32, 32);
			double num3 = Math.Min(num, num2);
			string value;
			if (num3 >= 4.5)
			{
				value = "深浅任务栏上都够清楚。";
			}
			else
			{
				value = ((num3 >= 3.0) ? "勉强能看清，浅色任务栏下会偏淡。" : "太接近任务栏底色，会自动补一点亮度。");
			}
			TrayContrastHint.Text = $"对比度：浅色任务栏 {num:0.0}:1，深色任务栏 {num2:0.0}:1。{value}";
		}
	}

	private static double ContrastRatio(Windows.UI.Color color, int r, int g, int b)
	{
		double val = RelativeLuminance(color.R, color.G, color.B);
		double val2 = RelativeLuminance((byte)r, (byte)g, (byte)b);
		double num = Math.Max(val, val2);
		double num2 = Math.Min(val, val2);
		return (num + 0.05) / (num2 + 0.05);
	}

	private static double RelativeLuminance(byte r, byte g, byte b)
	{
		return 0.2126 * Ch(r) + 0.7152 * Ch(g) + 0.0722 * Ch(b);
		static double Ch(byte v)
		{
			double num = (double)(int)v / 255.0;
			if (!(num <= 0.03928))
			{
				return Math.Pow((num + 0.055) / 1.055, 2.4);
			}
			return num / 12.92;
		}
	}

	private void UpdateTraySwatchSelection(Windows.UI.Color color)
	{
		string b = HexOf(color);
		foreach (Border traySwatch in _traySwatches)
		{
			traySwatch.BorderBrush = new SolidColorBrush(string.Equals(traySwatch.Tag?.ToString(), b, StringComparison.OrdinalIgnoreCase) ? Windows.UI.Color.FromArgb(byte.MaxValue, 0, 120, 212) : Windows.UI.Color.FromArgb(0, 0, 0, 0));
		}
	}

	private void OnAutoStartToggled(object sender, RoutedEventArgs e)
	{
		if (_initializing)
		{
			return;
		}
		AppSettings current = SettingsService.Current;
		bool flag = current.StartHidden;
		if (!AutoStartService.Apply(AutoStartToggle.IsOn, flag))
		{
			_initializing = true;
			AutoStartToggle.IsOn = !AutoStartToggle.IsOn;
			_initializing = false;
			StatusText.Text = "开机启动写注册表失败，可能被安全软件拦下了";
			return;
		}
		if ((AutoStartToggle.IsOn & flag) && !current.TrayEnabled)
		{
			flag = false;
			AutoStartService.Apply(enabled: true, startHidden: false);
		}
		SettingsService.SetAutoStart(AutoStartToggle.IsOn, flag);
		StartModePanel.Opacity = (AutoStartToggle.IsOn ? 1.0 : 0.4);
		StartModePanel.IsHitTestVisible = AutoStartToggle.IsOn;
		UpdateStartModeSelection(flag);
		StatusText.Text = (AutoStartToggle.IsOn ? ("开机启动已打开：" + (flag ? "隐藏窗口启动" : "打开窗口启动")) : "开机启动已关闭");
	}

	private void OnStartModeTapped(object sender, TappedRoutedEventArgs e)
	{
		if (_initializing || !(sender is Border { Tag: string tag }))
		{
			return;
		}
		AppSettings current = SettingsService.Current;
		if (current.AutoStart)
		{
			bool flag = tag == "hidden";
			if (flag && !current.TrayEnabled)
			{
				StatusText.Text = "托盘操作已关闭，隐藏启动后就没有入口了，请先打开托盘";
				return;
			}
			if (!AutoStartService.Apply(enabled: true, flag))
			{
				StatusText.Text = "写入开机启动项失败，可能被安全软件拦下了";
				return;
			}
			SettingsService.SetAutoStart(enabled: true, flag);
			UpdateStartModeSelection(flag);
			StatusText.Text = (flag ? "启动方式：隐藏窗口启动，已保存" : "启动方式：打开窗口启动，已保存");
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/SettingsView.xaml");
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
			SettingsScroll = target.As<ScrollViewer>();
			break;
		case 3:
			StatusText = target.As<TextBlock>();
			break;
		case 4:
			BackupMaintenanceExpander = target.As<Expander>();
			break;
		case 5:
			AboutCard = target.As<Border>();
			break;
		case 6:
			AboutIcon = target.As<Microsoft.UI.Xaml.Controls.Image>();
			break;
		case 7:
			AboutNameText = target.As<TextBlock>();
			break;
		case 8:
			AboutVersionText = target.As<TextBlock>();
			break;
		case 9:
			AboutEnvText = target.As<TextBlock>();
			break;
		case 10:
			AutoStartToggle = target.As<ToggleSwitch>();
			AutoStartToggle.Toggled += OnAutoStartToggled;
			break;
		case 11:
			StartModePanel = target.As<StackPanel>();
			break;
		case 12:
			TileStartHidden = target.As<Border>();
			TileStartHidden.Tapped += OnStartModeTapped;
			break;
		case 13:
			TileStartVisible = target.As<Border>();
			TileStartVisible.Tapped += OnStartModeTapped;
			break;
		case 14:
			BmPanelBackup = target.As<StackPanel>();
			break;
		case 15:
			BmPanelSafety = target.As<StackPanel>();
			break;
		case 16:
			BmPanelMaintenance = target.As<StackPanel>();
			break;
		case 17:
			MaintenanceToggle = target.As<ToggleSwitch>();
			MaintenanceToggle.Toggled += OnMaintenanceToggled;
			break;
		case 18:
			MaintenancePanel = target.As<StackPanel>();
			break;
		case 19:
			MaintenanceIntervalCombo = target.As<ComboBox>();
			MaintenanceIntervalCombo.SelectionChanged += OnMaintenanceIntervalChanged;
			break;
		case 20:
			MaintenanceDnsCheck = target.As<CheckBox>();
			MaintenanceDnsCheck.Click += OnMaintenanceOptionChanged;
			break;
		case 21:
			MaintenanceIconCheck = target.As<CheckBox>();
			MaintenanceIconCheck.Click += OnMaintenanceOptionChanged;
			break;
		case 22:
			MaintenanceRunButton = target.As<Button>();
			MaintenanceRunButton.Click += OnMaintenanceRunClick;
			break;
		case 23:
			MaintenanceLastText = target.As<TextBlock>();
			break;
		case 24:
			SafetyDesc = target.As<TextBlock>();
			break;
		case 25:
			RestorePointToggle = target.As<ToggleSwitch>();
			RestorePointToggle.Toggled += OnRestorePointToggled;
			break;
		case 26:
			ProtectionStatusText = target.As<TextBlock>();
			break;
		case 27:
			SafetyNote = target.As<TextBlock>();
			break;
		case 28:
			RestoreNowButton = target.As<Button>();
			RestoreNowButton.Click += OnRestoreNowClick;
			break;
		case 29:
			ProtectionButton = target.As<Button>();
			ProtectionButton.Click += OnProtectionClick;
			break;
		case 30:
			ExportSettingsButton = target.As<Button>();
			ExportSettingsButton.Click += OnExportSettingsClick;
			break;
		case 31:
			ImportSettingsButton = target.As<Button>();
			ImportSettingsButton.Click += OnImportSettingsClick;
			break;
		case 32:
			BmTabBackup = target.As<ToggleButton>();
			BmTabBackup.Click += OnBmTabClick;
			break;
		case 33:
			BmTabSafety = target.As<ToggleButton>();
			BmTabSafety.Click += OnBmTabClick;
			break;
		case 34:
			BmTabMaintenance = target.As<ToggleButton>();
			BmTabMaintenance.Click += OnBmTabClick;
			break;
		case 35:
			TrayIconCustomToggle = target.As<ToggleSwitch>();
			TrayIconCustomToggle.Toggled += OnTrayIconCustomToggled;
			break;
		case 36:
			TrayIconColorPanel = target.As<StackPanel>();
			break;
		case 37:
			TrayIconPicker = target.As<ColorPicker>();
			TrayIconPicker.ColorChanged += OnTrayIconColorChanged;
			break;
		case 38:
			TrayContrastHint = target.As<TextBlock>();
			break;
		case 39:
			TrayIconSwatchPanel = target.As<StackPanel>();
			break;
		case 40:
			TileLangSimplified = target.As<Border>();
			TileLangSimplified.Tapped += OnLanguageTapped;
			break;
		case 41:
			TileLangTraditional = target.As<Border>();
			TileLangTraditional.Tapped += OnLanguageTapped;
			break;
		case 42:
			TileLangEnglish = target.As<Border>();
			TileLangEnglish.Tapped += OnLanguageTapped;
			break;
		case 43:
			TileWeightNormal = target.As<Border>();
			TileWeightNormal.Tapped += OnWeightTapped;
			break;
		case 44:
			TileWeightMedium = target.As<Border>();
			TileWeightMedium.Tapped += OnWeightTapped;
			break;
		case 45:
			TileWeightBold = target.As<Border>();
			TileWeightBold.Tapped += OnWeightTapped;
			break;
		case 46:
			FontFamilyCombo = target.As<ComboBox>();
			FontFamilyCombo.SelectionChanged += OnFontFamilyChanged;
			break;
		case 47:
			WindowScaleSlider = target.As<Slider>();
			WindowScaleSlider.ValueChanged += OnWindowScaleChanged;
			break;
		case 48:
			WindowScaleText = target.As<TextBlock>();
			break;
		case 49:
			TileThemeLight = target.As<Border>();
			TileThemeLight.Tapped += OnThemeTapped;
			break;
		case 50:
			TileThemeDark = target.As<Border>();
			TileThemeDark.Tapped += OnThemeTapped;
			break;
		case 51:
			TileThemeSystem = target.As<Border>();
			TileThemeSystem.Tapped += OnThemeTapped;
			break;
		case 52:
			CustomTintToggle = target.As<ToggleSwitch>();
			CustomTintToggle.Toggled += OnCustomTintToggled;
			break;
		case 53:
			TintPanel = target.As<StackPanel>();
			break;
		case 54:
			LuminositySlider = target.As<Slider>();
			LuminositySlider.ValueChanged += OnLuminosityChanged;
			break;
		case 55:
			LuminosityText = target.As<TextBlock>();
			break;
		case 56:
			TintOpacitySlider = target.As<Slider>();
			TintOpacitySlider.ValueChanged += OnTintOpacityChanged;
			break;
		case 57:
			TintOpacityText = target.As<TextBlock>();
			break;
		case 58:
			TintPicker = target.As<ColorPicker>();
			TintPicker.ColorChanged += OnTintColorChanged;
			break;
		case 59:
			SwatchPanel = target.As<StackPanel>();
			break;
		case 60:
			TileMica = target.As<Border>();
			TileMica.Tapped += OnMaterialTapped;
			break;
		case 61:
			TileMicaAlt = target.As<Border>();
			TileMicaAlt.Tapped += OnMaterialTapped;
			break;
		case 62:
			TileAcrylic = target.As<Border>();
			TileAcrylic.Tapped += OnMaterialTapped;
			break;
		case 63:
			TileAcrylicThin = target.As<Border>();
			TileAcrylicThin.Tapped += OnMaterialTapped;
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
