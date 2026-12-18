namespace YingLong.Shell.Services;

internal sealed record HealthItem(string Id, HealthState State, string Title, string Value, string Note, string? ActionKey)
{
	public bool Warning
	{
		get
		{
			HealthState state = State;
			return state == HealthState.Warn || state == HealthState.Bad;
		}
	}
}
