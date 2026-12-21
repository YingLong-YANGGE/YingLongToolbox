using Windows.UI;

namespace YingLong.Shell.Backdrops;

public sealed record BackdropCustomization(bool UseCustomTint, Color TintColor, double TintOpacity, double LuminosityOpacity)
{
	public Color FallbackColor => BackdropSettings.DeriveFallbackColor(TintColor);

	public bool HasEffectiveTint => UseCustomTint;

	public static BackdropCustomization SystemDefault { get; } = new BackdropCustomization(UseCustomTint: false, BackdropSettings.DefaultTintColor, 0.6, 0.3);

	public static BackdropCustomization TubaLook { get; } = new BackdropCustomization(UseCustomTint: true, Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.0, 0.0);
}
