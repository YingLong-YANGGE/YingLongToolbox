namespace YingLong.Shell.Models;

public sealed class StartupGroup
{
	public string Key { get; }

	public string Title { get; }

	public int Count { get; }

	public StartupGroup(string key, string title, int count)
	{
		Key = key;
		Title = title;
		Count = count;
	}
}
