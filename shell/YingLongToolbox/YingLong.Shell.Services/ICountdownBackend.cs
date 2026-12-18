namespace YingLong.Shell.Services;

internal interface ICountdownBackend
{
	CountdownSnapshot Snapshot();

	void Restart(string key, int seconds);

	void CancelAll();

	void ExecuteNow();
}
