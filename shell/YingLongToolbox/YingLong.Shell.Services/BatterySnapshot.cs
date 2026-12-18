using System;

namespace YingLong.Shell.Services;

internal sealed record BatterySnapshot(bool Present, int Percent, bool AcOnline, bool Charging, uint DesignedMwh, uint FullMwh, uint RemainMwh, uint CycleCount)
{
	public int Health
	{
		get
		{
			if (DesignedMwh != 0)
			{
				return (int)Math.Round((double)FullMwh * 100.0 / (double)DesignedMwh);
			}
			return -1;
		}
	}
}
