using System;
using System.Collections.Generic;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using YingLong.Shell.Backdrops;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

public sealed partial class SettingsView
{
	private Border BuildFsWindowThemeCard()
	{
		AppSettings s = SettingsService.Current;

		StackPanel materialPage = new StackPanel { Spacing = 6.0 };
		(string, string, string?, string)[] materials = new (string, string, string?, string)[4]
		{
			("mica", "云母", "半透明 · 跟随桌面", "\ue7f8"),
			("mica-alt", "云母 Alt", "层叠底色 · 更稳重", "\ue7f8"),
			("acrylic", "亚克力", "强透视 · 色彩更浓", "\ue790"),
			("acrylic-thin", "细亚克力", "轻薄通透 · 最透桌面", "\ue790")
		};
		Grid materialGrid = FsOptionGrid(materials, s.Material, delegate(string key)
		{
			SettingsService.SetMaterial(key);
			Host?.ApplyMaterial(key);
			SetStatus(Localization.Fmt("窗口材质：{0}，已保存", Localization.T(FsMaterialName(key))));
		}, out _);
		materialPage.Children.Add(materialGrid);
		materialPage.Children.Add(RsLabel("材质越轻薄，透出的桌面背景越多。", 11.5, 0.5, wrap: true));

		StackPanel tintPage = new StackPanel { Spacing = 8.0 };
		ToggleButton tintToggle = CreateRsSwitch("自定义窗口着色");
		tintPage.Children.Add(FsRow("窗口着色", "让窗口叠一层自定义色调；色板只是快捷入口，点自定义可以选任意颜色。", tintToggle));
		Slider tintSlider = new Slider { Minimum = 0.0, Maximum = 100.0, StepFrequency = 1.0 };
		TextBlock tintValue = new TextBlock { Text = "0%" };
		Grid tintSliderRow = FsHoverSliderRow("着色不透明度", tintSlider, tintValue, out Action<bool> setTintSliderEnabled);
		Slider lumSlider = new Slider { Minimum = 0.0, Maximum = 100.0, StepFrequency = 1.0 };
		TextBlock lumValue = new TextBlock { Text = "0%" };
		Grid lumSliderRow = FsHoverSliderRow("亮度不透明度", lumSlider, lumValue, out Action<bool> setLumSliderEnabled);
		TextBlock tintLowHint = RsLabel("当前透明度过低，深/浅色底不生效，文字可能看不清。", 11.5, 0.95, semibold: true, wrap: true);
		tintLowHint.Foreground = OfficialTheme.Brush(RsDark, "SystemFillColorCautionBrush", "SystemFillColorCaution");
		tintLowHint.Visibility = Visibility.Collapsed;
		List<Border> tintSwatchList = new List<Border>();
		Color tintInitial = BackdropSettings.ParseColor(s.TintColor, BackdropSettings.DefaultTintColor);
		bool syncing = true;
		void UpdateTintLowHint()
		{
			bool low = tintToggle.IsChecked == true && tintSlider.Value + lumSlider.Value < 15.0;
			tintLowHint.Visibility = (low ? Visibility.Visible : Visibility.Collapsed);
		}
		void SaveTint(string hex, double opacity, double luminosity, bool enabled)
		{
			SettingsService.SetTint(enabled, hex, opacity, luminosity);
			Host?.UpdateTint();
			UpdateTintLowHint();
		}
		FsColorEditor tintEditor = null!;
		void ApplyTintColor(Color color, string status)
		{
			tintEditor.SetValue(color);
			UpdateRsSwatches(tintSwatchList, color);
			if (tintToggle.IsChecked != true)
			{
				syncing = true;
				tintToggle.IsChecked = true;
				syncing = false;
				UpdateRsSwitchVisual(tintToggle);
				setTintSliderEnabled(true);
				setLumSliderEnabled(true);
				if (tintSlider.Value <= 0.0 && lumSlider.Value <= 0.0)
				{
					double seedLum = (RsDark ? 30.0 : 80.0);
					tintSlider.Value = 60.0;
					lumSlider.Value = seedLum;
					tintValue.Text = "60%";
					lumValue.Text = $"{(int)Math.Round(seedLum)}%";
				}
			}
			SaveTint(RsHex(color), tintSlider.Value / 100.0, lumSlider.Value / 100.0, true);
			SetStatus(status);
		}
		tintEditor = FsColorEditorButton(tintInitial, delegate(Color color)
		{
			ApplyTintColor(color, Localization.T("窗口着色已保存"));
		});
		StackPanel tintColorRow = new StackPanel { Orientation = Orientation.Vertical, Spacing = 8.0 };
		StackPanel tintSwatches = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
		foreach (string hex in RsTintSwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				ApplyTintColor(color, Localization.T("窗口着色已保存"));
			}, tintSwatchList);
			tintSwatches.Children.Add(swatch);
		}
		tintColorRow.Children.Add(tintSwatches);
		tintColorRow.Children.Add(tintEditor.Button);
		tintPage.Children.Add(FsRow("颜色", "默认暖色之外，也可以完全自定义。", tintColorRow));
		tintPage.Children.Add(tintSliderRow);
		tintPage.Children.Add(lumSliderRow);
		tintPage.Children.Add(RsLabel("两条滑杆分别控制着色层与亮度层的浓淡，调整后立即生效。", 11.5, 0.5, wrap: true));
		tintPage.Children.Add(tintLowHint);
		tintToggle.IsChecked = s.UseCustomTint;
		UpdateRsSwitchVisual(tintToggle);
		tintSlider.Value = s.TintOpacity * 100.0;
		lumSlider.Value = s.LuminosityOpacity * 100.0;
		tintValue.Text = $"{(int)Math.Round(s.TintOpacity * 100.0)}%";
		lumValue.Text = $"{(int)Math.Round(s.LuminosityOpacity * 100.0)}%";
		UpdateRsSwatches(tintSwatchList, tintInitial);
		setTintSliderEnabled(s.UseCustomTint);
		setLumSliderEnabled(s.UseCustomTint);
		syncing = false;
		UpdateTintLowHint();
		tintToggle.Checked += delegate
		{
			if (!syncing)
			{
				UpdateRsSwitchVisual(tintToggle);
				setTintSliderEnabled(true);
				setLumSliderEnabled(true);
				bool seeded = tintSlider.Value <= 0.0 && lumSlider.Value <= 0.0;
				double seedLum = (RsDark ? 30.0 : 80.0);
				if (seeded)
				{
					Color seedColor = (RsDark ? Color.FromArgb(255, 32, 32, 32) : Color.FromArgb(255, 255, 255, 255));
					syncing = true;
					tintEditor.SetValue(seedColor);
					UpdateRsSwatches(tintSwatchList, seedColor);
					tintSlider.Value = 60.0;
					lumSlider.Value = seedLum;
					tintValue.Text = "60%";
					lumValue.Text = $"{(int)Math.Round(seedLum)}%";
					syncing = false;
				}
				SaveTint(RsHex(tintEditor.Value), tintSlider.Value / 100.0, lumSlider.Value / 100.0, true);
				SetStatus(seeded ? Localization.Fmt("已开启自定义着色：着色 {0}%、亮度 {1}%", 60, (int)Math.Round(seedLum)) : Localization.T("自定义窗口着色已开启"));
			}
		};
		tintToggle.Unchecked += delegate
		{
			if (!syncing)
			{
				UpdateRsSwitchVisual(tintToggle);
				setTintSliderEnabled(false);
				setLumSliderEnabled(false);
				SaveTint(RsHex(tintEditor.Value), tintSlider.Value / 100.0, lumSlider.Value / 100.0, false);
				SetStatus(Localization.T("自定义窗口着色已关闭"));
			}
		};
		tintSlider.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			tintValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!syncing)
			{
				SaveTint(RsHex(tintEditor.Value), args.NewValue / 100.0, lumSlider.Value / 100.0, tintToggle.IsChecked == true);
				SetStatus(Localization.Fmt("着色不透明度 {0}%，已保存", (int)Math.Round(args.NewValue)));
			}
		};
		lumSlider.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			lumValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!syncing)
			{
				SaveTint(RsHex(tintEditor.Value), tintSlider.Value / 100.0, args.NewValue / 100.0, tintToggle.IsChecked == true);
				SetStatus(Localization.Fmt("亮度不透明度 {0}%，已保存", (int)Math.Round(args.NewValue)));
			}
		};

		StackPanel trayPage = new StackPanel { Spacing = 8.0 };
		ToggleButton trayToggle = CreateRsSwitch("自定义托盘图标颜色");
		trayPage.Children.Add(FsRow("托盘图标颜色", "关闭时跟随任务栏自动适配明暗；开启后可以用任意颜色。", trayToggle));
		List<Border> traySwatchList = new List<Border>();
		Color trayInitial = FsParseColor(s.TrayIconColor, Color.FromArgb(255, 27, 27, 31));
		bool traySync = true;
		TextBlock trayHint = RsLabel("", 11.5, 0.58, wrap: true);
		void UpdateTrayHint(Color color)
		{
			double lightRatio = ContrastRatio(color, 243, 243, 243);
			double darkRatio = ContrastRatio(color, 32, 32, 32);
			double minRatio = Math.Min(lightRatio, darkRatio);
			string verdict;
			if (minRatio >= 4.5)
			{
				verdict = Localization.T("深浅任务栏上都够清楚。");
			}
			else if (minRatio >= 3.0)
			{
				verdict = Localization.T("勉强能看清，浅色任务栏下会偏淡。");
			}
			else
			{
				verdict = Localization.T("太接近任务栏底色，会自动补一点亮度。");
			}
			trayHint.Text = Localization.Fmt("对比度：浅色任务栏 {0:0.0}:1，深色任务栏 {1:0.0}:1。{2}", lightRatio, darkRatio, verdict);
		}
		StackPanel trayColorRow = new StackPanel { Orientation = Orientation.Vertical, Spacing = 8.0 };
		StackPanel traySwatches = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
		FsColorEditor trayEditor = null!;
		void SaveTray()
		{
			SettingsService.SetTrayIconColor(trayToggle.IsChecked == true, RsHex(trayEditor.Value));
			Host?.ApplyTrayIcons();
		}
		void ApplyTrayColor(Color color, string status)
		{
			trayEditor.SetValue(color);
			UpdateRsSwatches(traySwatchList, color);
			UpdateTrayHint(color);
			if (trayToggle.IsChecked != true)
			{
				traySync = true;
				trayToggle.IsChecked = true;
				traySync = false;
				UpdateRsSwitchVisual(trayToggle);
			}
			SaveTray();
			SetStatus(status);
		}
		trayEditor = FsColorEditorButton(trayInitial, delegate(Color color)
		{
			ApplyTrayColor(color, Localization.T("托盘图标颜色已保存"));
		});
		foreach (string hex in RsTraySwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				ApplyTrayColor(color, Localization.T("托盘图标颜色已保存"));
			}, traySwatchList);
			traySwatches.Children.Add(swatch);
		}
		trayColorRow.Children.Add(traySwatches);
		trayColorRow.Children.Add(trayEditor.Button);
		trayPage.Children.Add(FsRow("颜色", "色板只是快捷入口，自定义颜色不限制范围。", trayColorRow));
		trayPage.Children.Add(FsRow("对比度提示", null, trayHint, 210.0));
		trayToggle.IsChecked = s.TrayIconCustomColor;
		UpdateRsSwitchVisual(trayToggle);
		UpdateRsSwatches(traySwatchList, trayInitial);
		UpdateTrayHint(trayInitial);
		traySync = false;
		trayToggle.Checked += delegate
		{
			if (!traySync)
			{
				UpdateRsSwitchVisual(trayToggle);
				SaveTray();
				SetStatus(Localization.T("自定义托盘图标颜色已开启"));
			}
		};
		trayToggle.Unchecked += delegate
		{
			if (!traySync)
			{
				UpdateRsSwitchVisual(trayToggle);
				SaveTray();
				SetStatus(Localization.T("托盘图标颜色已改为跟随任务栏"));
			}
		};

		StackPanel appearancePage = new StackPanel { Spacing = 8.0 };
		(string, string, string?, string)[] themes = new (string, string, string?, string)[3]
		{
			("light", "浅色", null, "\ue706"),
			("dark", "深色", null, "\ue708"),
			("system", "跟随系统", null, "\ue770")
		};
		Grid themeGrid = FsOptionGrid(themes, s.Theme, delegate(string key)
		{
			SettingsService.SetTheme(key);
			Host?.ApplyAppearance();
			DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, delegate
			{
				if (_fsBuilt)
				{
					RebuildFinalSettings();
				}
				SetStatus(Localization.T("外观主题已保存"));
			});
		}, out _);
		appearancePage.Children.Add(FsRow("外观模式", "决定界面文字、控件和窗口底色的明暗。", themeGrid));
		Slider scaleSlider = new Slider { Minimum = 80.0, Maximum = 130.0, StepFrequency = 5.0 };
		TextBlock scaleValue = new TextBlock { Text = "100%" };
		Grid scaleRow = FsHoverSliderRow("", scaleSlider, scaleValue, out _);
		scaleSlider.Value = Math.Round(SettingsService.Current.WindowScale * 100.0);
		scaleValue.Text = $"{(int)Math.Round(scaleSlider.Value)}%";
		bool scaleSync = true;
		scaleSync = false;
		scaleSlider.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			scaleValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!scaleSync)
			{
				SettingsService.SetWindowScale(args.NewValue / 100.0);
				Host?.ApplyWindowScale();
				SetStatus(Localization.Fmt("窗口尺寸 {0}%，已保存", (int)Math.Round(args.NewValue)));
			}
		};
		appearancePage.Children.Add(FsRow("窗口尺寸比例", "让整个窗口在 80%–130% 之间缩放，适合小屏幕或高分屏。", scaleRow));

		StackPanel themePage = new StackPanel { Spacing = 8.0 };
		List<Border> accentSwatches = new List<Border>();
		Color accentInitial = FsParseColor(SettingsService.AccentColor, Color.FromArgb(255, 217, 178, 108));
		FsColorEditor accentEditor = null!;
		void ApplyAccentColor(Color color)
		{
			accentEditor.SetValue(color);
			UpdateRsSwatches(accentSwatches, color);
			SettingsService.SetAccentColor(RsHex(color));
			Host?.ApplyThemeAccent();
			SetStatus(Localization.T("主题颜色已保存"));
			DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, delegate
			{
				if (_fsBuilt)
				{
					RebuildFinalSettings();
				}
			});
		}
		accentEditor = FsColorEditorButton(accentInitial, delegate(Color color)
		{
			ApplyAccentColor(color);
		});
		StackPanel accentRow = new StackPanel { Orientation = Orientation.Vertical, Spacing = 8.0 };
		StackPanel accentPresetRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
		string[] accentPresets = { "#D9B26C", "#2F7FD1", "#2DA38C", "#7B61C9", "#E38B3D", "#D85C8A" };
		foreach (string hex in accentPresets)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				ApplyAccentColor(color);
			}, accentSwatches);
			accentPresetRow.Children.Add(swatch);
		}
		accentRow.Children.Add(accentPresetRow);
		accentRow.Children.Add(accentEditor.Button);
		UpdateRsSwatches(accentSwatches, accentInitial);
		themePage.Children.Add(FsRow("主题颜色", "作用于导航选中、文字高亮、按钮、开关、滑杆和拖拽指示等强调色；不影响警告红与正常绿。色板只是快捷入口，自定义颜色完全开放。", accentRow));

		StackPanel body = FsTabStrip("window-theme",
			new[] { "窗口材质", "窗口着色", "托盘图标颜色", "外观", "主题" },
			new[] { materialPage, tintPage, trayPage, appearancePage, themePage });
		string summary = $"{Localization.T(FsMaterialName(s.Material))} · {Localization.T(FsThemeName(s.Theme))} · {Localization.T("主题色")} {SettingsService.AccentColor}";
		return FsOuterCard("窗口与主题", summary, body);
	}

	private Border BuildFsNavCard()
	{
		AppSettings s = SettingsService.Current;

		StackPanel navPage = new StackPanel { Spacing = 8.0 };
		(string, string, string?, string)[] placements = new (string, string, string?, string)[3]
		{
			("left", "左侧竖排", null, "\ue8a9"),
			("top", "顶部横排", null, "\ue8a9"),
			("menu", "菜单栏", null, "\ue700")
		};
		Grid placementGrid = FsOptionGrid(placements, s.NavPlacement, delegate(string key)
		{
			SettingsService.SetNavPlacement(key);
			Host?.ApplyNavPlacement();
			SetStatus(Localization.T("导航栏布局已保存"));
		}, out _);
		navPage.Children.Add(FsRow("导航栏", "选择主导航放在窗口的哪个位置。", placementGrid, 190.0));

		StackPanel sizePage = new StackPanel { Spacing = 8.0 };
		(string, string, string?, string)[] sizes = new (string, string, string?, string)[3]
		{
			("standard", "标准", null, "\ue8a9"),
			("large", "加大", null, "\ue8a9"),
			("custom", "自定义", null, "\ue8a9")
		};
		Border? customNavRow = null;
		Slider navCustom = new Slider { Minimum = 100.0, Maximum = 250.0, StepFrequency = 5.0 };
		TextBlock navCustomValue = new TextBlock { Text = "130%" };
		Action<bool> setNavCustomInteractive = null!;
		Grid navCustomRow = FsHoverSliderRow("自定义大小", navCustom, navCustomValue, out setNavCustomInteractive);
		customNavRow = new Border
		{
			Visibility = Visibility.Collapsed,
			Child = navCustomRow,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		bool navSync = true;
		Action<string>? updateSize = null;
		Grid sizeGrid = FsOptionGrid(sizes, s.NavSize, delegate(string key)
		{
			SettingsService.SetNavSize(key);
			Host?.ApplyNavSize();
			if (customNavRow != null)
			{
				customNavRow.Visibility = ((key == "custom") ? Visibility.Visible : Visibility.Collapsed);
			}
			SetStatus(Localization.T("导航尺寸已保存"));
		}, out updateSize);
		navCustom.Value = Math.Round(SettingsService.NavCustomScale * 100.0);
		navCustomValue.Text = $"{(int)Math.Round(navCustom.Value)}%";
		navCustomRow.Visibility = ((SettingsService.NavSize == "custom") ? Visibility.Visible : Visibility.Collapsed);
		navSync = false;
		navCustom.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			navCustomValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!navSync)
			{
				SettingsService.SetNavCustomScale(args.NewValue / 100.0);
				if (SettingsService.NavSize == "custom")
				{
					Host?.ApplyNavSize();
				}
				SetStatus(Localization.Fmt("导航尺寸：自定义 {0}%，已保存", (int)Math.Round(args.NewValue)));
			}
		};
		sizePage.Children.Add(FsRow("导航尺寸", "只影响导航栏的尺寸、字号和间距，三种布局通用。", sizeGrid, 190.0));
		sizePage.Children.Add(customNavRow);

		StackPanel orderPage = new StackPanel { Spacing = 8.0 };
		orderPage.Children.Add(RsLabel("在顶部导航或分组子页签上按住任意一项拖动，插入线会标出落点；松手即保存。设置齿轮固定不参与排序，托盘菜单也不参与。按 Esc 或拖出导航区域可以取消。", 12.0, 0.62, wrap: true));
		Button resetOrder = FsTextButton("恢复默认顺序");
		resetOrder.HorizontalAlignment = HorizontalAlignment.Left;
		resetOrder.Click += delegate
		{
			SettingsService.ResetCustomOrders();
			Host?.ApplyCustomOrder();
			SetStatus(Localization.T("导航项与分组页签顺序已恢复默认"));
		};
		orderPage.Children.Add(resetOrder);

		StackPanel body = FsTabStrip("nav",
			new[] { "导航布局", "导航尺寸", "导航排序" },
			new[] { navPage, sizePage, orderPage });
		return FsOuterCard("导航与排序", Localization.Fmt("{0} · 支持拖动排序", Localization.T(FsPlacementName(s.NavPlacement))), body);
	}

	private Border BuildFsTextCard()
	{
		AppSettings s = SettingsService.Current;

		StackPanel fontPage = new StackPanel { Spacing = 8.0 };
		ComboBox fontCombo = new ComboBox { Width = ((Localization.Current == UiLanguage.English) ? 360.0 : 280.0), HorizontalAlignment = HorizontalAlignment.Left };
		List<string> fontKeys = new List<string> { string.Empty };
		fontCombo.Items.Add(Localization.T("系统默认（微软雅黑 / Segoe UI）"));
		foreach (string key in _fontKeys)
		{
			if (!string.IsNullOrEmpty(key))
			{
				fontKeys.Add(key);
				fontCombo.Items.Add(key);
			}
		}
		int selectedFont = fontKeys.FindIndex((string k) => string.Equals(k, s.FontFamily, StringComparison.OrdinalIgnoreCase));
		fontCombo.SelectedIndex = ((selectedFont >= 0) ? selectedFont : 0);
		fontCombo.SelectionChanged += delegate
		{
			if (fontCombo.SelectedIndex >= 0 && fontCombo.SelectedIndex < fontKeys.Count)
			{
				string key = fontKeys[fontCombo.SelectedIndex];
				SettingsService.SetTypography(key, SettingsService.Current.FontWeightLevel);
				Host?.ApplyTypography();
				SetStatus(key.Length == 0 ? Localization.T("界面字体：跟随系统，已保存") : Localization.Fmt("界面字体：{0}，已保存", key));
			}
		};
		fontPage.Children.Add(FsRow("界面字体", "只影响界面文字；图标继续使用各自的内置图标字体。", fontCombo));
		(string, string, string?, string)[] weights = new (string, string, string?, string)[3]
		{
			("normal", "常规", null, "\ue8d2"),
			("medium", "中等", null, "\ue8d2"),
			("bold", "加粗", null, "\ue8d2")
		};
		Grid weightGrid = FsOptionGrid(weights, s.FontWeightLevel, delegate(string key)
		{
			SettingsService.SetTypography(SettingsService.Current.FontFamily, key);
			Host?.ApplyTypography();
			SetStatus(Localization.T("字体加粗已保存"));
		}, out _);
		fontPage.Children.Add(FsRow("字体加粗", "常规最清爽；中等与加粗会同时加粗标题和正文。", weightGrid));

		StackPanel colorPage = new StackPanel { Spacing = 8.0 };
		ToggleButton fontToggle = CreateRsSwitch("自定义字体颜色");
		colorPage.Children.Add(FsRow("字体颜色", "遇到看不清文字时可打开自定义颜色；品牌标识、导航图标、强调色和危险色保持原样。", fontToggle));
		List<Border> fontSwatchList = new List<Border>();
		Color fontInitial = FsParseColor(s.FontColor, Color.FromArgb(255, 255, 255, 255));
		bool fontSync = true;
		StackPanel fontColorRow = new StackPanel { Orientation = Orientation.Vertical, Spacing = 8.0 };
		StackPanel fontSwatches = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0 };
		FsColorEditor fontEditor = null!;
		void SaveFont()
		{
			SettingsService.SetFontColor(fontToggle.IsChecked == true, RsHex(fontEditor.Value));
			Host?.ApplyFontColor();
		}
		void ApplyFontColor(Color color, string status)
		{
			fontEditor.SetValue(color);
			UpdateRsSwatches(fontSwatchList, color);
			if (fontToggle.IsChecked != true)
			{
				fontSync = true;
				fontToggle.IsChecked = true;
				fontSync = false;
				UpdateRsSwitchVisual(fontToggle);
			}
			SaveFont();
			SetStatus(status);
		}
		fontEditor = FsColorEditorButton(fontInitial, delegate(Color color)
		{
			ApplyFontColor(color, Localization.T("字体颜色已保存"));
		});
		foreach (string hex in RsFontSwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				ApplyFontColor(color, Localization.T("字体颜色已保存"));
			}, fontSwatchList);
			fontSwatches.Children.Add(swatch);
		}
		fontColorRow.Children.Add(fontSwatches);
		fontColorRow.Children.Add(fontEditor.Button);
		colorPage.Children.Add(FsRow("颜色", "色板只是快捷入口，自定义颜色不限制范围。", fontColorRow));
		fontToggle.IsChecked = s.UseCustomFontColor;
		UpdateRsSwitchVisual(fontToggle);
		UpdateRsSwatches(fontSwatchList, fontInitial);
		fontSync = false;
		fontToggle.Checked += delegate
		{
			if (!fontSync)
			{
				UpdateRsSwitchVisual(fontToggle);
				SaveFont();
				SetStatus(Localization.T("自定义字体颜色已开启"));
			}
		};
		fontToggle.Unchecked += delegate
		{
			if (!fontSync)
			{
				UpdateRsSwitchVisual(fontToggle);
				SaveFont();
				SetStatus(Localization.T("字体颜色已恢复默认"));
			}
		};

		StackPanel langPage = new StackPanel { Spacing = 8.0 };
		(string, string, string?, string)[] langs = new (string, string, string?, string)[3]
		{
			("zh-Hans", "简体中文", null, "\ue774"),
			("zh-Hant", "繁體中文", null, "\ue774"),
			("en-US", "English", null, "\ue774")
		};
		Grid langGrid = FsOptionGrid(langs, s.Language, delegate(string key)
		{
			if (string.Equals(key, SettingsService.Current.Language, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			SettingsService.SetLanguage(key);
			UiLanguage language = Localization.Parse(key);
			Host?.ApplyLanguage(language);
			SetStatus(Localization.T("界面语言已切换"));
		}, out _);
		langPage.Children.Add(FsRow("界面语言", "切换后菜单、导航与设置文字会立即更新。", langGrid));

		StackPanel body = FsTabStrip("text",
			new[] { "字体与加粗", "字体颜色", "界面语言" },
			new[] { fontPage, colorPage, langPage });
		return FsOuterCard("文字与语言", "界面字体 · 字体颜色 · 界面语言", body);
	}
}