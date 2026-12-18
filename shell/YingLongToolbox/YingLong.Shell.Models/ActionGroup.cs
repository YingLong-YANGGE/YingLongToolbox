using System.Collections.Generic;
using System.Linq;
using YingLong.Shell.Services;

namespace YingLong.Shell.Models;

public sealed class ActionGroup
{
	private readonly string _title;

	private readonly string _caption;

	public string Key { get; }

	public string Title => Localization.T(_title);

	public string Caption => Localization.T(_caption);

	public IReadOnlyList<ToolAction> Items { get; }

	public ActionGroup(string key, string title, string caption, IReadOnlyList<ToolAction> items)
	{
		Key = key;
		_title = title;
		_caption = caption;
		Items = items;
	}

	public ActionGroup? Filter(string keyword)
	{
		if (string.IsNullOrWhiteSpace(keyword))
		{
			return this;
		}
		List<ToolAction> list = Items.Where((ToolAction item) => item.Matches(keyword)).ToList();
		if (list.Count != 0)
		{
			return new ActionGroup(Key, Title, Caption, list);
		}
		return null;
	}
}
