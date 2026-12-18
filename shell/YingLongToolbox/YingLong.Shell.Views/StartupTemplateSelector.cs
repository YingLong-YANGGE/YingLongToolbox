using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using YingLong.Shell.Models;

namespace YingLong.Shell.Views;

internal sealed class StartupTemplateSelector : DataTemplateSelector
{
	public DataTemplate? GroupTemplate { get; set; }

	public DataTemplate? RowTemplate { get; set; }

	protected override DataTemplate? SelectTemplateCore(object item)
	{
		if (!(item is StartupGroup))
		{
			return RowTemplate;
		}
		return GroupTemplate;
	}

	protected override DataTemplate? SelectTemplateCore(object item, DependencyObject container)
	{
		return SelectTemplateCore(item);
	}
}
