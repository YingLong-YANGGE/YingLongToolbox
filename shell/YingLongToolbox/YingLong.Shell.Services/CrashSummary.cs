namespace YingLong.Shell.Services;

public sealed record CrashSummary(int MinidumpCount, string LatestDump, int WerCount)
{
	public string Text
	{
		get
		{
			if (LatestDump.Length != 0)
			{
				return Localization.Fmt("{0} 个内存转储（最近 {1}）· {2} 份可靠性记录", MinidumpCount, LatestDump, WerCount);
			}
			return Localization.Fmt("{0} 个内存转储 · {1} 份可靠性记录", MinidumpCount, WerCount);
		}
	}
}
