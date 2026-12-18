using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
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

		public Func<FrameworkElement> Factory { get; }

		public Button Button { get; }

		public TextBlock Label { get; }

		public Border Underline { get; }

		public FrameworkElement? Page { get; set; }

		public HubTab(string labelKey, Func<FrameworkElement> factory, Button button, TextBlock label, Border underline)
		{
			LabelKey = labelKey;
			Factory = factory;
			Button = button;
			Label = label;
			Underline = underline;
		}
	}

	private readonly List<HubTab> _tabs = new List<HubTab>();

	private string _titleKey = string.Empty;

	private string _captionKey = string.Empty;

	private int _selected = -1;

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

	internal int SelectedIndex => _selected;

	internal event Action<int>? TabChanged;

	public HubPageView()
	{
		InitializeComponent();
		ActualThemeChanged += (FrameworkElement _, object _) => UpdateTabVisuals();
	}

	internal void Setup(string titleKey, string captionKey, int selected, params (string LabelKey, Func<FrameworkElement> Factory)[] tabs)
	{
		_titleKey = titleKey;
		_captionKey = captionKey;
		_tabs.Clear();
		TabBar.Children.Clear();
		for (int i = 0; i < tabs.Length; i++)
		{
			(string LabelKey, Func<FrameworkElement> Factory) tuple = tabs[i];
			string item = tuple.LabelKey;
			Func<FrameworkElement> item2 = tuple.Factory;
			Grid content = new Grid();
			content.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Star)
			});
			content.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			TextBlock label = new TextBlock
			{
				Text = Localization.T(item),
				FontSize = 13.5,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			content.Children.Add(label);
			Border underline = new Border
			{
				Height = 2.0,
				Width = 18.0,
				CornerRadius = new CornerRadius(1.0),
				Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Bottom,
				Visibility = Visibility.Collapsed,
				IsHitTestVisible = false
			};
			Grid.SetRow(underline, 1);
			content.Children.Add(underline);
			Button button = new Button
			{
				Content = content,
				Tag = _tabs.Count,
				Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
				BorderThickness = new Thickness(0.0),
				CornerRadius = new CornerRadius(4.0),
				Padding = new Thickness(10.0, 6.0, 10.0, 5.0),
				HorizontalContentAlignment = HorizontalAlignment.Center,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			button.Click += OnTabClick;
			TabBar.Children.Add(button);
			_tabs.Add(new HubTab(item, item2, button, label, underline));
		}
		RefreshLanguage();
		Select(selected);
	}

	internal void RefreshLanguage()
	{
		TitleText.Text = Localization.T(_titleKey);
		string text = Localization.T(_captionKey);
		CaptionText.Text = text;
		CaptionText.Visibility = ((text.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
		foreach (HubTab tab in _tabs)
		{
			tab.Label.Text = Localization.T(tab.LabelKey);
		}
	}

	internal void Select(int index)
	{
		if (_tabs.Count == 0)
		{
			return;
		}
		index = Math.Clamp(index, 0, _tabs.Count - 1);
		HubTab hubTab = _tabs[index];
		if ((object)hubTab.Page == null)
		{
			hubTab.Page = hubTab.Factory();
		}
		PageHost.Content = hubTab.Page;
		bool flag = _selected != index;
		_selected = index;
		UpdateTabVisuals();
		if (flag)
		{
			TabChanged?.Invoke(index);
		}
	}

	private void UpdateTabVisuals()
	{
		if (_tabs.Count == 0)
		{
			return;
		}
		bool dark = ActualTheme == ElementTheme.Dark;
		Color baseColor = (dark ? Color.FromArgb(255, 255, 255, 255) : Color.FromArgb(255, 0, 0, 0));
		Brush accent = AccentBrush();
		Brush primary = new SolidColorBrush((dark ? Color.FromArgb(255, 224, 224, 224) : Color.FromArgb(255, 40, 40, 40)));
		Brush transparent = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		Brush hover = new SolidColorBrush(Color.FromArgb((byte)(dark ? 18 : 10), baseColor.R, baseColor.G, baseColor.B));
		Brush pressed = new SolidColorBrush(Color.FromArgb((byte)(dark ? 28 : 16), baseColor.R, baseColor.G, baseColor.B));
		for (int i = 0; i < _tabs.Count; i++)
		{
			HubTab tab = _tabs[i];
			bool selected = i == _selected;
			tab.Label.Foreground = (selected ? accent : primary);
			tab.Label.FontWeight = (selected ? FontWeights.SemiBold : FontWeights.Normal);
			tab.Underline.Background = accent;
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
	}

	private static Brush AccentBrush()
	{
		if (Application.Current.Resources.TryGetValue("AccentFillColorDefaultBrush", out object value) && value is Brush brush)
		{
			return brush;
		}
		return new SolidColorBrush(Color.FromArgb(255, 0, 120, 212));
	}

	private void OnTabClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: int num })
		{
			Select(num);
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