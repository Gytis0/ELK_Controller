using App.Colors;

namespace App.Options;

public sealed class TemperatureOptions
{
	public double Min { get; set; } = -30;
	public double Max { get; set; } = 30;

	public LedColorRgb MinColor { get; set; } = LedColorRgb.Blue_Light; 
	public LedColorRgb MidColor { get; set; } = LedColorRgb.White; 
	public LedColorRgb MaxColor { get; set; } = LedColorRgb.Red; 
}