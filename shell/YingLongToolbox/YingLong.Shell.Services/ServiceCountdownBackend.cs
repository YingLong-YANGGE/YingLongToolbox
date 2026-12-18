namespace YingLong.Shell.Services;

internal sealed class ServiceCountdownBackend : ICountdownBackend
{
	public CountdownSnapshot Snapshot()
	{
		return ServiceLink.ReadCountdown();
	}

	public void Restart(string key, int seconds)
	{
		ServiceLink.StartCountdown(key, seconds);
	}

	public void CancelAll()
	{
		ServiceLink.CancelCountdown();
	}

	public void ExecuteNow()
	{
		ServiceLink.ExecuteCountdownNow();
	}
}
