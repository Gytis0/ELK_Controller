namespace App.Colors;

public static class PrecipitationPaletteRgb
{
	public static readonly (double mm, LedColorRgb c)[] Stops =
	[
		(0,  LedColorRgb.Pink),
		(10, LedColorRgb.Purple)
    ];
}

public static class PrecipitationPaletteHsv
{
	public static readonly (double mm, LedColorHsv c)[] Stops =
	[
		(0,  LedColorHsv.Pink),
		(10, LedColorHsv.Purple)
	];
}