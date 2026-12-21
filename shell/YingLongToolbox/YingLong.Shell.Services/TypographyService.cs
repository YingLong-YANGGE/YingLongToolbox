using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI.Text;
using YingLong.Shell.Backdrops;

namespace YingLong.Shell.Services;

internal static class TypographyService
{
	private static readonly ConditionalWeakTable<DependencyObject, object> Originals = new ConditionalWeakTable<DependencyObject, object>();

	private static readonly FontFamily FixedIcons = new FontFamily("Segoe Fluent Icons,Segoe MDL2 Assets");

	private static readonly string[] TextColorKeys = new string[4] { "TextFillColorPrimary", "TextFillColorSecondary", "TextFillColorTertiary", "TextFillColorDisabled" };

	private static readonly string[] ButtonColorKeys = new string[4] { "ButtonForeground", "ButtonForegroundPointerOver", "ButtonForegroundPressed", "ButtonForegroundDisabled" };

	private static readonly string[] ControlColorKeys = new string[12]
	{
		"TextControlForeground", "TextControlForegroundPointerOver", "TextControlForegroundFocused", "TextControlForegroundDisabled",
		"TextControlPlaceholderForeground", "TextControlPlaceholderForegroundPointerOver", "TextControlPlaceholderForegroundFocused",
		"ToggleSwitchForeground", "ToggleSwitchContentForeground",
		"ComboBoxForeground", "ComboBoxForegroundPointerOver", "ComboBoxForegroundDisabled"
	};

	private static ResourceDictionary? _themeOverride;

	private sealed class ForegroundBackup
	{
		public Brush? Value { get; set; }
	}

	private static readonly System.Collections.Generic.List<WeakReference<DependencyObject>> AppliedTargets = new System.Collections.Generic.List<WeakReference<DependencyObject>>();

	private static readonly ConditionalWeakTable<DependencyObject, ForegroundBackup> ForegroundBackups = new ConditionalWeakTable<DependencyObject, ForegroundBackup>();

	public static void ApplyTextColor(DependencyObject? root = null)
	{
		ResourceDictionary resources = Application.Current.Resources;
		if (_themeOverride != null)
		{
			resources.MergedDictionaries.Remove(_themeOverride);
			_themeOverride = null;
		}
		if (!SettingsService.UseCustomFontColor)
		{
			RestoreTrackedForegrounds();
			return;
		}
		Windows.UI.Color color = BackdropSettings.ParseColor(SettingsService.FontColor, Windows.UI.Color.FromArgb(255, 255, 255, 255));
		ResourceDictionary overrides = new ResourceDictionary();
		overrides.ThemeDictionaries["Default"] = BuildTextPalette(color);
		overrides.ThemeDictionaries["Light"] = BuildTextPalette(color);
		overrides.ThemeDictionaries["Dark"] = BuildTextPalette(color);
		overrides.ThemeDictionaries["HighContrast"] = BuildTextPalette(color);
		resources.MergedDictionaries.Add(overrides);
		_themeOverride = overrides;
		if (root != null)
		{
			ApplyForegroundWalk(root, new SolidColorBrush(color));
		}
	}

	private static void ApplyForegroundWalk(DependencyObject node, Brush brush)
	{
		if (node is FrameworkElement { Tag: string tag } && (string.Equals(tag, "yl-accent", StringComparison.Ordinal) || string.Equals(tag, "yl-accent-raw", StringComparison.Ordinal)))
		{
			return;
		}
		if (node is FontIcon || node is IconElement || node is Path)
		{
			return;
		}
		if (node is TextBlock textBlock)
		{
			if (!IsGlyphText(textBlock.Text) && !IsIconFace(textBlock.FontFamily))
			{
				SetTrackedForeground(textBlock, TextBlock.ForegroundProperty, textBlock.Foreground, brush);
			}
		}
		else if (node is Control control && node is not ToggleButton && node is not RepeatButton && node is not Thumb)
		{
			SetTrackedForeground(control, Control.ForegroundProperty, control.Foreground, brush);
		}
		else if (node is Control)
		{
			// 开关、滑块和滚动箭头保持主题色，避免把金色开关或禁用态一起改掉。
			return;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(node);
		for (int i = 0; i < childrenCount; i++)
		{
			ApplyForegroundWalk(VisualTreeHelper.GetChild(node, i), brush);
		}
	}

	private static void SetTrackedForeground(DependencyObject node, DependencyProperty property, Brush? current, Brush brush)
	{
		if (!ForegroundBackups.TryGetValue(node, out ForegroundBackup backup))
		{
			backup = new ForegroundBackup { Value = current };
			ForegroundBackups.Add(node, backup);
			AppliedTargets.Add(new WeakReference<DependencyObject>(node));
		}
		if (!ReferenceEquals(current, brush))
		{
			node.SetValue(property, brush);
		}
	}

	private static void RestoreTrackedForegrounds()
	{
		foreach (WeakReference<DependencyObject> weak in AppliedTargets)
		{
			if (!weak.TryGetTarget(out DependencyObject? target))
			{
				continue;
			}
			if (!ForegroundBackups.TryGetValue(target, out ForegroundBackup backup))
			{
				continue;
			}
			if (target is TextBlock textBlock)
			{
				textBlock.Foreground = backup.Value;
			}
			else if (target is Control control)
			{
				control.Foreground = backup.Value;
			}
			ForegroundBackups.Remove(target);
		}
		AppliedTargets.Clear();
	}

	private static ResourceDictionary BuildTextPalette(Windows.UI.Color color)
	{
		ResourceDictionary palette = new ResourceDictionary();
		foreach (string key in TextColorKeys)
		{
			palette[key] = color;
		}
		palette["TextFillColorPrimaryBrush"] = new SolidColorBrush(color);
		palette["TextFillColorSecondaryBrush"] = new SolidColorBrush(Windows.UI.Color.FromArgb(220, color.R, color.G, color.B));
		palette["TextFillColorTertiaryBrush"] = new SolidColorBrush(Windows.UI.Color.FromArgb(165, color.R, color.G, color.B));
		palette["TextFillColorDisabledBrush"] = new SolidColorBrush(Windows.UI.Color.FromArgb(110, color.R, color.G, color.B));
		SolidColorBrush primary = new SolidColorBrush(color);
		SolidColorBrush secondary = new SolidColorBrush(Windows.UI.Color.FromArgb(225, color.R, color.G, color.B));
		SolidColorBrush muted = new SolidColorBrush(Windows.UI.Color.FromArgb(165, color.R, color.G, color.B));
		foreach (string key in ButtonColorKeys)
		{
			palette[key] = key.EndsWith("Disabled", StringComparison.Ordinal) ? muted : primary;
		}
		foreach (string key in ControlColorKeys)
		{
			if (key.Contains("Placeholder", StringComparison.Ordinal))
			{
				palette[key] = muted;
			}
			else if (key.EndsWith("Disabled", StringComparison.Ordinal))
			{
				palette[key] = muted;
			}
			else if (key.Contains("PointerOver", StringComparison.Ordinal) || key.Contains("Pressed", StringComparison.Ordinal) || key.Contains("Focused", StringComparison.Ordinal))
			{
				palette[key] = secondary;
			}
			else
			{
				palette[key] = primary;
			}
		}
		return palette;
	}

	public static void Apply(FrameworkElement? root)
	{
		if ((object)root != null)
		{
			string text = SafeFamily();
			string fontWeightLevel = SettingsService.Current.FontWeightLevel;
			FontFamily family = ((text.Length > 0) ? new FontFamily(text) : null);
			Walk(root, family, fontWeightLevel);
		}
	}

	private static string SafeFamily()
	{
		string fontFamily = SettingsService.Current.FontFamily;
		if (fontFamily.Length == 0 || FontSupport.IsUsableForUi(fontFamily))
		{
			return fontFamily;
		}
		SettingsService.SetTypography(string.Empty, SettingsService.Current.FontWeightLevel);
		return string.Empty;
	}

	private static void Walk(DependencyObject node, FontFamily? family, string level)
	{
		if (ApplyTo(node, family, level))
		{
			int childrenCount = VisualTreeHelper.GetChildrenCount(node);
			for (int i = 0; i < childrenCount; i++)
			{
				Walk(VisualTreeHelper.GetChild(node, i), family, level);
			}
		}
	}

	private static bool ApplyTo(DependencyObject node, FontFamily? family, string level)
	{
		if (!(node is FontIcon { FontFamily: var fontFamily } fontIcon))
		{
			if (!(node is SymbolIcon) && !(node is BitmapIcon) && !(node is AnimatedIcon) && !(node is PathIcon) && !(node is IconElement))
			{
				if (node is TextBlock textBlock)
				{
					if (IsIconFace(textBlock.FontFamily) || IsGlyphText(textBlock.Text))
					{
						return false;
					}
					if ((object)family != null)
					{
						textBlock.FontFamily = family;
					}
					textBlock.FontWeight = Target(GetOriginal(node, textBlock.FontWeight), level);
					return true;
				}
				return true;
			}
			return false;
		}
		if (string.IsNullOrEmpty(fontFamily?.Source))
		{
			fontIcon.FontFamily = FixedIcons;
		}
		return false;
	}

	private static bool IsIconFace(FontFamily? fontFamily)
	{
		string text = fontFamily?.Source;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (!text.Contains("Fluent Icons", StringComparison.OrdinalIgnoreCase) && !text.Contains("MDL2", StringComparison.OrdinalIgnoreCase) && !text.Contains("Icons", StringComparison.OrdinalIgnoreCase) && !text.Contains("Symbol", StringComparison.OrdinalIgnoreCase) && !text.Contains("Emoji", StringComparison.OrdinalIgnoreCase))
		{
			return text.Contains("Wingdings", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool IsGlyphText(string? text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		foreach (char c in text)
		{
			if (c < '\ue000' || c > '\uf8ff')
			{
				return false;
			}
		}
		return true;
	}

	private static FontWeight GetOriginal(DependencyObject node, FontWeight current)
	{
		if (Originals.TryGetValue(node, out object value) && value is FontWeight)
		{
			return (FontWeight)value;
		}
		Originals.Add(node, current);
		return current;
	}

	private static FontWeight Target(FontWeight original, string level)
	{
		bool flag = original.Weight <= FontWeights.Normal.Weight;
		if (!(level == "medium"))
		{
			if (level == "bold")
			{
				if (original.Weight >= FontWeights.Bold.Weight)
				{
					return original;
				}
				return FontWeights.Bold;
			}
			return original;
		}
		if (!flag)
		{
			return original;
		}
		return FontWeights.SemiBold;
	}
}
