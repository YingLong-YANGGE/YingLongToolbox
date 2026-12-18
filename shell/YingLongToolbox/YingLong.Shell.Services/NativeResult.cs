namespace YingLong.Shell.Services;

internal sealed record NativeResult(NativeStatus Status, string Message)
{
	public bool IsOk => Status == NativeStatus.Ok;

	public bool NeedsElevation => Status == NativeStatus.ElevationRequired;

	public static NativeResult Failure(string message)
	{
		return new NativeResult(NativeStatus.Error, message);
	}
}
