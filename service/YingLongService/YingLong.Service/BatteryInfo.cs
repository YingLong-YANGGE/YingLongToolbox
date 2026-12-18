namespace YingLong.Service;

internal sealed record BatteryInfo(bool Present, int Percent, bool AcOnline, bool Charging, uint DesignedMwh, uint FullMwh, uint RemainMwh, uint CycleCount);
