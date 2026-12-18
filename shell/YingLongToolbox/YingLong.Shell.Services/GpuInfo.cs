namespace YingLong.Shell.Services;

public sealed record GpuInfo(string Name, ulong? VideoMemoryBytes, string? DriverVersion, string? Resolution);
