namespace YingLong.Shell.Services;

internal sealed record MaintenanceReport(bool Ok, bool FlushDns, bool RepairIcons, string LastUtc, string Detail);
