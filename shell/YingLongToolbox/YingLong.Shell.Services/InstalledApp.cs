namespace YingLong.Shell.Services;

internal sealed record InstalledApp(string Name, string Version, string Publisher, string InstallDate, long SizeKb, bool MachineWide)
{
	public string SizeText
	{
		get
		{
			if (SizeKb > 0)
			{
				return $"{(double)SizeKb / 1024.0:0.#} MB";
			}
			return "—";
		}
	}
}
