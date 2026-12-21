using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using Windows.UI;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class HubPageView : UserControl, IComponentConnector
{
	private sealed class HubTab
	{
		public string LabelKey { get; }

		public int DefaultIndex { get; }

		public Func<FrameworkElement> Factory { get; }

		public Button Button { get; set; } = null!;

		public FrameworkElement Container { get; set; } = null!;

		public TextBlock Label { get; set; } = null!;

		public Border Underline { get; set; } = null!;

		public FrameworkElement? Page { get; set; }

		public HubTab(string labelKey, int defaultIndex, Func<FrameworkElement> factory)
		{
			LabelKey = labelKey;
			DefaultIndex = defaultIndex;
			Factory = factory;
		}
	}

	private readonly List<HubTab> _tabs = new List<HubTab>();

	private string _titleKey = string.Empty;

	private string _captionKey = string.Empty;

	private string _selectedKey = string.Empty;

	private int _selected = -1;

	private TextBlock? _groupLabel;

	private Border? _tabBarHost;

	private FrameworkElement? _dragHint;

	private ReorderDrag? _drag;

	private Brush _primaryBrush = new SolidColorBrush(Microsoft.UI.Colors.Transparent);

	private Brush _mutedBrush = new SolidColorBrush(Microsoft.UI.Colors.Transparent);

	private bool _layoutBuilt;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ContentControl PageHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel TabBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock CaptionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	internal int SelectedIndex => (_selected >= 0 && _selected < _tabs.Count) ? _tabs[_selected].DefaultIndex : -1;

	internal event Action<int>? TabChanged;

	public HubPageView()
	{
		InitializeComponent();
		BuildRedesignedLayout();
		ActualThemeChanged += (FrameworkElement _, object _) => UpdateTabVisuals();
	}

	private static Brush GoldBrush(bool dark)
	{
		return ThemeService.AccentBrush(!dark);
	}

	private void BuildRedesignedLayout()
	{
		if (_layoutBuilt)
		{
			return;
		}
		_layoutBuilt = true;
		TitleText = new TextBlock
		{
			FontSize = 28.0,
			FontWeight = FontWeights.SemiBold,
			Margin = new Thickness(0.0, 0.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap
		};
		CaptionText = new TextBlock
		{
			FontSize = 13.0,
			Opacity = 0.68,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap
		};
		TabBar = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 22.0,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Bottom
		};
		PageHost = new ContentControl
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0),
			HorizontalContentAlignment = HorizontalAlignment.Stretch,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch
		};
		_groupLabel = new TextBlock
		{
			FontSize = 12.5,
			Opacity = 0.58,
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
		};
		_dragHint = BuildDragHint();
		_dragHint.Visibility = Visibility.Collapsed;
		Grid tabHeader = new Grid
		{
			ColumnSpacing = 12.0
		};
		tabHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		tabHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Grid.SetColumn(TabBar, 0);
		tabHeader.Children.Add(TabBar);
		Grid.SetColumn(_dragHint, 1);
		_dragHint.VerticalAlignment = VerticalAlignment.Bottom;
		_dragHint.Margin = new Thickness(0.0, 0.0, 2.0, 7.0);
		tabHeader.Children.Add(_dragHint);
		_tabBarHost = new Border
		{
			BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0),
			Padding = new Thickness(0.0, 0.0, 0.0, 4.0),
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Child = tabHeader
		};
		_drag = new ReorderDrag(TabBar, null, CreateProxy, OnTabsDropped);
		Grid grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });
		Grid.SetRow(_groupLabel, 0);
		grid.Children.Add(_groupLabel);
		Grid.SetRow(TitleText, 1);
		grid.Children.Add(TitleText);
		Grid.SetRow(_tabBarHost, 2);
		grid.Children.Add(_tabBarHost);
		Grid.SetRow(CaptionText, 3);
		grid.Children.Add(CaptionText);
		Grid.SetRow(PageHost, 4);
		grid.Children.Add(PageHost);
		Content = grid;
	}

	private static FrameworkElement BuildDragHint()
	{
		StackPanel panel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 5.0,
			Opacity = 0.48
		};
		panel.Children.Add(new TextBlock
		{
			Text = "\u22ee\u22ee",
			FontSize = 12.0,
			Opacity = 0.85,
			VerticalAlignment = VerticalAlignment.Center
		});
		panel.Children.Add(new TextBlock
		{
			Text = Localization.T("按住页签可拖动排序"),
			FontSize = 11.5,
			VerticalAlignment = VerticalAlignment.Center
		});
		return panel;
	}

	private FrameworkElement CreateProxy(string key)
	{
		return new TextBlock
		{
			Text = Localization.T(key),
			FontSize = 14.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = OfficialTheme.Brush(ActualTheme == ElementTheme.Dark, "TextFillColorPrimaryBrush", "TextFillColorPrimary")
		};
	}

	internal void Setup(string titleKey, string captionKey, int selected, params (string LabelKey, Func<FrameworkElement> Factory)[] tabs)
	{
		_titleKey = titleKey;
		_captionKey = captionKey;
		_tabs.Clear();
		_selected = -1;
		_selectedKey = string.Empty;
		PageHost.Content = null;
		List<HubTab> ordered = new List<HubTab>();
		for (int i = 0; i < tabs.Length; i++)
		{
			ordered.Add(new HubTab(tabs[i].LabelKey, i, tabs[i].Factory));
		}
		IReadOnlyList<string> savedOrder = SettingsService.GetHubTabOrder(titleKey);
		if (savedOrder.Count > 0)
		{
			ordered = ordered.OrderBy(delegate(HubTab item)
			{
				int index = -1;
				for (int j = 0; j < savedOrder.Count; j++)
				{
					if (savedOrder[j] == item.LabelKey)
					{
						index = j;
						break;
					}
				}
				return (index < 0) ? int.MaxValue : index;
			}).ToList();
		}
		_tabs.AddRange(ordered);
		RebuildTabBar();
		RefreshLanguage();
		int display = _tabs.FindIndex((HubTab t) => t.DefaultIndex == selected);
		SelectDisplay((display >= 0) ? display : 0);
	}

	private void RebuildTabBar()
	{
		TabBar.Children.Clear();
		_drag?.Reset();
		if (_drag == null)
		{
			_drag = new ReorderDrag(TabBar, null, CreateProxy, OnTabsDropped);
		}
		foreach (HubTab tab in _tabs)
		{
			TextBlock label = new TextBlock
			{
				Text = Localization.T(tab.LabelKey),
				FontSize = 14.0,
				FontWeight = FontWeights.SemiBold,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			Border underline = new Border
			{
				Height = 2.0,
				Margin = new Thickness(4.0, 0.0, 4.0, 0.0),
				HorizontalAlignment = HorizontalAlignment.Stretch,
				CornerRadius = new CornerRadius(1.0),
				Visibility = Visibility.Collapsed,
				IsHitTestVisible = false,
				UseLayoutRounding = true
			};
			Button button = CreateFlatTabButton(label);
			StackPanel container = new StackPanel
			{
				Orientation = Orientation.Vertical,
				Spacing = 4.0,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Bottom
			};
			container.Children.Add(button);
			container.Children.Add(underline);
			tab.Button = button;
			tab.Label = label;
			tab.Underline = underline;
			tab.Container = container;
			button.Tag = tab;
			button.Click += OnTabClick;
			TabBar.Children.Add(container);
			_drag.Attach(tab.LabelKey, button, container, allowDrag: _tabs.Count > 1);
		}
		if (_dragHint != null)
		{
			_dragHint.Visibility = (_tabs.Count > 1) ? Visibility.Visible : Visibility.Collapsed;
		}
		UpdateTabVisuals();
	}

	private static Button CreateFlatTabButton(TextBlock label)
	{
		Button button = new Button
		{
			Content = label,
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			BorderThickness = new Thickness(0.0),
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(4.0, 7.0, 4.0, 3.0),
			HorizontalContentAlignment = HorizontalAlignment.Center,
			VerticalContentAlignment = VerticalAlignment.Center,
			MinWidth = 0.0,
			MinHeight = 0.0
		};
		button.Resources["ButtonBackground"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		button.Resources["ButtonBorderBrush"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		button.Resources["ButtonBorderBrushPointerOver"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		button.Resources["ButtonBorderBrushPressed"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		return button;
	}

	private void OnTabsDropped(List<string> keys)
	{
		SettingsService.SetHubTabOrder(_titleKey, keys);
		List<HubTab> reordered = new List<HubTab>();
		foreach (string key in keys)
		{
			HubTab? found = _tabs.FirstOrDefault((HubTab t) => t.LabelKey == key);
			if (found != null)
			{
				reordered.Add(found);
			}
		}
		foreach (HubTab tab in _tabs)
		{
			if (!reordered.Contains(tab))
			{
				reordered.Add(tab);
			}
		}
		_tabs.Clear();
		_tabs.AddRange(reordered);
		string selectedKey = _selectedKey;
		RebuildTabBar();
		int display = _tabs.FindIndex((HubTab t) => t.LabelKey == selectedKey);
		if (display < 0)
		{
			display = 0;
		}
		_selected = -1;
		SelectDisplay(display);
	}

	internal void RefreshLanguage()
	{
		if (_groupLabel != null)
		{
			_groupLabel.Text = Localization.T(_titleKey);
		}
		TitleText.Text = (_selected >= 0 && _selected < _tabs.Count) ? Localization.T(_tabs[_selected].LabelKey) : Localization.T(_titleKey);
		string caption = Localization.T(_captionKey);
		CaptionText.Text = caption;
		CaptionText.Visibility = ((caption.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
		foreach (HubTab tab in _tabs)
		{
			if (tab.Label != null)
			{
				tab.Label.Text = Localization.T(tab.LabelKey);
			}
		}
		if (_dragHint is StackPanel hintPanel && hintPanel.Children.Count > 1 && hintPanel.Children[1] is TextBlock hintText)
		{
			hintText.Text = Localization.T("按住页签可拖动排序");
		}
	}

	internal void Select(int index)
	{
		if (_tabs.Count == 0)
		{
			return;
		}
		int display = _tabs.FindIndex((HubTab tab) => tab.DefaultIndex == index);
		if (display < 0)
		{
			display = Math.Clamp(index, 0, _tabs.Count - 1);
		}
		SelectDisplay(display);
	}

	private void SelectDisplay(int display)
	{
		if (_tabs.Count == 0)
		{
			return;
		}
		display = Math.Clamp(display, 0, _tabs.Count - 1);
		HubTab hubTab = _tabs[display];
		if (hubTab.Page == null)
		{
			hubTab.Page = hubTab.Factory();
		}
		PageHost.Content = hubTab.Page;
		bool changed = _selected != display;
		_selected = display;
		_selectedKey = hubTab.LabelKey;
		TitleText.Text = Localization.T(hubTab.LabelKey);
		UpdateTabVisuals();
		if (changed && hubTab.Page is FrameworkElement hubContent)
		{
			FluentMotion.FadeSlideIn(hubContent, 8.0, 160.0);
		}
		if (changed)
		{
			TabChanged?.Invoke(hubTab.DefaultIndex);
		}
	}

	private void UpdateTabVisuals()
	{
		bool dark = ActualTheme == ElementTheme.Dark;
		Brush gold = GoldBrush(dark);
		_primaryBrush = OfficialTheme.Brush(dark, "TextFillColorPrimaryBrush", "TextFillColorPrimary");
		_mutedBrush = OfficialTheme.Brush(dark, "TextFillColorSecondaryBrush", "TextFillColorSecondary");
		Brush transparent = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		Brush hover = OfficialTheme.Brush(dark, "SubtleFillColorSecondaryBrush", "SubtleFillColorSecondary");
		Brush pressed = OfficialTheme.Brush(dark, "SubtleFillColorTertiaryBrush", "SubtleFillColorTertiary");
		if (_tabBarHost != null)
		{
			_tabBarHost.BorderBrush = OfficialTheme.Brush(dark, "DividerStrokeColorDefaultBrush", "DividerStrokeColorDefault");
		}
		for (int i = 0; i < _tabs.Count; i++)
		{
			HubTab tab = _tabs[i];
			bool selected = i == _selected;
			tab.Label.Foreground = (selected ? gold : _mutedBrush);
			tab.Label.Tag = (selected ? "yl-accent" : null);
			tab.Underline.Background = gold;
			tab.Underline.Visibility = (selected ? Visibility.Visible : Visibility.Collapsed);
			tab.Button.Background = transparent;
			tab.Button.Resources["ButtonBackground"] = transparent;
			tab.Button.Resources["ButtonBackgroundPointerOver"] = hover;
			tab.Button.Resources["ButtonBackgroundPressed"] = pressed;
			tab.Button.Resources["ButtonBackgroundDisabled"] = transparent;
			tab.Button.Resources["ButtonBorderBrush"] = transparent;
			tab.Button.Resources["ButtonBorderBrushPointerOver"] = transparent;
			tab.Button.Resources["ButtonBorderBrushPressed"] = transparent;
		}
		if (SettingsService.UseCustomFontColor)
		{
			TypographyService.ApplyTextColor(this);
		}
	}

	private void OnTabClick(object sender, RoutedEventArgs e)
	{
		if (_drag != null && _drag.ConsumeSuppressedClick())
		{
			return;
		}
		if (sender is Button { Tag: HubTab tab })
		{
			int index = _tabs.IndexOf(tab);
			if (index >= 0)
			{
				SelectDisplay(index);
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
			Uri resourceLocator = new Uri("ms-appx:///Views/HubPageView.xaml");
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
			PageHost = target.As<ContentControl>();
			break;
		case 3:
			TabBar = target.As<StackPanel>();
			break;
		case 4:
			TitleText = target.As<TextBlock>();
			break;
		case 5:
			CaptionText = target.As<TextBlock>();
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