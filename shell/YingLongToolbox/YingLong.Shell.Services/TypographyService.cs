using System;
using System.Runtime.CompilerServices;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI.Text;

namespace YingLong.Shell.Services;

internal static class TypographyService
{
	private static readonly ConditionalWeakTable<DependencyObject, object> Originals = new ConditionalWeakTable<DependencyObject, object>();

	private static readonly FontFamily FixedIcons = new FontFamily("Segoe Fluent Icons,Segoe MDL2 Assets");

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
