namespace YingLong.Shell.Services;

public sealed record PortEntry(int Port, int Pid, string ProcessName, bool CanStop);
