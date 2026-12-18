namespace YingLong.Shell.Services;

public sealed record DiskInfo(string Model, ulong? SizeBytes, string? InterfaceType);
