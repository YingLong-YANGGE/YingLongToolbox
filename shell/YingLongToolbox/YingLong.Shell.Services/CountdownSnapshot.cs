namespace YingLong.Shell.Services;

internal sealed record CountdownSnapshot(bool Active, string Key, int Remaining, int Total, string State, string Message, bool Reachable)
{
	public static CountdownSnapshot Offline { get; } = new CountdownSnapshot(Active: false, string.Empty, 0, 0, "offline", "功能层没有响应", Reachable: false);
}
