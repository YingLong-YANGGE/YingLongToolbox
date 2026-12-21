using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using YingLong.Shell.Services;
using Windows.Foundation;
using Windows.System;
using Windows.UI;

namespace YingLong.Shell.Views;

/// <summary>
/// 让 StackPanel 内的项支持按住直接拖动排序：半透明浮层跟手，目标位置显示暖金插入线，
/// 松手后回调新的 key 顺序；拖出区域或按 Esc 取消。
/// </summary>
internal sealed class ReorderDrag
{
	private sealed class Slot
	{
		public string Key = string.Empty;

		public Button Button = null!;

		public FrameworkElement Container = null!;

		public FrameworkElement ProxyContent = null!;
	}

	private readonly StackPanel _stack;

	private readonly ScrollViewer? _scroller;

	private readonly Func<string, FrameworkElement> _proxyFactory;

	private readonly Action<List<string>> _onDrop;

	private readonly List<Slot> _slots = new List<Slot>();

	private Slot? _pressed;

	private bool _dragging;

	private Point _startPoint;

	private Popup? _popup;

	private Border? _insertLine;

	private int _targetIndex;

	private DateTime _lastDragEndUtc;

	public bool ConsumeSuppressedClick()
	{
		return _dragging || (DateTime.UtcNow - _lastDragEndUtc).TotalMilliseconds < 350.0;
	}

	public ReorderDrag(StackPanel stack, ScrollViewer? scroller, Func<string, FrameworkElement> proxyFactory, Action<List<string>> onDrop)
	{
		_stack = stack;
		_scroller = scroller;
		_proxyFactory = proxyFactory;
		_onDrop = onDrop;
	}

	public void Reset()
	{
		CleanupDrag();
		_slots.Clear();
	}

	public void Attach(string key, Button button, FrameworkElement container, bool allowDrag)
	{
		Slot slot = new Slot
		{
			Key = key,
			Button = button,
			Container = container
		};
		_slots.Add(slot);
		if (!allowDrag)
		{
			return;
		}
		slot.ProxyContent = _proxyFactory(key);
		button.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler(delegate(object _, PointerRoutedEventArgs e)
		{
			if (!e.GetCurrentPoint(button).Properties.IsLeftButtonPressed)
			{
				return;
			}
			_pressed = slot;
			_startPoint = e.GetCurrentPoint(_stack).Position;
			try
			{
				button.CapturePointer(e.Pointer);
				button.Focus(FocusState.Pointer);
			}
			catch
			{
			}
		}), true);
		button.AddHandler(UIElement.PointerMovedEvent, new PointerEventHandler(delegate(object _, PointerRoutedEventArgs e)
		{
			if (_pressed == null || !ReferenceEquals(_pressed, slot))
			{
				return;
			}
			Point point = e.GetCurrentPoint(_stack).Position;
			if (!_dragging)
			{
				double dx = point.X - _startPoint.X;
				double dy = point.Y - _startPoint.Y;
				if (dx * dx + dy * dy < 64.0)
				{
					return;
				}
				BeginDrag(e);
			}
			e.Handled = true;
			UpdateDrag(e, point);
		}), true);
		button.AddHandler(UIElement.PointerReleasedEvent, new PointerEventHandler(delegate(object _, PointerRoutedEventArgs e)
		{
			if (!ReferenceEquals(_pressed, slot))
			{
				return;
			}
			bool wasDragging = _dragging;
			if (wasDragging)
			{
				CompleteDrag();
				e.Handled = true;
			}
			EndInteraction(button, e.Pointer);
		}), true);
		button.AddHandler(UIElement.PointerCanceledEvent, new PointerEventHandler(delegate(object _, PointerRoutedEventArgs e)
		{
			if (ReferenceEquals(_pressed, slot))
			{
				CancelDrag();
				EndInteraction(button, e.Pointer);
			}
		}), true);
				button.KeyDown += delegate(object _, KeyRoutedEventArgs e)
		{
			if (e.Key == VirtualKey.Escape && _dragging)
			{
				CancelDrag();
				EndInteraction(button, null);
				e.Handled = true;
			}
		};
	}

	private void BeginDrag(PointerRoutedEventArgs e)
	{
		if (_pressed == null)
		{
			return;
		}
		_dragging = true;
		_targetIndex = GetNonDraggedIndex(_pressed);
		Color dragAccent = ThemeService.AccentColor(!ThemeService.IsLight());
		_popup = new Popup
		{
			XamlRoot = _stack.XamlRoot,
			IsHitTestVisible = false,
			LightDismissOverlayMode = LightDismissOverlayMode.Off,
			Child = new Border
			{
				Background = OfficialTheme.Brush(!ThemeService.IsLight(), "SolidBackgroundFillColorTertiaryBrush", "SolidBackgroundFillColorTertiary"),
				BorderBrush = new SolidColorBrush(Color.FromArgb(180, dragAccent.R, dragAccent.G, dragAccent.B)),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(6.0),
				Padding = new Thickness(10.0, 6.0, 10.0, 6.0),
				Opacity = 0.9,
				Child = _pressed.ProxyContent
			}
		};
		try
		{
			_popup.IsOpen = true;
		}
		catch
		{
			_popup = null;
		}
		ShowInsertLine();
	}

	private void UpdateDrag(PointerRoutedEventArgs e, Point point)
	{
		if (!_dragging || _pressed == null)
		{
			return;
		}
		Point outside = e.GetCurrentPoint(_stack).Position;
		if (outside.X < -28.0 || outside.Y < -28.0 || outside.X > _stack.ActualWidth + 28.0 || outside.Y > _stack.ActualHeight + 28.0)
		{
			CancelDrag();
			return;
		}
		MovePopup(e);
		AutoScroll(outside);
		bool horizontal = _stack.Orientation == Orientation.Horizontal;
		int target = 0;
		for (int i = 0; i < _slots.Count; i++)
		{
			Slot slot = _slots[i];
			if (ReferenceEquals(slot, _pressed) || !slot.Container.IsLoaded)
			{
				continue;
			}
			double center = 0.0;
			try
			{
				Point origin = slot.Container.TransformToVisual(_stack).TransformPoint(new Point(0.0, 0.0));
				center = (horizontal ? origin.X + slot.Container.ActualWidth / 2.0 : origin.Y + slot.Container.ActualHeight / 2.0);
			}
			catch
			{
				continue;
			}
			double pointer = (horizontal ? point.X : point.Y);
			if (pointer > center)
			{
				target++;
			}
		}
		if (target != _targetIndex)
		{
			_targetIndex = target;
			ShowInsertLine();
		}
	}

	private void AutoScroll(Point point)
	{
		if (_scroller == null)
		{
			return;
		}
		bool horizontal = _stack.Orientation == Orientation.Horizontal;
		double edge = 54.0;
		double before = horizontal ? _scroller.HorizontalOffset : _scroller.VerticalOffset;
		double max = horizontal ? _scroller.ScrollableWidth : _scroller.ScrollableHeight;
		double next = before;
		if (horizontal)
		{
			if (point.X < edge)
			{
				next = Math.Max(0.0, before - 26.0);
			}
			else if (point.X > _scroller.ActualWidth - edge)
			{
				next = Math.Min(max, before + 26.0);
			}
			if (next != before)
			{
				_scroller.ChangeView(next, null, null, true);
			}
		}
		else
		{
			if (point.Y < edge)
			{
				next = Math.Max(0.0, before - 26.0);
			}
			else if (point.Y > _scroller.ActualHeight - edge)
			{
				next = Math.Min(max, before + 26.0);
			}
			if (next != before)
			{
				_scroller.ChangeView(null, next, null, true);
			}
		}
	}

	private void MovePopup(PointerRoutedEventArgs e)
	{
		if (_popup != null)
		{
			try
			{
				Point root = e.GetCurrentPoint(null).Position;
				double w = 120.0;
				_popup.HorizontalOffset = Math.Max(0.0, root.X - w / 2.0);
				_popup.VerticalOffset = Math.Max(0.0, root.Y - 20.0);
			}
			catch
			{
			}
		}
	}

	private List<Slot> NonDraggedSlots()
	{
		return _slots.Where((Slot s) => !ReferenceEquals(s, _pressed)).ToList();
	}

	private int GetNonDraggedIndex(Slot slot)
	{
		int index = 0;
		for (int i = 0; i < _slots.Count; i++)
		{
			if (ReferenceEquals(_slots[i], slot))
			{
				return index;
			}
			index++;
		}
		return index;
	}

	private void ShowInsertLine()
	{
		if (_pressed == null)
		{
			return;
		}
		if (_insertLine != null)
		{
			_stack.Children.Remove(_insertLine);
		}
		bool horizontal = _stack.Orientation == Orientation.Horizontal;
		Border line = new Border
		{
			Background = new SolidColorBrush(ThemeService.AccentColor(!ThemeService.IsLight())),
			IsHitTestVisible = false
		};
		if (horizontal)
		{
			line.Width = 2.0;
			line.Height = 26.0;
			line.CornerRadius = new CornerRadius(1.0);
			line.VerticalAlignment = VerticalAlignment.Center;
			line.Margin = new Thickness(2.0, 0.0, 2.0, 0.0);
		}
		else
		{
			line.Height = 2.0;
			line.HorizontalAlignment = HorizontalAlignment.Stretch;
			line.CornerRadius = new CornerRadius(1.0);
			line.Margin = new Thickness(0.0, 2.0, 0.0, 2.0);
		}
		List<Slot> others = NonDraggedSlots();
		int clamped = Math.Clamp(_targetIndex, 0, others.Count);
		int childIndex;
		if (clamped >= others.Count)
		{
			childIndex = _stack.Children.Count;
		}
		else
		{
			childIndex = _stack.Children.IndexOf(others[clamped].Container);
			if (childIndex < 0)
			{
				childIndex = _stack.Children.Count;
			}
		}
		_stack.Children.Insert(childIndex, line);
		_insertLine = line;
	}

	private void CompleteDrag()
	{
		if (!_dragging || _pressed == null)
		{
			return;
		}
		List<string> keys = _slots.Select((Slot s) => s.Key).Where((string k) => k != _pressed.Key).ToList();
		int index = Math.Clamp(_targetIndex, 0, keys.Count);
		keys.Insert(index, _pressed.Key);
		bool changed = !keys.SequenceEqual(_slots.Select((Slot s) => s.Key));
		_lastDragEndUtc = DateTime.UtcNow;
		CleanupDrag();
		if (changed)
		{
			_onDrop(keys);
		}
	}

	private void CancelDrag()
	{
		if (_dragging)
		{
			_lastDragEndUtc = DateTime.UtcNow;
		}
		CleanupDrag();
	}

	private void EndInteraction(Button button, Pointer? pointer)
	{
		_pressed = null;
		_dragging = false;
		try
		{
			if (pointer != null)
			{
				button.ReleasePointerCapture(pointer);
			}
		}
		catch
		{
		}
	}

	private void CleanupDrag()
	{
		if (_insertLine != null)
		{
			_stack.Children.Remove(_insertLine);
			_insertLine = null;
		}
		if (_popup != null)
		{
			try
			{
				_popup.IsOpen = false;
			}
			catch
			{
			}
			_popup = null;
		}
		_dragging = false;
	}
}