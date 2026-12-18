using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using WinRT.Interop;
using Windows.Foundation;

namespace YingLong.Shell.Services;

internal sealed class MiddleClickScrolling
{
	private struct POINT
	{
		public int X;

		public int Y;
	}

	private const double DeadZone = 10.0;

	private const double Gain = 0.35;

	private const double MaxStep = 70.0;

	private const double AnchorSize = 32.0;

	private static MiddleClickScrolling? _instance;

	private readonly FrameworkElement _surface;

	private readonly Canvas _layer;

	private readonly Border _anchor;

	private readonly TextBlock _anchorText;

	private readonly DispatcherQueueTimer _timer;

	private readonly nint _window;

	private ScrollViewer? _target;

	private Point _origin;

	private Point _pointer;

	private uint _pointerId;

	private MiddleClickScrolling(Window window, FrameworkElement surface, Canvas layer)
	{
		_surface = surface;
		_layer = layer;
		_window = WindowNative.GetWindowHandle(window);
		_anchor = BuildAnchor(out _anchorText);
		layer.Children.Add(_anchor);
		_timer = surface.DispatcherQueue.CreateTimer();
		_timer.Interval = TimeSpan.FromMilliseconds(16L);
		_timer.IsRepeating = true;
		_timer.Tick += OnTick;
		surface.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler(OnPressed), handledEventsToo: true);
		surface.AddHandler(UIElement.PointerMovedEvent, new PointerEventHandler(OnMoved), handledEventsToo: true);
		surface.AddHandler(UIElement.PointerReleasedEvent, new PointerEventHandler(OnReleased), handledEventsToo: true);
		surface.AddHandler(UIElement.PointerCanceledEvent, new PointerEventHandler(OnReleased), handledEventsToo: true);
		surface.AddHandler(UIElement.PointerCaptureLostEvent, new PointerEventHandler(OnReleased), handledEventsToo: true);
	}

	public static void Attach(Window window, FrameworkElement surface, Canvas layer)
	{
		if (_instance == null)
		{
			_instance = new MiddleClickScrolling(window, surface, layer);
		}
	}

	private static Border BuildAnchor(out TextBlock label)
	{
		label = new TextBlock
		{
			Text = "⇕",
			FontSize = 14.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		Border border = new Border
		{
			Width = 32.0,
			Height = 32.0,
			CornerRadius = new CornerRadius(16.0),
			BorderThickness = new Thickness(1.0),
			Opacity = 0.94,
			Visibility = Visibility.Collapsed,
			IsHitTestVisible = false,
			Child = label
		};
		if (Application.Current.Resources.TryGetValue("CardBackgroundFillColorDefaultBrush", out var value) && value is Brush background)
		{
			border.Background = background;
		}
		if (Application.Current.Resources.TryGetValue("CardStrokeColorDefaultBrush", out var value2) && value2 is Brush borderBrush)
		{
			border.BorderBrush = borderBrush;
		}
		return border;
	}

	private void OnPressed(object sender, PointerRoutedEventArgs e)
	{
		if (!e.GetCurrentPoint(_surface).Properties.IsMiddleButtonPressed)
		{
			return;
		}
		if ((object)_target != null)
		{
			Stop();
			e.Handled = true;
			return;
		}
		ScrollViewer scrollViewer = FindScrollViewer(e.OriginalSource as DependencyObject);
		if ((object)scrollViewer != null)
		{
			Point position = e.GetCurrentPoint(scrollViewer).Position;
			_target = scrollViewer;
			_origin = position;
			_pointer = position;
			_pointerId = e.Pointer.PointerId;
			ShowAnchor(scrollViewer, position);
			_timer.Start();
			_surface.CapturePointer(e.Pointer);
			e.Handled = true;
		}
	}

	private void OnMoved(object sender, PointerRoutedEventArgs e)
	{
		if ((object)_target != null && e.Pointer.PointerId == _pointerId)
		{
			_pointer = e.GetCurrentPoint(_target).Position;
			e.Handled = true;
		}
	}

	private void OnReleased(object sender, PointerRoutedEventArgs e)
	{
		if ((object)_target != null && e.Pointer.PointerId == _pointerId)
		{
			Stop();
		}
	}

	private void OnTick(DispatcherQueueTimer sender, object args)
	{
		ScrollViewer target = _target;
		if ((object)target == null)
		{
			return;
		}
		RefreshPointer(target);
		double num = Step(_pointer.Y - _origin.Y);
		double num2 = Step(_pointer.X - _origin.X);
		if (num != 0.0 || num2 != 0.0)
		{
			double num3 = Math.Clamp(target.VerticalOffset + num, 0.0, target.ScrollableHeight);
			double num4 = Math.Clamp(target.HorizontalOffset + num2, 0.0, target.ScrollableWidth);
			if (!(Math.Abs(num3 - target.VerticalOffset) < 0.5) || !(Math.Abs(num4 - target.HorizontalOffset) < 0.5))
			{
				target.ChangeView(num4, num3, null, disableAnimation: true);
			}
		}
	}

	private static double Step(double delta)
	{
		double num = Math.Abs(delta) - 10.0;
		if (num <= 0.0)
		{
			return 0.0;
		}
		double num2 = Math.Min(num * 0.35, 70.0);
		if (!(delta < 0.0))
		{
			return num2;
		}
		return 0.0 - num2;
	}

	private void RefreshPointer(ScrollViewer view)
	{
		if (_window == IntPtr.Zero || !GetCursorPos(out var point))
		{
			return;
		}
		POINT point2 = default;
		if (ClientToScreen(_window, ref point2))
		{
			double num = _surface.XamlRoot?.RasterizationScale ?? 1.0;
			if (num <= 0.0)
			{
				num = 1.0;
			}
			Point point3 = new Point((double)(point.X - point2.X) / num, (double)(point.Y - point2.Y) / num);
			Point point4 = view.TransformToVisual(_surface).TransformPoint(new Point(0f, 0f));
			_pointer = new Point(point3.X - point4.X, point3.Y - point4.Y);
		}
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetCursorPos(out POINT point);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ClientToScreen(nint window, ref POINT point);

	private void ShowAnchor(ScrollViewer scroller, Point origin)
	{
		Point point = scroller.TransformToVisual(_layer).TransformPoint(origin);
		Canvas.SetLeft(_anchor, point.X - 16.0);
		Canvas.SetTop(_anchor, point.Y - 16.0);
		_anchor.Visibility = Visibility.Visible;
	}

	private void Stop()
	{
		_timer.Stop();
		_anchor.Visibility = Visibility.Collapsed;
		_target = null;
		_surface.ReleasePointerCaptures();
	}

	private static ScrollViewer? FindScrollViewer(DependencyObject? node)
	{
		while ((object)node != null)
		{
			if (node is ScrollViewer scrollViewer && (scrollViewer.ScrollableHeight > 0.0 || scrollViewer.ScrollableWidth > 0.0))
			{
				return scrollViewer;
			}
			node = VisualTreeHelper.GetParent(node);
		}
		return null;
	}
}
