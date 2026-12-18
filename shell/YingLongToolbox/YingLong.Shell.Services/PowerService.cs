using System;
using System.Collections.Generic;

namespace YingLong.Shell.Services;

internal static class PowerService
{
	public const uint Keep = uint.MaxValue;

	public static IReadOnlyList<PowerScheme> Schemes()
	{
		return NativeCore.ReadPowerSchemes();
	}

	public static (uint AcVideo, uint DcVideo, uint AcSleep, uint DcSleep)? Timeouts()
	{
		return NativeCore.TryGetPowerTimeouts();
	}

	public static NativeResult SetScheme(string guid)
	{
		if (!ServiceLink.ServicePresent || !ServiceLink.EnsureStarted(out string _))
		{
			return NativeCore.SetPowerScheme(guid);
		}
		return ServiceLink.SetPowerScheme(guid) ?? NativeCore.SetPowerScheme(guid);
	}

	public static NativeResult SetTimeouts(uint acVideo, uint dcVideo, uint acSleep, uint dcSleep)
	{
		if (!ServiceLink.ServicePresent || !ServiceLink.EnsureStarted(out string _))
		{
			return NativeCore.SetPowerTimeouts(acVideo, dcVideo, acSleep, dcSleep);
		}
		return ServiceLink.SetPowerTimeouts(acVideo, dcVideo, acSleep, dcSleep) ?? NativeCore.SetPowerTimeouts(acVideo, dcVideo, acSleep, dcSleep);
	}

	public static uint MinutesToSeconds(int minutes)
	{
		if (minutes > 0)
		{
			return (uint)(minutes * 60);
		}
		return 0u;
	}

	public static int SecondsToMinutes(uint seconds)
	{
		if (seconds != 0)
		{
			return (int)Math.Max(1.0, Math.Round((double)seconds / 60.0));
		}
		return 0;
	}
}
