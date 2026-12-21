using System;
using System.Collections.Generic;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;

namespace YingLong.Shell.Services;

/// <summary>
/// 窗口级常驻滚动条：对齐当前页面滚动区域，统一接管所有页面的滚动并隐藏各页自带滚动条。
/// 平时显示 4 DIP 细条，悬停、拖动或滚动时加粗提亮。
/// </summary>
internal sealed class GlobalScrollOverlay
{
	private static GlobalScrollOverlay? _instance;

	private const double TrackWidth = 16.0;

	private const double ThumbMargin = 2.0;

	private const double TopInset = 48.0;

	private const double BottomInset = 8.0;

	private readonly FrameworkElement _surface;

	private readonly Canvas _layer;

	private readonly Canvas _track;

	private readonly Border _thumb;

	private readonly DispatcherQueueTimer _hideTimer;

	private readonly List<ScrollViewer> _hooked = new List<ScrollViewer>();

	private ScrollViewer? _active;

	private bool _hover;

	private bool _dragging;

	private bool _reveal;

	private double _dragGrabOffset;

	private bool _scanQueued;

	private double _thumbTop;

	private double _thumbHeight;

	private bool _brushesReady;

	private bool _brushDark;

	private Brush? _thumbBrushNormal;

	private Brush? _thumbBrushEmphasized;

	private GlobalScrollOverlay(FrameworkElement surface, Canvas layer)
	{
		_surface = surface;
		_layer = layer;
		_track = new Canvas
		{
			Width = TrackWidth,
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top,
			IsHitTestVisible = true,
			Visibility = Visibility.Visible
		};
		_thumb = new Border
		{
			Width = 4.0,
			CornerRadius = new CornerRadius(2.0),
			Opacity = 0.0,
			IsHitTestVisible = false
		};
		_track.Children.Add(_thumb);
		layer.Children.Add(_track);
		_hideTimer = surface.DispatcherQueue.CreateTimer();
		_hideTimer.Interval = TimeSpan.FromMilliseconds(1000.0);
		_hideTimer.IsRepeating = false;
		_hideTimer.Tick += delegate
		{
			_reveal = false;
			UpdateThumb();
		};
		_track.PointerEntered += OnTrackEntered;
		_track.PointerExited += OnTrackExited;
		_track.PointerPressed += OnTrackPressed;
		_track.PointerMoved += OnTrackMoved;
		_track.PointerReleased += OnTrackReleased;
		_track.PointerCanceled += OnTrackCanceled;
		_track.PointerCaptureLost += OnTrackCaptureLost;
		_surface.AddHandler(UIElement.PointerMovedEvent, new PointerEventHandler(OnSurfacePointerMoved), true);
		_surface.AddHandler(UIElement.PointerWheelChangedEvent, new PointerEventHandler(OnSurfaceWheel), true);
		_surface.ActualThemeChanged += delegate { UpdateThumb(); };
		_surface.SizeChanged += delegate { LayoutTrack(); };
		_surface.LayoutUpdated += OnSurfaceLayoutUpdated;
		_surface.Loaded += delegate
		{
			LayoutTrack();
			QueueScan();
		};
		ApplyThumbBrush(false);
	}

	public static void Attach(FrameworkElement surface, Canvas layer)
	{
		if (_instance == null)
		{
			Canvas host = layer;
			if (surface is Panel panel)
			{
				host = new Canvas
				{
					HorizontalAlignment = HorizontalAlignment.Stretch,
					VerticalAlignment = VerticalAlignment.Stretch,
					IsHitTestVisible = true
				};
				if (surface is Grid grid)
				{
					Grid.SetRow(host, 0);
					Grid.SetColumn(host, 0);
					Grid.SetRowSpan(host, Math.Max(1, grid.RowDefinitions.Count));
					Grid.SetColumnSpan(host, Math.Max(1, grid.ColumnDefinitions.Count));
				}
				Canvas.SetZIndex(host, 20000);
				panel.Children.Add(host);
			}
			_instance = new GlobalScrollOverlay(surface, host);
		}
	}

	private void LayoutTrack()
	{
		double w = _surface.ActualWidth;
		double h = _surface.ActualHeight;
		if (w <= 1.0 || h <= 1.0)
		{
			return;
		}
		if (_active == null || !_active.IsLoaded || !IsPageScroller(_active))
		{
			_active = PickBestScroller();
		}
		PositionTrack(_active);
		UpdateThumb();
	}

	private void PositionTrack(ScrollViewer? sv)
	{
		double w = _surface.ActualWidth;
		double h = _surface.ActualHeight;
		if (w <= 1.0 || h <= 1.0)
		{
			return;
		}
		double top = TopInset;
		double height = Math.Max(0.0, h - TopInset - BottomInset);
		if (sv != null && sv.IsLoaded)
		{
			try
			{
				Point origin = sv.TransformToVisual(_surface).TransformPoint(new Point(0.0, 0.0));
				double svTop = Math.Clamp(origin.Y, 0.0, h);
				double svHeight = Math.Min(sv.ActualHeight, h - svTop);
				if (svHeight > 1.0)
				{
					top = svTop + 6.0;
					height = Math.Max(0.0, svHeight - 12.0);
				}
			}
			catch
			{
			}
		}
		double left = Math.Max(0.0, w - TrackWidth);
		if (Math.Abs(Canvas.GetLeft(_track) - left) > 0.1)
		{
			Canvas.SetLeft(_track, left);
		}
		if (Math.Abs(Canvas.GetTop(_track) - top) > 0.1)
		{
			Canvas.SetTop(_track, top);
		}
		if (double.IsNaN(_track.Height) || Math.Abs(_track.Height - height) > 0.1)
		{
			_track.Height = height;
		}
	}

	private void OnSurfaceLayoutUpdated(object? sender, object e)
	{
		QueueScan();
	}

	private void QueueScan()
	{
		if (_scanQueued)
		{
			return;
		}
		_scanQueued = true;
		_surface.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, delegate
		{
			_scanQueued = false;
			ScanScrollers();
		});
	}

	private void ScanScrollers()
	{
		List<ScrollViewer> all = new List<ScrollViewer>();
		CollectScrollers(_surface, all);
		foreach (ScrollViewer sv in all)
		{
			if (IsPageScroller(sv))
			{
				HookScroller(sv);
			}
		}
		if (_active != null && (!_active.IsLoaded || !IsPageScroller(_active)))
		{
			_active = null;
		}
		if (_active == null)
		{
			_active = PickBestScroller();
		}
		PositionTrack(_active);
		UpdateThumb();
	}

	private static void CollectScrollers(DependencyObject node, List<ScrollViewer> list)
	{
		int count = VisualTreeHelper.GetChildrenCount(node);
		for (int i = 0; i < count; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(node, i);
			if (child is ScrollViewer sv)
			{
				list.Add(sv);
			}
			CollectScrollers(child, list);
		}
	}

	private static bool IsPageScroller(ScrollViewer sv)
	{
		return sv.IsLoaded
			&& sv.Visibility == Visibility.Visible
			&& sv.ActualWidth > 260.0
			&& sv.ActualHeight > 60.0;
	}

	private static bool IsScrollable(ScrollViewer sv)
	{
		return IsPageScroller(sv) && sv.ScrollableHeight > 0.5;
	}

	private void HookScroller(ScrollViewer sv)
	{
		if (_hooked.Contains(sv))
		{
			HideBuiltInBars(sv);
			return;
		}
		_hooked.Add(sv);
		sv.ViewChanged += OnScrollerViewChanged;
		sv.SizeChanged += delegate
		{
			if (ReferenceEquals(sv, _active))
			{
				HideBuiltInBars(sv);
				PositionTrack(sv);
				UpdateThumb();
			}
		};
		sv.Unloaded += delegate
		{
			_hooked.Remove(sv);
			if (ReferenceEquals(sv, _active))
			{
				_active = null;
			}
		};
		HideBuiltInBars(sv);
	}

	private void OnScrollerViewChanged(object? sender, ScrollViewerViewChangedEventArgs e)
	{
		if (sender is not ScrollViewer sv || !IsScrollable(sv))
		{
			return;
		}
		SetActive(sv);
		Flash();
	}

	private void HideBuiltInBars(ScrollViewer sv)
	{
		HideScrollBarsRecursive(sv);
		_surface.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, delegate { HideScrollBarsRecursive(sv); });
	}

	private static void HideScrollBarsRecursive(DependencyObject node)
	{
		int count = VisualTreeHelper.GetChildrenCount(node);
		for (int i = 0; i < count; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(node, i);
			if (child is ScrollBar bar)
			{
				if (bar.Opacity > 0.0)
				{
					bar.Opacity = 0.0;
				}
				bar.IsHitTestVisible = false;
			}
			HideScrollBarsRecursive(child);
		}
	}

	private void SetActive(ScrollViewer sv)
	{
		if (!IsPageScroller(sv))
		{
			return;
		}
		bool changed = !ReferenceEquals(_active, sv);
		_active = sv;
		HookScroller(sv);
		if (changed)
		{
			PositionTrack(sv);
			HideBuiltInBars(sv);
		}
		UpdateThumb();
	}

	private ScrollViewer? PickBestScroller()
	{
		List<ScrollViewer> all = new List<ScrollViewer>();
		CollectScrollers(_surface, all);
		ScrollViewer? best = null;
		double bestArea = 0.0;
		foreach (ScrollViewer sv in all)
		{
			if (!IsScrollable(sv))
			{
				continue;
			}
			double area = sv.ActualWidth * sv.ActualHeight;
			if (area > bestArea)
			{
				bestArea = area;
				best = sv;
			}
		}
		if (best != null)
		{
			HookScroller(best);
		}
		return best;
	}

	private ScrollViewer? FindScrollerAt(object? source)
	{
		DependencyObject? node = source as DependencyObject;
		while (node != null)
		{
			if (node is ScrollViewer sv && IsScrollable(sv))
			{
				return sv;
			}
			node = VisualTreeHelper.GetParent(node);
		}
		return null;
	}

	private void OnSurfacePointerMoved(object sender, PointerRoutedEventArgs e)
	{
		if (_dragging)
		{
			return;
		}
		ScrollViewer? sv = FindScrollerAt(e.OriginalSource);
		if (sv != null && !ReferenceEquals(sv, _active))
		{
			SetActive(sv);
		}
	}

	private void OnSurfaceWheel(object sender, PointerRoutedEventArgs e)
	{
		ScrollViewer? sv = FindScrollerAt(e.OriginalSource) ?? PickBestScroller();
		if (sv != null)
		{
			SetActive(sv);
		}
	}

	private void OnTrackEntered(object sender, PointerRoutedEventArgs e)
	{
		_hover = true;
		ScrollViewer? sv = _active != null && IsScrollable(_active) ? _active : PickBestScroller();
		if (sv != null)
		{
			SetActive(sv);
		}
		UpdateThumb();
	}

	private void OnTrackExited(object sender, PointerRoutedEventArgs e)
	{
		_hover = false;
		if (!_dragging)
		{
			UpdateThumb();
		}
	}

	private void OnTrackPressed(object sender, PointerRoutedEventArgs e)
	{
		var point = e.GetCurrentPoint(_track);
		if (!point.Properties.IsLeftButtonPressed)
		{
			return;
		}
		ScrollViewer? sv = _active != null && IsScrollable(_active) ? _active : PickBestScroller();
		if (sv == null)
		{
			return;
		}
		SetActive(sv);
		if (_track.CapturePointer(e.Pointer))
		{
			double y = point.Position.Y;
			_thumbTop = Canvas.GetTop(_thumb);
			_thumbHeight = _thumb.Height;
			_dragging = true;
			if (y >= _thumbTop && y <= _thumbTop + _thumbHeight)
			{
				_dragGrabOffset = y - _thumbTop;
			}
			else
			{
				_dragGrabOffset = _thumbHeight * 0.5;
				ScrollToTrackY(sv, y - _dragGrabOffset);
			}
			e.Handled = true;
			_hideTimer.Stop();
			_reveal = true;
			UpdateThumb();
		}
	}

	private void OnTrackMoved(object sender, PointerRoutedEventArgs e)
	{
		if (!_dragging || _active == null || !IsScrollable(_active))
		{
			return;
		}
		double y = e.GetCurrentPoint(_track).Position.Y;
		ScrollToTrackY(_active, y - _dragGrabOffset);
		e.Handled = true;
	}

	private void ScrollToTrackY(ScrollViewer sv, double desiredTop)
	{
		double trackHeight = _track.Height;
		double thumbHeight = Math.Max(1.0, _thumb.Height);
		double travel = trackHeight - thumbHeight;
		if (travel <= 0.5)
		{
			return;
		}
		double clampedTop = Math.Clamp(desiredTop, 0.0, travel);
		double ratio = clampedTop / travel;
		double targetOffset = ratio * sv.ScrollableHeight;
		sv.ChangeView(null, targetOffset, null, true);
		Canvas.SetTop(_thumb, clampedTop);
	}

	private void OnTrackReleased(object sender, PointerRoutedEventArgs e)
	{
		if (!_dragging)
		{
			return;
		}
		_dragging = false;
		_track.ReleasePointerCaptures();
		e.Handled = true;
		Flash();
	}

	private void OnTrackCanceled(object sender, PointerRoutedEventArgs e)
	{
		_dragging = false;
		UpdateThumb();
	}

	private void OnTrackCaptureLost(object sender, PointerRoutedEventArgs e)
	{
		_dragging = false;
		UpdateThumb();
	}

	private void Flash()
	{
		_reveal = true;
		_hideTimer.Stop();
		_hideTimer.Start();
		UpdateThumb();
	}

	private ScrollViewer? ApplyThumbBrush(bool emphasized)
	{
		ScrollViewer? sv = _active != null && IsScrollable(_active) ? _active : null;
		if (sv == null)
		{
			if (_thumb.Opacity > 0.01)
			{
				_thumb.Opacity = 0.0;
			}
			return null;
		}
		double trackHeight = _track.Height;
		double viewport = sv.ViewportHeight;
		double extent = sv.ExtentHeight;
		double scrollable = sv.ScrollableHeight;
		if (trackHeight <= 1.0 || viewport <= 0.0 || extent <= viewport + 0.5 || scrollable <= 0.5)
		{
			if (_thumb.Opacity > 0.01)
			{
				_thumb.Opacity = 0.0;
			}
			return sv;
		}
		double thumbHeight = Math.Clamp(trackHeight * viewport / extent, 30.0, trackHeight);
		double ratio = Math.Clamp(sv.VerticalOffset / scrollable, 0.0, 1.0);
		double top = (trackHeight - thumbHeight) * ratio;
		if (Math.Abs(Canvas.GetTop(_thumb) - top) > 0.1)
		{
			Canvas.SetTop(_thumb, top);
		}
		if (double.IsNaN(_thumb.Height) || Math.Abs(_thumb.Height - thumbHeight) > 0.1)
		{
			_thumb.Height = thumbHeight;
		}
		double width = emphasized ? 6.0 : 4.0;
		double thumbLeft = TrackWidth - width - ThumbMargin;
		if (Math.Abs(_thumb.Width - width) > 0.01)
		{
			_thumb.Width = width;
			_thumb.CornerRadius = new CornerRadius(width * 0.5);
		}
		if (Math.Abs(Canvas.GetLeft(_thumb) - thumbLeft) > 0.1)
		{
			Canvas.SetLeft(_thumb, thumbLeft);
		}
		double opacity = emphasized ? 0.86 : 0.56;
		if (Math.Abs(_thumb.Opacity - opacity) > 0.01)
		{
			_thumb.Opacity = opacity;
		}
		bool dark = _surface.ActualTheme == ElementTheme.Dark;
		if (!_brushesReady || _brushDark != dark)
		{
			_brushesReady = true;
			_brushDark = dark;
			_thumbBrushNormal = OfficialTheme.Brush(dark, "TextFillColorSecondaryBrush", "TextFillColorSecondary");
			_thumbBrushEmphasized = OfficialTheme.Brush(dark, "TextFillColorPrimaryBrush", "TextFillColorPrimary");
		}
		Brush targetBrush = emphasized ? _thumbBrushEmphasized : _thumbBrushNormal;
		if (!ReferenceEquals(_thumb.Background, targetBrush))
		{
			_thumb.Background = targetBrush;
		}
		return sv;
	}

	private void UpdateThumb()
	{
		if (_active == null || !_active.IsLoaded || !IsPageScroller(_active) || !IsScrollable(_active))
		{
			ScrollViewer? sv = PickBestScroller();
			if (sv != null && !ReferenceEquals(sv, _active))
			{
				_active = sv;
				PositionTrack(sv);
			}
		}
		bool emphasized = _hover || _dragging || _reveal;
		ApplyThumbBrush(emphasized);
	}
}