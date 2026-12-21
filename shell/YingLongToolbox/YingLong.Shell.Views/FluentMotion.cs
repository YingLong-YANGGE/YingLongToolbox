using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.Foundation;
using Windows.UI;

namespace YingLong.Shell.Views;

/// <summary>
/// Small, shared Fluent-style motion helpers for the custom card UI.
/// Keeps animations short, subtle and interruptible.
/// </summary>
internal static class FluentMotion
{
	private sealed class FadeState
	{
		public int Version;
	}

	private sealed class ExpandState
	{
		public Storyboard? Board;

		public RectangleGeometry? Clip;

		public SizeChangedEventHandler? SizeHandler;

		public EventHandler<object>? LayoutHandler;
	}

	private sealed class BrushState
	{
		public Storyboard? Board;
	}

	private static readonly ConditionalWeakTable<FrameworkElement, FadeState> FadeStates = new ConditionalWeakTable<FrameworkElement, FadeState>();

	private static readonly ConditionalWeakTable<Border, ExpandState> ExpandStates = new ConditionalWeakTable<Border, ExpandState>();

	private static readonly ConditionalWeakTable<SolidColorBrush, BrushState> BrushStates = new ConditionalWeakTable<SolidColorBrush, BrushState>();

	private static CubicEase EaseOut()
	{
		return new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
	}

	private static CubicEase EaseIn()
	{
		return new CubicEase
		{
			EasingMode = EasingMode.EaseIn
		};
	}

	private static TimeSpan Ms(double value)
	{
		return TimeSpan.FromMilliseconds(value);
	}

	public static void AnimateColor(SolidColorBrush brush, Color to, double durationMs = 120.0)
	{
		if (brush == null)
		{
			return;
		}
		BrushState state = BrushStates.GetOrCreateValue(brush);
		state.Board?.Stop();
		state.Board = null;
		Color from = brush.Color;
		if (durationMs <= 0.0 || from.Equals(to))
		{
			brush.Color = to;
			return;
		}
		ColorAnimation animation = new ColorAnimation
		{
			From = from,
			To = to,
			Duration = Ms(durationMs),
			EasingFunction = EaseOut()
		};
		Storyboard.SetTarget(animation, brush);
		Storyboard.SetTargetProperty(animation, "Color");
		Storyboard board = new Storyboard();
		board.Children.Add(animation);
		state.Board = board;
		board.Completed += delegate
		{
			if (ReferenceEquals(state.Board, board))
			{
				brush.Color = to;
				state.Board = null;
			}
		};
		board.Begin();
	}

	public static void AnimateRotation(RotateTransform? transform, double angle, bool animate, double durationMs = 180.0)
	{
		if (transform == null)
		{
			return;
		}
		if (!animate || Math.Abs(transform.Angle - angle) < 0.01)
		{
			transform.Angle = angle;
			return;
		}
		DoubleAnimation animation = new DoubleAnimation
		{
			From = transform.Angle,
			To = angle,
			Duration = Ms(durationMs),
			EasingFunction = EaseOut()
		};
		Storyboard.SetTarget(animation, transform);
		Storyboard.SetTargetProperty(animation, "Angle");
		Storyboard board = new Storyboard();
		board.Children.Add(animation);
		board.Completed += delegate
		{
			transform.Angle = angle;
		};
		board.Begin();
	}

	public static void FadeSlideIn(FrameworkElement target, double offsetY = 8.0, double durationMs = 170.0)
	{
		if (target == null || durationMs <= 0.0)
		{
			return;
		}
		try
		{
			ElementCompositionPreview.SetIsTranslationEnabled(target, true);
			Visual visual = ElementCompositionPreview.GetElementVisual(target);
			if (visual == null)
			{
				return;
			}
			FadeState state = FadeStates.GetOrCreateValue(target);
			state.Version++;
			int version = state.Version;
			Compositor compositor = visual.Compositor;
			CubicBezierEasingFunction easing = compositor.CreateCubicBezierEasingFunction(new Vector2(0.1f, 0.9f), new Vector2(0.2f, 1f));
			visual.StopAnimation("Opacity");
			visual.StopAnimation("Translation");
			ScalarKeyFrameAnimation opacity = compositor.CreateScalarKeyFrameAnimation();
			opacity.InsertKeyFrame(0f, 0f);
			opacity.InsertKeyFrame(1f, 1f, easing);
			opacity.Duration = Ms(durationMs);
			visual.StartAnimation("Opacity", opacity);
			if (Math.Abs(offsetY) > 0.01)
			{
				Vector3KeyFrameAnimation slide = compositor.CreateVector3KeyFrameAnimation();
				slide.InsertKeyFrame(0f, new Vector3(0f, (float)offsetY, 0f));
				slide.InsertKeyFrame(1f, Vector3.Zero, easing);
				slide.Duration = Ms(durationMs);
				visual.StartAnimation("Translation", slide);
			}
			DispatcherQueue? queue = target.DispatcherQueue;
			if (queue != null)
			{
				DispatcherQueueTimer timer = queue.CreateTimer();
				timer.Interval = Ms(durationMs + 40.0);
				timer.IsRepeating = false;
				timer.Tick += delegate
				{
					timer.Stop();
					if (state.Version != version)
					{
						return;
					}
					visual.StopAnimation("Opacity");
					visual.StopAnimation("Translation");
					visual.Opacity = 1f;
					target.Translation = Vector3.Zero;
				};
				timer.Start();
			}
		}
		catch
		{
		}
	}

	public static void SetExpanded(Border host, bool expand, bool animate)
	{
		if (host == null)
		{
			return;
		}
		ExpandState state = ExpandStates.GetOrCreateValue(host);
		state.Board?.Stop();
		state.Board = null;
		if (!animate || !host.IsLoaded)
		{
			host.Height = double.NaN;
			host.Clip = null;
			host.Opacity = 1.0;
			host.Visibility = (expand ? Visibility.Visible : Visibility.Collapsed);
			return;
		}
		double targetHeight;
		if (expand)
		{
			host.Visibility = Visibility.Visible;
			host.Height = double.NaN;
			host.UpdateLayout();
			targetHeight = host.ActualHeight;
			if (targetHeight <= 0.5)
			{
				double width = (host.ActualWidth > 1.0) ? host.ActualWidth : 900.0;
				host.Measure(new Size(width, double.PositiveInfinity));
				targetHeight = host.DesiredSize.Height;
			}
			if (targetHeight <= 0.5)
			{
				host.Height = double.NaN;
				host.Opacity = 1.0;
				host.Clip = null;
				return;
			}
			host.Height = 0.0;
		}
		else
		{
			if (host.Visibility != Visibility.Visible)
			{
				host.Height = double.NaN;
				host.Clip = null;
				host.Opacity = 1.0;
				return;
			}
			targetHeight = host.ActualHeight;
			if (targetHeight <= 0.5)
			{
				host.Visibility = Visibility.Collapsed;
				host.Height = double.NaN;
				host.Opacity = 1.0;
				host.Clip = null;
				return;
			}
			host.Height = targetHeight;
		}
		if (state.Clip == null)
		{
			state.Clip = new RectangleGeometry();
		}
		host.Clip = state.Clip;
		if (state.SizeHandler == null)
		{
			state.SizeHandler = delegate
			{
				SyncClip(host, state);
			};
			host.SizeChanged += state.SizeHandler;
		}
		if (state.LayoutHandler == null)
		{
			state.LayoutHandler = delegate
			{
				SyncClip(host, state);
			};
			host.LayoutUpdated += state.LayoutHandler;
		}
		SyncClip(host, state);
		DoubleAnimation heightAnimation = new DoubleAnimation
		{
			From = (expand ? 0.0 : targetHeight),
			To = (expand ? targetHeight : 0.0),
			Duration = Ms(expand ? 220.0 : 170.0),
			EnableDependentAnimation = true,
			EasingFunction = (expand ? EaseOut() : EaseIn())
		};
		Storyboard.SetTarget(heightAnimation, host);
		Storyboard.SetTargetProperty(heightAnimation, "Height");
		DoubleAnimation opacityAnimation = new DoubleAnimation
		{
			From = (expand ? 0.0 : 1.0),
			To = (expand ? 1.0 : 0.0),
			Duration = Ms(expand ? 150.0 : 130.0),
			EasingFunction = EaseOut()
		};
		Storyboard.SetTarget(opacityAnimation, host);
		Storyboard.SetTargetProperty(opacityAnimation, "Opacity");
		Storyboard board = new Storyboard();
		board.Children.Add(heightAnimation);
		board.Children.Add(opacityAnimation);
		state.Board = board;
		board.Completed += delegate
		{
			if (ReferenceEquals(state.Board, board))
			{
				state.Board = null;
				host.Height = double.NaN;
				host.Opacity = 1.0;
				host.Clip = null;
				if (!expand)
				{
					host.Visibility = Visibility.Collapsed;
				}
				if (state.SizeHandler != null)
				{
					host.SizeChanged -= state.SizeHandler;
					state.SizeHandler = null;
				}
				if (state.LayoutHandler != null)
				{
					host.LayoutUpdated -= state.LayoutHandler;
					state.LayoutHandler = null;
				}
			}
		};
		board.Begin();
	}

	private static void SyncClip(Border host, ExpandState state)
	{
		if (state.Clip == null)
		{
			return;
		}
		double height = host.Height;
		if (double.IsNaN(height))
		{
			height = host.ActualHeight;
		}
		if (host.ActualWidth > 0.0)
		{
			state.Clip.Rect = new Rect(0.0, 0.0, host.ActualWidth, Math.Max(0.0, height));
		}
	}

	public static void AttachPressScale(FrameworkElement target, float pressedScale = 0.985f)
	{
		if (target == null)
		{
			return;
		}
		target.PointerPressed += delegate
		{
			AnimateScale(target, pressedScale, 90.0);
		};
		target.PointerReleased += delegate
		{
			AnimateScale(target, 1f, 160.0);
		};
		target.PointerCanceled += delegate
		{
			AnimateScale(target, 1f, 160.0);
		};
		target.PointerCaptureLost += delegate
		{
			AnimateScale(target, 1f, 160.0);
		};
		target.PointerExited += delegate
		{
			AnimateScale(target, 1f, 160.0);
		};
	}

	private static void AnimateScale(FrameworkElement target, float scale, double durationMs)
	{
		try
		{
			Visual visual = ElementCompositionPreview.GetElementVisual(target);
			if (visual == null)
			{
				return;
			}
			float width = (float)target.ActualWidth;
			float height = (float)target.ActualHeight;
			if (width <= 0f || height <= 0f)
			{
				return;
			}
			visual.CenterPoint = new Vector3(width * 0.5f, height * 0.5f, 0f);
			Compositor compositor = visual.Compositor;
			CubicBezierEasingFunction easing = compositor.CreateCubicBezierEasingFunction(new Vector2(0.1f, 0.9f), new Vector2(0.2f, 1f));
			Vector3KeyFrameAnimation animation = compositor.CreateVector3KeyFrameAnimation();
			animation.InsertKeyFrame(1f, new Vector3(scale, scale, 1f), easing);
			animation.Duration = Ms(durationMs);
			visual.StartAnimation("Scale", animation);
		}
		catch
		{
		}
	}
}