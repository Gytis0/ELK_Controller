namespace App.Colors;

public static class TemperaturePaletteRgb
{
	public static readonly (double t, LedColorRgb c)[] Stops =
	[
		(-30, LedColorRgb.Blue_Dark),
        (-20, LedColorRgb.Blue),
        (-10, LedColorRgb.Blue_Light),
        (0,   LedColorRgb.White),
        (10,  LedColorRgb.Yellow),
        (20,  LedColorRgb.Orange),
        (30,  LedColorRgb.Red)
	];
}

public static class TemperaturePaletteHsv
{
	public static readonly (double t, LedColorHsv c)[] Stops =
	[
		(-30, LedColorHsv.Blue_Dark),
		(-20, LedColorHsv.Blue),
		(-10, LedColorHsv.Blue_Light),
		(0,   LedColorHsv.White),
		(10,  LedColorHsv.Yellow),
		(20,  LedColorHsv.Orange),
		(30,  LedColorHsv.Red)
	];
}