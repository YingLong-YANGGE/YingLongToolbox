namespace YingLong.Shell.Services;

public sealed record DiskHealthInfo(string Model, ulong? SizeBytes, string MediaLabel, string HealthLabel, int? PowerOnHours, int? Temperature, int? Wear, string? Firmware, bool NeedAdminForHours);
