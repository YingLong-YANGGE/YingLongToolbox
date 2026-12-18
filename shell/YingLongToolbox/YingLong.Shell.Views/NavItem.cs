using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

public sealed class NavItem
{
	public static readonly FontFamily NavIcons = new FontFamily("ms-appx:///Assets/Fonts/Phosphor-Heavy.ttf");

	public string Title { get; }

	public string Glyph { get; }

	public FontFamily IconFont { get; }

	public Geometry? IconGeometry => IconVectors.Get(Glyph);

	public bool HasVectorIcon => (object)IconGeometry != null;

	public Visibility VectorIconVisibility
	{
		get
		{
			if (!HasVectorIcon)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility FontIconVisibility
	{
		get
		{
			if (!HasVectorIcon)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public NavPage Page { get; }

	public int GroupIndex { get; }

	public NavItem(string title, string glyph, NavPage page, int groupIndex = -1, FontFamily? iconFont = null)
	{
		Title = Localization.T(title);
		Glyph = glyph;
		Page = page;
		GroupIndex = groupIndex;
		IconFont = iconFont ?? NavIcons;
	}
}
