namespace YingLong.Shell.Services;

public sealed record MemoryModuleInfo(string Slot, string Bank, ulong CapacityBytes, uint SpeedMhz, uint ConfiguredMhz, string Manufacturer, string PartNumber, string TypeName, string FormName);
