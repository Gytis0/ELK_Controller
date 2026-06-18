using App.Colors;

namespace App.Options;

public sealed class PrecipitationOptions
{
	public double MaxMm { get; set; } = 10;

	public LedColorRgb ZeroColor { get; set; } = LedColorRgb.Pink;
	public LedColorRgb MaxColor { get; set; } = LedColorRgb.Purple;
}