using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
using YingLong.Shell.Backdrops;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

public sealed partial class SettingsView
{
	private sealed class FsFoldItem
	{
		public string Title { get; init; } = string.Empty;

		public Border Body { get; init; } = null!;

		public FontIcon Chevron { get; init; } = null!;

		public Border? Header { get; init; }

		public int ClosedAlpha { get; init; }

		public int OpenAlpha { get; init; }

		public int HoverAlpha { get; init; }

		public bool Hovered { get; set; }

		public bool Open { get; set; }
	}

	private sealed class FsColorEditor
	{
		public Button Button = null!;

		public Border Dot = null!;

		public TextBlock HexText = null!;

		public Color Value;

		public void SetValue(Color color)
		{
			Value = color;
			SettingsView.UpdateRsColorPreview(Dot, HexText, color);
		}
	}

	private bool _fsBuilt;

	private bool _fsThemeHooked;

	
	private StackPanel? _fsContent;

	private ScrollViewer? _fsScroll;

	private Canvas? _fsBarLayer;

	private Border? _fsBarThumb;

	private DispatcherQueueTimer? _fsBarTimer;

	private bool _fsBarHover;

	private bool _fsBarDragging;

	private bool _fsBarReveal;

	private double _fsBarDragStartY;

	private double _fsBarDragStartOffset;

	private readonly List<FsFoldItem> _fsOuterFolds = new List<FsFoldItem>();

	private readonly Dictionary<string, int> _fsTabState = new Dictionary<string, int>();

	private string? _fsOpenTitle;

	private readonly List<FsFoldItem> _fsMaterialFolds = new List<FsFoldItem>();

	private readonly List<FsFoldItem> _fsAppearanceFolds = new List<FsFoldItem>();

	private Brush FsAccentBrush()
	{
		return new SolidColorBrush(ThemeService.AccentColor(!RsDark));
	}

	private Color FsSoftAccentColor(int alpha)
	{
		Color c = ThemeService.AccentColor(!RsDark);
		return Color.FromArgb((byte)alpha, c.R, c.G, c.B);
	}

	private Brush FsSoftAccentBrush(int alpha)
	{
		return new SolidColorBrush(FsSoftAccentColor(alpha));
	}

	private Color FsControlBackgroundColor()
	{
		return OfficialTheme.Color(RsDark, "ControlFillColorDefault", "ControlFillColorDefaultBrush");
	}

	private Brush FsSubFoldHeaderBrush(int alpha)
	{
		return FsSoftAccentBrush(alpha);
	}

	private Brush FsCardBackgroundBrush()
	{
		return OfficialTheme.Brush(RsDark, "CardBackgroundFillColorDefaultBrush", "CardBackgroundFillColorDefault");
	}

	private Brush FsCardBorderBrush()
	{
		return OfficialTheme.Brush(RsDark, "CardStrokeColorDefaultBrush", "CardStrokeColorDefault");
	}

	private Brush FsControlBackgroundBrush()
	{
		return OfficialTheme.Brush(RsDark, "ControlFillColorDefaultBrush", "ControlFillColorDefault");
	}

	private Brush FsControlBorderBrush()
	{
		return OfficialTheme.Brush(RsDark, "ControlStrokeColorDefaultBrush", "ControlStrokeColorDefault");
	}

	private Brush FsPrimaryTextBrush()
	{
		return OfficialTheme.Brush(RsDark, "TextFillColorPrimaryBrush", "TextFillColorPrimary");
	}

	private Brush FsSecondaryTextBrush()
	{
		return OfficialTheme.Brush(RsDark, "TextFillColorSecondaryBrush", "TextFillColorSecondary");
	}

	private Brush FsScrollThumbBrush(bool active)
	{
		return active
			? OfficialTheme.Brush(RsDark, "ScrollBarThumbFillPointerOver", "ScrollBarThumbFill")
			: OfficialTheme.Brush(RsDark, "ScrollBarThumbFill", "ControlStrongFillColorDefault");
	}

	private void RebuildFinalSettings()
	{
		double scrollOffset = _fsScroll?.VerticalOffset ?? 0.0;
		_fsBarTimer?.Stop();
		_fsBarTimer = null;
		_fsBarLayer = null;
		_fsBarThumb = null;
		_fsBarHover = false;
		_fsBarDragging = false;
		_fsBarReveal = false;
		_fsBuilt = false;
		_fsOuterFolds.Clear();
		_fsMaterialFolds.Clear();
		_fsAppearanceFolds.Clear();
		_rsLocalized.Clear();
		BuildFinalSettings();
		if (scrollOffset > 0.0 && _fsScroll != null)
		{
			DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, delegate
			{
				_fsScroll?.ChangeView(null, scrollOffset, null, true);
			});
		}
	}

	private void BuildFinalSettings()
	{
		if (_fsBuilt)
		{
			return;
		}
		_fsBuilt = true;
		_rsBuilt = true;
		Grid root = new Grid
		{
			Margin = new Thickness(0.0),
			RowSpacing = 10.0
		};
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });
		Grid header = new Grid
		{
			ColumnSpacing = 12.0,
			Margin = new Thickness(20.0, 2.0, 20.0, 0.0)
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
		titleStack.Children.Add(RsLabel(Localization.T("界面、导航、启动与维护都在这里调整；所有更改立即生效并保存。"), 12.0, 0.56, wrap: true));
		Grid.SetColumn(titleStack, 0);
		header.Children.Add(titleStack);
		_rsStatus = new TextBlock
		{
			Text = Localization.T("所有更改会立即保存"),
			FontSize = 11.5,
			Opacity = 0.46,
			VerticalAlignment = VerticalAlignment.Bottom,
			HorizontalAlignment = HorizontalAlignment.Right,
			TextAlignment = TextAlignment.Right,
			MaxWidth = 260.0,
			TextWrapping = TextWrapping.Wrap
		};
		Grid.SetColumn(_rsStatus, 1);
		header.Children.Add(_rsStatus);
		Grid.SetRow(header, 0);
		root.Children.Add(header);

		_fsContent = new StackPanel
		{
			Spacing = 12.0,
			Padding = new Thickness(20.0, 4.0, 16.0, 26.0)
		};
		_fsContent.Children.Add(BuildFsWindowThemeCard());
		_fsContent.Children.Add(BuildFsNavCard());
		_fsContent.Children.Add(BuildFsTextCard());
		_fsContent.Children.Add(BuildFsBackupCard());
		_fsContent.Children.Add(BuildFsStartupCard());
		_fsContent.Children.Add(BuildFsAboutCard());
		if (!string.IsNullOrEmpty(_fsOpenTitle))
		{
			foreach (FsFoldItem item in _fsOuterFolds)
			{
				if (string.Equals(item.Title, _fsOpenTitle, StringComparison.Ordinal))
				{
					SetFsFold(item, true);
					break;
				}
			}
		}
		Grid scrollHost = BuildFsScrollHost();
		Grid.SetRow(scrollHost, 1);
		root.Children.Add(scrollHost);
		_rsRoot = root;
		Content = root;
		if (!_fsThemeHooked)
		{
			_fsThemeHooked = true;
			ActualThemeChanged += delegate
			{
				if (_fsBuilt)
				{
					RebuildFinalSettings();
				}
			};
		}
	}

	private Grid BuildFsScrollHost()
	{
		_fsScroll = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollMode = ScrollMode.Enabled,
			HorizontalScrollMode = ScrollMode.Disabled,
			Content = _fsContent
		};
		Grid host = new Grid();
		host.Children.Add(_fsScroll);
		_fsScroll.Loaded += delegate
		{
			DispatcherQueue.TryEnqueue(() => HideFsBuiltInScrollBar());
		};
		return host;
	}

	private void HideFsBuiltInScrollBar()
	{
		if (_fsScroll == null)
		{
			return;
		}
		ScrollBar? builtIn = FindFsScrollBar(_fsScroll);
		if (builtIn != null)
		{
			builtIn.Opacity = 0.0;
			builtIn.IsHitTestVisible = false;
		}
	}

	private static ScrollBar? FindFsScrollBar(DependencyObject root)
	{
		int count = VisualTreeHelper.GetChildrenCount(root);
		for (int i = 0; i < count; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(root, i);
			if (child is ScrollBar scrollBar)
			{
				return scrollBar;
			}
			ScrollBar? nested = FindFsScrollBar(child);
			if (nested != null)
			{
				return nested;
			}
		}
		return null;
	}

	private void FlashFsScrollBar()
	{
		if (_fsScroll == null || _fsScroll.ScrollableHeight <= 0.5)
		{
			return;
		}
		_fsBarReveal = true;
		UpdateFsScrollBar();
		if (_fsBarTimer == null)
		{
			DispatcherQueue queue = DispatcherQueue.GetForCurrentThread();
			if (queue != null)
			{
				_fsBarTimer = queue.CreateTimer();
				_fsBarTimer.IsRepeating = false;
				_fsBarTimer.Interval = TimeSpan.FromMilliseconds(1000.0);
				_fsBarTimer.Tick += delegate
				{
					_fsBarReveal = false;
					UpdateFsScrollBar();
				};
			}
		}
		_fsBarTimer?.Stop();
		_fsBarTimer?.Start();
	}

	private void UpdateFsScrollBar()
	{
		if (_fsScroll == null || _fsBarLayer == null || _fsBarThumb == null)
		{
			return;
		}
		double trackHeight = _fsBarLayer.ActualHeight;
		double viewport = _fsScroll.ViewportHeight;
		double extent = _fsScroll.ExtentHeight;
		double scrollable = _fsScroll.ScrollableHeight;
		if (trackHeight <= 1.0 || viewport <= 0.0 || extent <= viewport + 0.5 || scrollable <= 0.5)
		{
			_fsBarLayer.Opacity = 0.0;
			_fsBarLayer.IsHitTestVisible = false;
			_fsBarThumb.IsHitTestVisible = false;
			return;
		}
		double thumbHeight = Math.Max(30.0, Math.Min(trackHeight, trackHeight * viewport / extent));
		_fsBarThumb.Height = thumbHeight;
		double ratio = Math.Clamp(_fsScroll.VerticalOffset / scrollable, 0.0, 1.0);
		Canvas.SetTop(_fsBarThumb, (trackHeight - thumbHeight) * ratio);
		bool active = _fsBarHover || _fsBarDragging || _fsBarReveal;
		_fsBarLayer.IsHitTestVisible = true;
		_fsBarThumb.IsHitTestVisible = false;
		_fsBarLayer.Opacity = (active ? 1.0 : 0.0);
		double width = (active ? 6.0 : 4.0);
		_fsBarThumb.Width = width;
		Canvas.SetLeft(_fsBarThumb, 16.0 - width - 2.0);
		_fsBarThumb.Background = FsScrollThumbBrush(active);
	}

	private Border FsOuterCard(string title, string summary, StackPanel body)
	{
		Border card = new Border
		{
			Background = FsCardBackgroundBrush(),
			BorderBrush = FsCardBorderBrush(),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(0.0)
		};
		StackPanel stack = new StackPanel();
		Grid headerGrid = new Grid { ColumnSpacing = 10.0, Padding = new Thickness(18.0, 14.0, 16.0, 14.0) };
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock titleBlock = new TextBlock
		{
			Text = Localization.T(title),
			FontSize = 15.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(titleBlock, 0);
		headerGrid.Children.Add(titleBlock);
		TextBlock summaryBlock = new TextBlock
		{
			Text = Localization.T(summary),
			FontSize = 11.5,
			Opacity = 0.48,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		Grid.SetColumn(summaryBlock, 1);
		headerGrid.Children.Add(summaryBlock);
		FontIcon chevron = new FontIcon
		{
			Glyph = "\uE70D",
			FontSize = 11.0,
			Opacity = 0.55,
			VerticalAlignment = VerticalAlignment.Center,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform()
		};
		Grid.SetColumn(chevron, 2);
		headerGrid.Children.Add(chevron);
		SolidColorBrush headerBrush = new SolidColorBrush(FsSoftAccentColor(0));
		Border headerHit = new Border
		{
			Background = headerBrush,
			CornerRadius = new CornerRadius(9.0),
			Child = headerGrid
		};
		Border bodyHost = new Border
		{
			Visibility = Visibility.Collapsed,
			Child = body
		};
		FsFoldItem item = new FsFoldItem
		{
			Title = title,
			Body = bodyHost,
			Chevron = chevron,
			Header = headerHit,
			ClosedAlpha = 0,
			OpenAlpha = 8,
			HoverAlpha = 14
		};
		_fsOuterFolds.Add(item);
		headerHit.Tapped += delegate
		{
			bool open = !item.Open;
			foreach (FsFoldItem other in _fsOuterFolds)
			{
				SetFsFold(other, false);
			}
			SetFsFold(item, open);
			_fsOpenTitle = open ? title : null;
		};
		headerHit.PointerEntered += delegate
		{
			item.Hovered = true;
			FluentMotion.AnimateColor(headerBrush, FsSoftAccentColor(item.HoverAlpha), 120.0);
		};
		headerHit.PointerExited += delegate
		{
			item.Hovered = false;
			FluentMotion.AnimateColor(headerBrush, FsSoftAccentColor(item.Open ? item.OpenAlpha : item.ClosedAlpha), 140.0);
		};
		stack.Children.Add(headerHit);
		stack.Children.Add(bodyHost);
		card.Child = stack;
		return card;
	}

	private void AddFsSubFold(StackPanel parent, string title, List<FsFoldItem> siblings, StackPanel content)
	{
		Grid headerGrid = new Grid { ColumnSpacing = 10.0, Padding = new Thickness(16.0, 10.0, 10.0, 10.0) };
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock titleBlock = new TextBlock
		{
			Text = title,
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold,
			Opacity = 0.9,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(titleBlock, 0);
		headerGrid.Children.Add(titleBlock);
		FontIcon chevron = new FontIcon
		{
			Glyph = "\uE70D",
			FontSize = 10.0,
			Opacity = 0.45,
			VerticalAlignment = VerticalAlignment.Center,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new RotateTransform()
		};
		Grid.SetColumn(chevron, 1);
		headerGrid.Children.Add(chevron);
		SolidColorBrush headerBrush = new SolidColorBrush(FsSoftAccentColor(8));
		Border headerHit = new Border
		{
			Background = headerBrush,
			CornerRadius = new CornerRadius(6.0),
			Child = headerGrid
		};
		Border bodyHost = new Border
		{
			Visibility = Visibility.Collapsed,
			Padding = new Thickness(16.0, 0.0, 10.0, 14.0),
			Child = content
		};
		StackPanel stack = new StackPanel();
		stack.Children.Add(headerHit);
		stack.Children.Add(bodyHost);
		Border wrapper = new Border
		{
			Margin = new Thickness(10.0, 0.0, 8.0, 2.0),
			CornerRadius = new CornerRadius(7.0),
			Child = stack
		};
		FsFoldItem item = new FsFoldItem
		{
			Header = headerHit,
			Body = bodyHost,
			Chevron = chevron,
			ClosedAlpha = 8,
			OpenAlpha = 12,
			HoverAlpha = 15
		};
		siblings.Add(item);
		headerHit.Tapped += delegate
		{
			bool open = !item.Open;
			foreach (FsFoldItem other in siblings)
			{
				SetFsFold(other, false);
			}
			SetFsFold(item, open);
		};
		headerHit.PointerEntered += delegate
		{
			item.Hovered = true;
			FluentMotion.AnimateColor(headerBrush, FsSoftAccentColor(item.HoverAlpha), 120.0);
		};
		headerHit.PointerExited += delegate
		{
			item.Hovered = false;
			FluentMotion.AnimateColor(headerBrush, FsSoftAccentColor(item.Open ? item.OpenAlpha : item.ClosedAlpha), 140.0);
		};
		parent.Children.Add(wrapper);
	}

	private StackPanel FsTabStrip(string key, string[] titles, StackPanel[] pages)
	{
		StackPanel root = new StackPanel();
		Grid barHost = new Grid();
		StackPanel bar = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 26.0,
			Margin = new Thickness(18.0, 16.0, 18.0, 0.0)
		};
		Canvas indicatorLayer = new Canvas
		{
			IsHitTestVisible = false,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch
		};
		TranslateTransform indicatorTransform = new TranslateTransform();
		Border indicator = new Border
		{
			Width = 1.0,
			Height = 2.0,
			CornerRadius = new CornerRadius(1.0),
			Background = FsAccentBrush(),
			IsHitTestVisible = false,
			Opacity = 0.0,
			UseLayoutRounding = true,
			RenderTransform = indicatorTransform
		};
		indicatorLayer.Children.Add(indicator);
		Border[] panels = new Border[pages.Length];
		TextBlock[] labels = new TextBlock[pages.Length];
		Border[] hits = new Border[pages.Length];
		int initial = (_fsTabState.TryGetValue(key, out int saved) && saved >= 0 && saved < pages.Length) ? saved : 0;
		int shown = initial;
		bool placed = false;
		Storyboard? board = null;
		void PlaceIndicator(int index, bool animate)
		{
			if (index < 0 || index >= hits.Length)
			{
				return;
			}
			Border hit = hits[index];
			TextBlock label = labels[index];
			if (hit == null || label == null || hit.ActualWidth <= 0.0 || label.ActualWidth <= 0.0)
			{
				return;
			}
			Point labelPos;
			try
			{
				labelPos = label.TransformToVisual(indicatorLayer).TransformPoint(new Point(0.0, 0.0));
			}
			catch
			{
				return;
			}
			double raster = barHost.XamlRoot?.RasterizationScale ?? 1.0;
			if (raster <= 0.1)
			{
				raster = 1.0;
			}
			double Snap(double value)
			{
				return Math.Round(value * raster) / raster;
			}
			double targetX = Snap(labelPos.X);
			double targetY = Snap(labelPos.Y + label.ActualHeight + 5.0);
			double targetWidth = Math.Max(1.0, Snap(label.ActualWidth));
			indicator.Opacity = 1.0;
			if (!animate || !placed)
			{
				Storyboard? previous = board;
				board = null;
				previous?.Stop();
				indicatorTransform.X = targetX;
				indicatorTransform.Y = targetY;
				indicator.Width = targetWidth;
				placed = true;
				return;
			}
			double fromX = double.IsNaN(indicatorTransform.X) ? targetX : indicatorTransform.X;
			double fromWidth = double.IsNaN(indicator.Width) ? targetWidth : indicator.Width;
			Storyboard? old = board;
			board = null;
			old?.Stop();
			indicatorTransform.X = targetX;
			indicatorTransform.Y = targetY;
			indicator.Width = targetWidth;
			if (Math.Abs(fromX - targetX) < 0.01 && Math.Abs(fromWidth - targetWidth) < 0.01)
			{
				return;
			}
			CubicEase easing = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			};
			DoubleAnimation move = new DoubleAnimation
			{
				From = fromX,
				To = targetX,
				Duration = TimeSpan.FromMilliseconds(180.0),
				EasingFunction = easing
			};
			Storyboard.SetTarget(move, indicatorTransform);
			Storyboard.SetTargetProperty(move, "X");
			DoubleAnimation widen = new DoubleAnimation
			{
				From = fromWidth,
				To = targetWidth,
				Duration = TimeSpan.FromMilliseconds(180.0),
				EasingFunction = easing,
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(widen, indicator);
			Storyboard.SetTargetProperty(widen, "Width");
			Storyboard next = new Storyboard();
			next.Children.Add(move);
			next.Children.Add(widen);
			board = next;
			next.Completed += delegate
			{
				if (ReferenceEquals(board, next))
				{
					board = null;
				}
				indicatorTransform.X = targetX;
				indicatorTransform.Y = targetY;
				indicator.Width = targetWidth;
			};
			next.Begin();
		}
		void Show(int index, bool animate)
		{
			_fsTabState[key] = index;
			shown = index;
			for (int i = 0; i < panels.Length; i++)
			{
				bool on = i == index;
				panels[i].Visibility = (on ? Visibility.Visible : Visibility.Collapsed);
				labels[i].Foreground = (on ? FsAccentBrush() : FsSecondaryTextBrush());
			}
			PlaceIndicator(index, animate);
			if (animate && panels[index].Child is FrameworkElement content)
			{
				FluentMotion.FadeSlideIn(content, 6.0, 160.0);
			}
		}
		for (int j = 0; j < titles.Length; j++)
		{
			int index = j;
			TextBlock label = new TextBlock
			{
				Text = Localization.T(titles[j]),
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold
			};
			labels[j] = label;
			Border spacer = new Border
			{
				Height = 2.0,
				Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent)
			};
			StackPanel tab = new StackPanel { Spacing = 5.0 };
			tab.Children.Add(label);
			tab.Children.Add(spacer);
			Border hit = new Border
			{
				Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
				Padding = new Thickness(2.0, 4.0, 2.0, 0.0),
				Child = tab
			};
			hits[j] = hit;
			hit.Tapped += delegate
			{
				Show(index, true);
			};
			bar.Children.Add(hit);
		}
		barHost.Children.Add(bar);
		barHost.Children.Add(indicatorLayer);
		root.Children.Add(barHost);
		StackPanel host = new StackPanel { Padding = new Thickness(18.0, 12.0, 18.0, 16.0) };
		for (int k = 0; k < pages.Length; k++)
		{
			Border panel = new Border
			{
				Visibility = Visibility.Collapsed,
				Child = pages[k]
			};
			panels[k] = panel;
			host.Children.Add(panel);
		}
		root.Children.Add(host);
		barHost.Loaded += delegate
		{
			PlaceIndicator(shown, false);
		};
		barHost.SizeChanged += delegate
		{
			PlaceIndicator(shown, false);
		};
		Show(initial, false);
		return root;
	}

	private void SetFsFold(FsFoldItem item, bool open)
	{
		bool animate = item.Body.IsLoaded;
		item.Open = open;
		FluentMotion.SetExpanded(item.Body, open, animate);
		if (item.Chevron != null)
		{
			item.Chevron.Glyph = "\uE70D";
			FluentMotion.AnimateRotation(item.Chevron.RenderTransform as RotateTransform, open ? 180.0 : 0.0, animate, 180.0);
		}
		if (item.Header != null && item.Header.Background is SolidColorBrush brush)
		{
			int alpha = item.Hovered ? item.HoverAlpha : (open ? item.OpenAlpha : item.ClosedAlpha);
			FluentMotion.AnimateColor(brush, FsSoftAccentColor(alpha), animate ? 120.0 : 0.0);
		}
	}

	private Grid FsOptionGrid((string Key, string Label, string? Sub, string Glyph)[] items, string selected, Action<string> onPick, out Action<string> select)
	{
		Dictionary<string, (Border Tile, FontIcon Icon, TextBlock Label, TextBlock? Sub)> tiles = new Dictionary<string, (Border, FontIcon, TextBlock, TextBlock?)>();
		Grid grid = new Grid { ColumnSpacing = 10.0 };
		for (int i = 0; i < items.Length; i++)
		{
			grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		}
		void Update(string active)
		{
			foreach (KeyValuePair<string, (Border Tile, FontIcon Icon, TextBlock Label, TextBlock? Sub)> pair in tiles)
			{
				bool on = string.Equals(pair.Key, active, StringComparison.OrdinalIgnoreCase);
				pair.Value.Tile.BorderBrush = (on ? FsAccentBrush() : FsControlBorderBrush());
				pair.Value.Tile.BorderThickness = new Thickness(on ? 1.5 : 1.0);
				pair.Value.Icon.Foreground = (on ? FsAccentBrush() : FsSecondaryTextBrush());
				pair.Value.Label.Foreground = (on ? FsAccentBrush() : FsPrimaryTextBrush());
				if (pair.Value.Sub != null)
				{
					pair.Value.Sub.Opacity = (on ? 0.82 : 0.48);
				}
			}
		}
		select = Update;
		for (int j = 0; j < items.Length; j++)
		{
			(string key, string label, string? sub, string glyph) = items[j];
			Grid content = new Grid { ColumnSpacing = 10.0 };
			content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
			FontIcon icon = new FontIcon
			{
				Glyph = glyph,
				FontSize = 18.0,
				VerticalAlignment = VerticalAlignment.Center
			};
			Grid.SetColumn(icon, 0);
			content.Children.Add(icon);
			StackPanel text = new StackPanel { Spacing = 1.0, VerticalAlignment = VerticalAlignment.Center };
			TextBlock labelBlock = new TextBlock
			{
				Text = Localization.T(label),
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold,
				TextTrimming = TextTrimming.CharacterEllipsis
			};
			text.Children.Add(labelBlock);
			TextBlock? subBlock = null;
			if (!string.IsNullOrEmpty(sub))
			{
				subBlock = new TextBlock
				{
					Text = Localization.T(sub),
					FontSize = 10.5,
					Opacity = 0.5,
					TextWrapping = TextWrapping.Wrap,
					TextTrimming = TextTrimming.None
				};
				text.Children.Add(subBlock);
			}
			Grid.SetColumn(text, 1);
			content.Children.Add(text);
			SolidColorBrush tileBrush = new SolidColorBrush(FsControlBackgroundColor());
			Border tile = new Border
			{
				Background = tileBrush,
				BorderBrush = FsControlBorderBrush(),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(7.0),
				Padding = new Thickness(12.0, 8.0, 12.0, 8.0),
				MinHeight = 48.0,
				Child = content
			};
			tile.Tapped += delegate
			{
				onPick(key);
				Update(key);
			};
			tile.PointerEntered += delegate
			{
				FluentMotion.AnimateColor(tileBrush, FsSoftAccentColor(12), 120.0);
			};
			tile.PointerExited += delegate
			{
				FluentMotion.AnimateColor(tileBrush, FsControlBackgroundColor(), 140.0);
			};
			FluentMotion.AttachPressScale(tile, 0.985f);
			Grid.SetColumn(tile, j);
			grid.Children.Add(tile);
			tiles[key] = (tile, icon, labelBlock, subBlock);
		}
		Update(selected);
		return grid;
	}

	private Grid FsRow(string title, string? desc, FrameworkElement control, double labelWidth = 210.0)
	{
		Grid row = new Grid { ColumnSpacing = 18.0, Margin = new Thickness(0.0, 6.0, 0.0, 6.0) };
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(labelWidth) });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		StackPanel left = new StackPanel { Spacing = 2.0, VerticalAlignment = VerticalAlignment.Center };
		left.Children.Add(new TextBlock
		{
			Text = Localization.T(title),
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			TextWrapping = TextWrapping.Wrap
		});
		if (!string.IsNullOrEmpty(desc))
		{
			TextBlock d = RsLabel(desc, 11.5, 0.5, wrap: true);
			left.Children.Add(d);
		}
		Grid.SetColumn(left, 0);
		row.Children.Add(left);
		control.VerticalAlignment = VerticalAlignment.Center;
		control.HorizontalAlignment = HorizontalAlignment.Stretch;
		Grid.SetColumn(control, 1);
		row.Children.Add(control);
		return row;
	}

	private Grid FsHoverSliderRow(string label, Slider slider, TextBlock valueText, out Action<bool> setInteractive)
	{
		slider.IsThumbToolTipEnabled = false;
		slider.Opacity = 1.0;
		slider.IsHitTestVisible = true;
		string[] sliderKeys = { "SliderTrackValueFill", "SliderTrackValueFillPointerOver", "SliderTrackValueFillPressed", "SliderThumbBackground", "SliderThumbBackgroundPointerOver", "SliderThumbBackgroundPressed" };
		foreach (string key in sliderKeys)
		{
			slider.Resources[key] = FsAccentBrush();
		}
		slider.HorizontalAlignment = HorizontalAlignment.Stretch;
		slider.VerticalAlignment = VerticalAlignment.Center;
		Grid row = new Grid
		{
			ColumnSpacing = 12.0,
			Height = 32.0,
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent)
		};
		bool hasLabel = !string.IsNullOrEmpty(label);
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(hasLabel ? 130.0 : 0.0) });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(42.0) });
		if (hasLabel)
		{
			TextBlock labelBlock = new TextBlock
			{
				Text = Localization.T(label),
				FontSize = 12.5,
				Opacity = 0.82,
				VerticalAlignment = VerticalAlignment.Center
			};
			Grid.SetColumn(labelBlock, 0);
			row.Children.Add(labelBlock);
		}
		Grid.SetColumn(slider, 1);
		row.Children.Add(slider);
		valueText.FontSize = 12.0;
		valueText.Opacity = 0.62;
		valueText.VerticalAlignment = VerticalAlignment.Center;
		valueText.TextAlignment = TextAlignment.Right;
		Grid.SetColumn(valueText, 2);
		row.Children.Add(valueText);
		setInteractive = delegate(bool enabled)
		{
			row.Opacity = (enabled ? 1.0 : 0.45);
			slider.IsEnabled = enabled;
		};
		return row;
	}

	private Button FsColorButton(ColorPicker picker, out Border dot, out TextBlock hexText)
	{
		Grid content = new Grid { ColumnSpacing = 8.0, VerticalAlignment = VerticalAlignment.Center };
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		dot = new Border
		{
			Width = 14.0,
			Height = 14.0,
			CornerRadius = new CornerRadius(7.0)
		};
		Grid.SetColumn(dot, 0);
		content.Children.Add(dot);
		hexText = new TextBlock
		{
			Text = "#FFFFFF",
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(hexText, 1);
		content.Children.Add(hexText);
		TextBlock chevron = new TextBlock
		{
			Text = Localization.T("自定义颜色  ›"),
			FontSize = 12.5,
			Opacity = 0.62,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
		};
		Grid.SetColumn(chevron, 2);
		content.Children.Add(chevron);
		Button button = new Button
		{
			Content = content,
			Padding = new Thickness(8.0, 5.0, 6.0, 5.0),
			CornerRadius = new CornerRadius(6.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			BorderThickness = new Thickness(0.0)
		};
		string[] keys = { "ButtonBackground", "ButtonBackgroundPointerOver", "ButtonBackgroundPressed", "ButtonBorderBrush", "ButtonBorderBrushPointerOver", "ButtonBorderBrushPressed" };
		foreach (string key in keys)
		{
			button.Resources[key] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		}
		button.Resources["ButtonBackgroundPointerOver"] = FsSoftAccentBrush(16);
		button.Resources["ButtonBackgroundPressed"] = FsSoftAccentBrush(24);
		button.Flyout = new Flyout
		{
			Content = new ScrollViewer
			{
				MaxHeight = 340.0,
				Content = picker
			}
		};
		return button;
	}

	private ColorPicker FsPicker()
	{
		return new ColorPicker
		{
			Width = 300.0,
			Height = 286.0,
			IsAlphaEnabled = false,
			IsHexInputVisible = true,
			IsColorChannelTextInputVisible = true,
			IsMoreButtonVisible = true
		};
	}

	private FsColorEditor FsColorEditorButton(Color initialColor, Action<Color> onApplied)
	{
		FsColorEditor editor = new FsColorEditor();
		Border dot = new Border
		{
			Width = 14.0,
			Height = 14.0,
			CornerRadius = new CornerRadius(7.0)
		};
		TextBlock hexText = new TextBlock
		{
			Text = "#FFFFFF",
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid content = new Grid { ColumnSpacing = 8.0, VerticalAlignment = VerticalAlignment.Center };
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Grid.SetColumn(dot, 0);
		content.Children.Add(dot);
		Grid.SetColumn(hexText, 1);
		content.Children.Add(hexText);
		TextBlock link = new TextBlock
		{
			Text = Localization.T("自定义颜色") + "  ›",
			FontSize = 12.5,
			Opacity = 0.62,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
		};
		Grid.SetColumn(link, 2);
		content.Children.Add(link);
		Button button = new Button
		{
			Content = content,
			Padding = new Thickness(8.0, 5.0, 6.0, 5.0),
			CornerRadius = new CornerRadius(6.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			BorderThickness = new Thickness(0.0)
		};
		string[] keys = { "ButtonBackground", "ButtonBackgroundPointerOver", "ButtonBackgroundPressed", "ButtonBorderBrush", "ButtonBorderBrushPointerOver", "ButtonBorderBrushPressed" };
		foreach (string key in keys)
		{
			button.Resources[key] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		}
		button.Resources["ButtonBackgroundPointerOver"] = FsSoftAccentBrush(16);
		button.Resources["ButtonBackgroundPressed"] = FsSoftAccentBrush(24);
		AutomationProperties.SetName(button, Localization.T("自定义颜色"));
		editor.Button = button;
		editor.Dot = dot;
		editor.HexText = hexText;
		editor.SetValue(initialColor);

		ColorPicker picker = new ColorPicker
		{
			Width = 328.0,
			HorizontalAlignment = HorizontalAlignment.Left,
			IsAlphaEnabled = false,
			IsHexInputVisible = true,
			IsColorChannelTextInputVisible = false,
			IsMoreButtonVisible = false
		};
		Border previewSwatch = new Border
		{
			Width = 32.0,
			Height = 32.0,
			CornerRadius = new CornerRadius(8.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock previewHex = new TextBlock
		{
			FontSize = 15.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = FsPrimaryTextBrush()
		};
		TextBlock originalHex = new TextBlock
		{
			FontSize = 11.5,
			Foreground = FsSecondaryTextBrush(),
			TextWrapping = TextWrapping.Wrap
		};
		Border previewCard = new Border
		{
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(10.0, 8.0, 10.0, 8.0),
			Background = FsControlBackgroundBrush(),
			BorderBrush = FsControlBorderBrush(),
			BorderThickness = new Thickness(1.0)
		};
		Grid previewGrid = new Grid { ColumnSpacing = 10.0 };
		previewGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		previewGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		Grid.SetColumn(previewSwatch, 0);
		previewGrid.Children.Add(previewSwatch);
		StackPanel previewText = new StackPanel { Spacing = 1.0, VerticalAlignment = VerticalAlignment.Center };
		previewText.Children.Add(previewHex);
		previewText.Children.Add(originalHex);
		Grid.SetColumn(previewText, 1);
		previewGrid.Children.Add(previewText);
		previewCard.Child = previewGrid;

		StackPanel header = new StackPanel { Spacing = 3.0 };
		header.Children.Add(new TextBlock
		{
			Text = Localization.T("自定义颜色"),
			FontSize = 17.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = FsPrimaryTextBrush()
		});
		header.Children.Add(new TextBlock
		{
			Text = Localization.T("先在这里预览，点“应用并保存”后才会生效。"),
			FontSize = 12.0,
			Foreground = FsSecondaryTextBrush(),
			TextWrapping = TextWrapping.Wrap
		});

		Button cancel = new Button
		{
			Content = Localization.T("取消"),
			MinWidth = 84.0,
			Height = 34.0,
			CornerRadius = new CornerRadius(6.0)
		};
		Button apply = new Button
		{
			Content = Localization.T("应用并保存"),
			MinWidth = 124.0,
			Height = 34.0,
			CornerRadius = new CornerRadius(6.0),
			BorderThickness = new Thickness(0.0)
		};
		Color accent = ThemeService.AccentColor(!RsDark);
		Color darkFg = Color.FromArgb(255, 24, 24, 24);
		double accentLum = FsRelativeLuminance(accent);
		double whiteContrast = 1.05 / (accentLum + 0.05);
		double darkContrast = (accentLum + 0.05) / (FsRelativeLuminance(darkFg) + 0.05);
		Color fg = (whiteContrast >= darkContrast) ? Microsoft.UI.Colors.White : darkFg;
		Color Mix(Color a, Color b, double t)
		{
			return Color.FromArgb(255,
				(byte)Math.Round(a.R + (b.R - a.R) * t),
				(byte)Math.Round(a.G + (b.G - a.G) * t),
				(byte)Math.Round(a.B + (b.B - a.B) * t));
		}
		apply.Background = new SolidColorBrush(accent);
		apply.Foreground = new SolidColorBrush(fg);
		apply.Resources["ButtonBackground"] = new SolidColorBrush(accent);
		apply.Resources["ButtonBackgroundPointerOver"] = new SolidColorBrush(Mix(accent, fg, 0.14));
		apply.Resources["ButtonBackgroundPressed"] = new SolidColorBrush(Mix(accent, fg, 0.24));
		apply.Resources["ButtonForeground"] = new SolidColorBrush(fg);
		apply.Resources["ButtonForegroundPointerOver"] = new SolidColorBrush(fg);
		apply.Resources["ButtonForegroundPressed"] = new SolidColorBrush(fg);
		foreach (string key in new[] { "ButtonBorderBrush", "ButtonBorderBrushPointerOver", "ButtonBorderBrushPressed" })
		{
			apply.Resources[key] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		}
		StackPanel footer = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		footer.Children.Add(cancel);
		footer.Children.Add(apply);

		StackPanel panel = new StackPanel { Width = 340.0, Spacing = 12.0 };
		panel.Children.Add(header);
		panel.Children.Add(previewCard);
		panel.Children.Add(picker);
		panel.Children.Add(footer);

		Flyout flyout = new Flyout { Content = panel };
		bool seeding = false;
		void UpdatePreview(Color color)
		{
			previewSwatch.Background = new SolidColorBrush(color);
			previewSwatch.BorderBrush = FsControlBorderBrush();
			previewSwatch.BorderThickness = new Thickness(1.0);
			previewHex.Text = RsHex(color);
		}
		UpdatePreview(initialColor);
		originalHex.Text = Localization.T("原颜色") + " " + RsHex(initialColor);
		picker.ColorChanged += delegate(ColorPicker _, ColorChangedEventArgs args)
		{
			if (!seeding)
			{
				UpdatePreview(args.NewColor);
			}
		};
		flyout.Opening += delegate
		{
			seeding = true;
			picker.Color = editor.Value;
			UpdatePreview(editor.Value);
			originalHex.Text = Localization.T("原颜色") + " " + RsHex(editor.Value);
			seeding = false;
		};
		button.Flyout = flyout;
		cancel.Click += delegate
		{
			flyout.Hide();
		};
		apply.Click += delegate
		{
			Color chosen = picker.Color;
			chosen = Color.FromArgb(255, chosen.R, chosen.G, chosen.B);
			flyout.Hide();
			editor.SetValue(chosen);
			onApplied?.Invoke(chosen);
		};
		return editor;
	}

	private Button FsTextButton(string text)
	{
		Button button = new Button
		{
			Content = Localization.T(text),
			Padding = new Thickness(6.0, 5.0, 6.0, 5.0),
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			BorderThickness = new Thickness(0.0),
			CornerRadius = new CornerRadius(5.0)
		};
		string[] keys = { "ButtonBackground", "ButtonBackgroundPointerOver", "ButtonBackgroundPressed", "ButtonBorderBrush", "ButtonBorderBrushPointerOver", "ButtonBorderBrushPressed" };
		foreach (string key in keys)
		{
			button.Resources[key] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		}
		button.Resources["ButtonBackgroundPointerOver"] = FsSoftAccentBrush(16);
		button.Resources["ButtonBackgroundPressed"] = FsSoftAccentBrush(24);
		return button;
	}

	private Border BuildFsMaterialCard()
	{
		AppSettings s = SettingsService.Current;
		StackPanel body = new StackPanel();
		StackPanel materialContent = new StackPanel { Spacing = 6.0 };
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
			SetStatus("窗口材质：" + Localization.T(key) + "，已保存");
		}, out _);
		materialContent.Children.Add(materialGrid);
		materialContent.Children.Add(RsLabel("材质越轻薄，透出的桌面背景越多。", 11.5, 0.5, wrap: true));
		AddFsSubFold(body, "窗口材质", _fsMaterialFolds, materialContent);

		StackPanel tintContent = new StackPanel { Spacing = 8.0 };
		ToggleButton tintToggle = CreateRsSwitch("自定义窗口着色");
		tintContent.Children.Add(FsRow("窗口着色", "让窗口叠一层自定义色调；色板只是快捷入口，点自定义可以选任意颜色。", tintToggle));
		List<Border> tintSwatchList = new List<Border>();
		ColorPicker tintPicker = FsPicker();
		Border tintDot = null!;
		TextBlock tintHex = null!;
		Button tintColorBtn = FsColorButton(tintPicker, out tintDot, out tintHex);
		UpdateRsColorPreview(tintDot, tintHex, BackdropSettings.ParseColor(s.TintColor, BackdropSettings.DefaultTintColor));
		Button tintCustomLink = tintColorBtn;
		StackPanel tintColorRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0, VerticalAlignment = VerticalAlignment.Center };
		foreach (string hex in RsTintSwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				tintPicker.Color = color;
				if (tintToggle.IsChecked != true)
				{
					tintToggle.IsChecked = true;
				}
			}, tintSwatchList);
			tintColorRow.Children.Add(swatch);
		}
		tintColorRow.Children.Add(tintCustomLink);
		tintContent.Children.Add(FsRow("颜色", "默认暖色之外，也可以完全自定义。", tintColorRow));
		Slider tintSlider = new Slider { Minimum = 0.0, Maximum = 100.0, StepFrequency = 1.0 };
		TextBlock tintValue = new TextBlock { Text = "0%" };
		Grid tintSliderRow = FsHoverSliderRow("着色不透明度", tintSlider, tintValue, out Action<bool> setTintSliderEnabled);
		tintContent.Children.Add(tintSliderRow);
		Slider lumSlider = new Slider { Minimum = 0.0, Maximum = 100.0, StepFrequency = 1.0 };
		TextBlock lumValue = new TextBlock { Text = "0%" };
		Grid lumSliderRow = FsHoverSliderRow("亮度不透明度", lumSlider, lumValue, out Action<bool> setLumSliderEnabled);
		tintContent.Children.Add(lumSliderRow);
		tintContent.Children.Add(RsLabel("滑杆平时隐藏，鼠标移到这一行时才显现；两条滑杆分别控制着色层与亮度层的浓淡，互不挤占布局。", 11.5, 0.5, wrap: true));
		DispatcherQueueTimer? tintTimer = null;
		bool syncing = true;
		void SaveTint(string hex, double opacity, double luminosity, bool enabled)
		{
			SettingsService.SetTint(enabled, hex, opacity, luminosity);
			Host?.ApplyAppearance();
		}
		void QueueTintSave(Color color)
		{
			if (tintTimer == null)
			{
				tintTimer = DispatcherQueue.CreateTimer();
				tintTimer.Interval = TimeSpan.FromMilliseconds(160L);
				tintTimer.IsRepeating = false;
				tintTimer.Tick += delegate
				{
					SaveTint(RsHex(tintPicker.Color), tintSlider.Value / 100.0, lumSlider.Value / 100.0, tintToggle.IsChecked == true);
					SetStatus("窗口着色已保存");
				};
			}
			tintTimer.Stop();
			tintTimer.Start();
		}
		Color tintInitial = BackdropSettings.ParseColor(s.TintColor, BackdropSettings.DefaultTintColor);
		tintPicker.Color = tintInitial;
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
		tintToggle.Checked += delegate
		{
			if (!syncing)
			{
				UpdateRsSwitchVisual(tintToggle);
				setTintSliderEnabled(true);
				setLumSliderEnabled(true);
				SaveTint(RsHex(tintPicker.Color), tintSlider.Value / 100.0, lumSlider.Value / 100.0, true);
				SetStatus("自定义窗口着色已开启");
			}
		};
		tintToggle.Unchecked += delegate
		{
			if (!syncing)
			{
				UpdateRsSwitchVisual(tintToggle);
				setTintSliderEnabled(false);
				setLumSliderEnabled(false);
				SaveTint(RsHex(tintPicker.Color), tintSlider.Value / 100.0, lumSlider.Value / 100.0, false);
				SetStatus("自定义窗口着色已关闭");
			}
		};
		tintPicker.ColorChanged += delegate(ColorPicker _, ColorChangedEventArgs args)
		{
			if (!syncing)
			{
				UpdateRsColorPreview(tintDot, tintHex, args.NewColor);
				UpdateRsSwatches(tintSwatchList, args.NewColor);
				if (tintToggle.IsChecked == true)
				{
					QueueTintSave(args.NewColor);
				}
			}
		};
		tintSlider.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			tintValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!syncing)
			{
				SaveTint(RsHex(tintPicker.Color), args.NewValue / 100.0, lumSlider.Value / 100.0, tintToggle.IsChecked == true);
				SetStatus($"着色不透明度 {(int)Math.Round(args.NewValue)}%，已保存");
			}
		};
		lumSlider.ValueChanged += delegate(object _, RangeBaseValueChangedEventArgs args)
		{
			lumValue.Text = $"{(int)Math.Round(args.NewValue)}%";
			if (!syncing)
			{
				SaveTint(RsHex(tintPicker.Color), tintSlider.Value / 100.0, args.NewValue / 100.0, tintToggle.IsChecked == true);
				SetStatus($"亮度不透明度 {(int)Math.Round(args.NewValue)}%，已保存");
			}
		};
		AddFsSubFold(body, "着色与亮度", _fsMaterialFolds, tintContent);

		StackPanel trayContent = new StackPanel { Spacing = 8.0 };
		ToggleButton trayToggle = CreateRsSwitch("自定义托盘图标颜色");
		trayContent.Children.Add(FsRow("托盘图标颜色", "关闭时跟随任务栏自动适配明暗；开启后可以用任意颜色。", trayToggle));
		List<Border> traySwatchList = new List<Border>();
		ColorPicker trayPicker = FsPicker();
		Border trayDot = null!;
		TextBlock trayHex = null!;
		Button trayColorBtn = FsColorButton(trayPicker, out trayDot, out trayHex);
		TextBlock trayHint = RsLabel("", 11.5, 0.58, wrap: true);
		StackPanel trayColorRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0, VerticalAlignment = VerticalAlignment.Center };
		foreach (string hex in RsTraySwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				trayPicker.Color = color;
				if (trayToggle.IsChecked != true)
				{
					trayToggle.IsChecked = true;
				}
			}, traySwatchList);
			trayColorRow.Children.Add(swatch);
		}
		trayColorRow.Children.Add(trayColorBtn);
		trayContent.Children.Add(FsRow("颜色", "色板只是快捷入口，自定义颜色不限制范围。", trayColorRow));
		trayContent.Children.Add(FsRow("对比度提示", null, trayHint, 210.0));
		Color trayInitial = FsParseColor(s.TrayIconColor, Color.FromArgb(255, 27, 27, 31));
		bool traySync = true;
		void UpdateTrayHint(Color color)
		{
			double lum = FsRelativeLuminance(color);
			bool light = ThemeService.IsLight();
			string tone = lum > 0.5 ? "偏亮" : "偏暗";
			string tip = ((light && lum > 0.55) || (!light && lum < 0.35)) ? "当前颜色和任务栏底色比较接近，可能看不太清。" : "当前颜色和任务栏对比度正常。";
			trayHint.Text = $"所选颜色{tone}（{RsHex(color)}）。{tip}";
		}
		void SaveTray()
		{
			SettingsService.SetTrayIconColor(trayToggle.IsChecked == true, RsHex(trayPicker.Color));
			Host?.ApplyTrayIcons();
		}
		trayPicker.Color = trayInitial;
		trayToggle.IsChecked = s.TrayIconCustomColor;
		UpdateRsSwitchVisual(trayToggle);
		UpdateRsColorPreview(trayDot, trayHex, trayInitial);
		UpdateRsSwatches(traySwatchList, trayInitial);
		UpdateTrayHint(trayInitial);
		bool trayOn = s.TrayIconCustomColor;
		void SetTrayControls(bool on)
		{
			trayColorRow.Opacity = (on ? 1.0 : 0.45);
			trayColorRow.IsHitTestVisible = on;
		}
		SetTrayControls(trayOn);
		traySync = false;
		trayToggle.Checked += delegate
		{
			if (!traySync)
			{
				UpdateRsSwitchVisual(trayToggle);
				SetTrayControls(true);
				SaveTray();
				SetStatus("自定义托盘图标颜色已开启");
			}
		};
		trayToggle.Unchecked += delegate
		{
			if (!traySync)
			{
				UpdateRsSwitchVisual(trayToggle);
				SetTrayControls(false);
				SaveTray();
				SetStatus("托盘图标颜色已改为跟随任务栏");
			}
		};
		trayPicker.ColorChanged += delegate(ColorPicker _, ColorChangedEventArgs args)
		{
			if (!traySync)
			{
				UpdateRsColorPreview(trayDot, trayHex, args.NewColor);
				UpdateRsSwatches(traySwatchList, args.NewColor);
				UpdateTrayHint(args.NewColor);
				if (trayToggle.IsChecked == true)
				{
					SaveTray();
					SetStatus("托盘图标颜色已保存");
				}
			}
		};
		AddFsSubFold(body, "托盘图标颜色", _fsMaterialFolds, trayContent);

		string summary = $"{FsMaterialName(s.Material)} · 窗口着色{(s.UseCustomTint ? "开启" : "关闭")} · 托盘图标{(s.TrayIconCustomColor ? "自定义" : "跟随任务栏")}";
		return FsOuterCard("窗口材质与着色", summary, body);
	}

	private static Color FsParseColor(string? text, Color fallback)
	{
		return RsTryHex(text, out Color parsed) ? parsed : fallback;
	}

	private static string FsMaterialName(string key)
	{
		return key switch
		{
			"mica" => "云母",
			"mica-alt" => "云母 Alt",
			"acrylic" => "亚克力",
			"acrylic-thin" => "细亚克力",
			_ => key,
		};
	}

	private static double FsRelativeLuminance(Color color)
	{
		double Channel(byte value)
		{
			double v = (double)value / 255.0;
			return (v <= 0.03928) ? (v / 12.92) : Math.Pow((v + 0.055) / 1.055, 2.4);
		}
		return 0.2126 * Channel(color.R) + 0.7152 * Channel(color.G) + 0.0722 * Channel(color.B);
	}

	private Border BuildFsAppearanceCard()
	{
		AppSettings s = SettingsService.Current;
		StackPanel body = new StackPanel();

		StackPanel navContent = new StackPanel { Spacing = 8.0 };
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
			SetStatus("导航栏布局已保存");
		}, out _);
		navContent.Children.Add(FsRow("导航栏", "选择主导航放在窗口的哪个位置。", placementGrid, 190.0));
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
			SetStatus("导航尺寸已保存");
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
				SetStatus($"导航尺寸：自定义 {(int)Math.Round(args.NewValue)}%，已保存");
			}
		};
		StackPanel sizeBlock = new StackPanel();
		sizeBlock.Children.Add(sizeGrid);
		sizeBlock.Children.Add(customNavRow);
		navContent.Children.Add(FsRow("导航尺寸", "只影响导航栏的尺寸、字号和间距，三种布局通用。", sizeBlock, 190.0));

		StackPanel orderBlock = new StackPanel { Spacing = 5.0 };
		orderBlock.Children.Add(RsLabel("在顶部导航或分组子页签上按住任意一项拖动，插入线会标出落点；松手即保存。设置齿轮固定不参与排序，托盘菜单也不参与。按 Esc 或拖出导航区域可以取消。", 12.0, 0.6, wrap: true));
		Button resetOrder = FsTextButton("恢复默认顺序");
		resetOrder.HorizontalAlignment = HorizontalAlignment.Left;
		resetOrder.Click += delegate
		{
			SettingsService.ResetCustomOrders();
			Host?.ApplyCustomOrder();
			SetStatus("导航项与分组页签顺序已恢复默认");
		};
		orderBlock.Children.Add(resetOrder);
		navContent.Children.Add(FsRow("导航顺序", "导航栏与子页签都支持拖动排序。", orderBlock, 190.0));
		AddFsSubFold(body, "导航与排序", _fsAppearanceFolds, navContent);

		StackPanel textContent = new StackPanel { Spacing = 8.0 };
		ComboBox fontCombo = new ComboBox { Width = 280.0, HorizontalAlignment = HorizontalAlignment.Left };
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
				SetStatus(key.Length == 0 ? "界面字体：跟随系统，已保存" : ("界面字体：" + key + "，已保存"));
			}
		};
		textContent.Children.Add(FsRow("界面字体", "只影响界面文字；图标继续使用各自的内置图标字体。", fontCombo));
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
			SetStatus("字体加粗已保存");
		}, out _);
		textContent.Children.Add(FsRow("字体加粗", "常规最清爽；中等与加粗会同时加粗标题和正文。", weightGrid));

		StackPanel fontColorBlock = new StackPanel { Spacing = 8.0 };
		ToggleButton fontToggle = CreateRsSwitch("自定义字体颜色");
		fontColorBlock.Children.Add(fontToggle);
		List<Border> fontSwatchList = new List<Border>();
		ColorPicker fontPicker = FsPicker();
		Border fontDot = null!;
		TextBlock fontHex = null!;
		Button fontColorBtn = FsColorButton(fontPicker, out fontDot, out fontHex);
		StackPanel fontColorRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0, VerticalAlignment = VerticalAlignment.Center };
		foreach (string hex in RsFontSwatchHexes)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				fontPicker.Color = color;
				if (fontToggle.IsChecked != true)
				{
					fontToggle.IsChecked = true;
				}
			}, fontSwatchList);
			fontColorRow.Children.Add(swatch);
		}
		fontColorRow.Children.Add(fontColorBtn);
		fontColorBlock.Children.Add(fontColorRow);
		Color fontInitial = FsParseColor(s.FontColor, Color.FromArgb(255, 255, 255, 255));
		fontPicker.Color = fontInitial;
		fontToggle.IsChecked = s.UseCustomFontColor;
		UpdateRsSwitchVisual(fontToggle);
		UpdateRsColorPreview(fontDot, fontHex, fontInitial);
		UpdateRsSwatches(fontSwatchList, fontInitial);
		void SaveFont()
		{
			SettingsService.SetFontColor(fontToggle.IsChecked == true, RsHex(fontPicker.Color));
			Host?.ApplyFontColor();
		}
		void SetFontControls(bool on)
		{
			fontColorRow.Opacity = (on ? 1.0 : 0.42);
			fontColorRow.IsHitTestVisible = on;
		}
		SetFontControls(s.UseCustomFontColor);
		bool fontSync = true;
		fontSync = false;
		fontToggle.Checked += delegate
		{
			if (!fontSync)
			{
				UpdateRsSwitchVisual(fontToggle);
				SetFontControls(true);
				SaveFont();
				SetStatus("自定义字体颜色已开启");
			}
		};
		fontToggle.Unchecked += delegate
		{
			if (!fontSync)
			{
				UpdateRsSwitchVisual(fontToggle);
				SetFontControls(false);
				SaveFont();
				SetStatus("字体颜色已恢复默认");
			}
		};
		fontPicker.ColorChanged += delegate(ColorPicker _, ColorChangedEventArgs args)
		{
			if (!fontSync)
			{
				UpdateRsColorPreview(fontDot, fontHex, args.NewColor);
				UpdateRsSwatches(fontSwatchList, args.NewColor);
				if (fontToggle.IsChecked == true)
				{
					SaveFont();
					SetStatus("字体颜色已保存");
				}
			}
		};
		textContent.Children.Add(FsRow("字体颜色", "遇到深色材质看不清文字时，可打开自定义颜色；品牌标识、导航图标、强调色和危险色保持原样。", fontColorBlock));
		(string, string, string?, string)[] langs = new (string, string, string?, string)[2]
		{
			("zh-Hans", "简体中文", null, "\ue774"),
			("zh-Hant", "繁體中文", null, "\ue774")
		};
		Grid langGrid = FsOptionGrid(langs, s.Language, delegate(string key)
		{
			if (string.Equals(key, SettingsService.Current.Language, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			SettingsService.SetLanguage(key);
			Host?.ApplyLanguage(Localization.Parse(key));
			SetStatus("界面语言已切换");
		}, out _);
		textContent.Children.Add(FsRow("界面语言", "切换后菜单、导航与设置文字会立即更新。", langGrid));
		AddFsSubFold(body, "文字与语言", _fsAppearanceFolds, textContent);

		StackPanel themeContent = new StackPanel { Spacing = 8.0 };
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
				SetStatus("外观主题已保存");
			});
		}, out _);
		themeContent.Children.Add(FsRow("外观主题", "决定界面文字、控件和窗口底色的明暗。", themeGrid));

		List<Border> accentSwatches = new List<Border>();
		ColorPicker accentPicker = FsPicker();
		Border accentDot = null!;
		TextBlock accentHex = null!;
		Button accentColorBtn = FsColorButton(accentPicker, out accentDot, out accentHex);
		StackPanel accentRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10.0, VerticalAlignment = VerticalAlignment.Center };
		string[] accentPresets = { "#D9B26C", "#2F7FD1", "#2DA38C", "#7B61C9", "#E38B3D", "#D85C8A" };
		string accentInitialText = SettingsService.AccentColor;
		RsTryHex(accentInitialText, out Color accentInitial);
		foreach (string hex in accentPresets)
		{
			string hexCopy = hex;
			Border swatch = CreateRsColorSwatch(hexCopy, delegate(Color color)
			{
				accentPicker.Color = color;
			}, accentSwatches);
			accentRow.Children.Add(swatch);
		}
		accentRow.Children.Add(accentColorBtn);
		accentPicker.Color = accentInitial;
		UpdateRsColorPreview(accentDot, accentHex, accentInitial);
		UpdateRsSwatches(accentSwatches, accentInitial);
		DispatcherQueueTimer? accentTimer = null;
		accentPicker.ColorChanged += delegate(ColorPicker _, ColorChangedEventArgs args)
		{
			UpdateRsColorPreview(accentDot, accentHex, args.NewColor);
			UpdateRsSwatches(accentSwatches, args.NewColor);
			if (accentTimer == null)
			{
				accentTimer = DispatcherQueue.CreateTimer();
				accentTimer.Interval = TimeSpan.FromMilliseconds(160L);
				accentTimer.IsRepeating = false;
				accentTimer.Tick += delegate
				{
					SettingsService.SetAccentColor(RsHex(accentPicker.Color));
					Host?.ApplyThemeAccent();
					SetStatus("主题颜色已保存");
					RebuildFinalSettings();
				};
			}
			accentTimer.Stop();
			accentTimer.Start();
		};
		themeContent.Children.Add(FsRow("主题颜色", "作用于导航选中、文字高亮、按钮、开关、滑杆和拖拽指示等强调色；不影响警告红与正常绿。色板只是快捷入口，自定义颜色完全开放。", accentRow));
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
				SetStatus($"窗口尺寸 {(int)Math.Round(args.NewValue)}%，已保存");
			}
		};
		themeContent.Children.Add(FsRow("窗口尺寸比例", "让整个窗口在 80%–130% 之间缩放，适合小屏幕或高分屏。滑杆平时隐藏，移到这一行时显现。", scaleRow));
		AddFsSubFold(body, "主题与窗口比例", _fsAppearanceFolds, themeContent);

		string themeSummary = $"{FsThemeName(s.Theme)} · 主题色 {SettingsService.AccentColor} · {FsPlacementName(s.NavPlacement)}";
		return FsOuterCard("外观、主题与导航", themeSummary, body);
	}

	private static string FsThemeName(string key)
	{
		return key switch
		{
			"light" => "浅色",
			"dark" => "深色",
			_ => "跟随系统",
		};
	}

	private static string FsPlacementName(string key)
	{
		return key switch
		{
			"left" => "左侧竖排",
			"top" => "顶部横排",
			"menu" => "菜单栏",
			_ => key,
		};
	}
}
