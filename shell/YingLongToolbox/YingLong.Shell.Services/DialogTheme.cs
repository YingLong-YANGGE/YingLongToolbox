using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace YingLong.Shell.Services;

public static class DialogTheme
{
	public static ContentDialog Follow(ContentDialog dialog, XamlRoot? root)
	{
		if (root?.Content is FrameworkElement frameworkElement)
		{
			dialog.RequestedTheme = frameworkElement.ActualTheme;
		}
		return dialog;
	}
}
