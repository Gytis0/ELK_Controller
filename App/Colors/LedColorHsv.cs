namespace App.Colors;

public readonly record struct LedColorHsv(double H, double S, double V)
{
	public static readonly LedColorHsv Red = new(0, 100, 100);
	public static readonly LedColorHsv Green = new(120, 100, 100);

	public static readonly LedColorHsv Blue_Dark = new(240, 100, 60);
	public static readonly LedColorHsv Blue = new(240, 100, 100);
	public static readonly LedColorHsv Blue_Light = new(210, 100, 100);

	public static readonly LedColorHsv White = new(0, 0, 100);
	public static readonly LedColorHsv Black = new(0, 0, 0);

	public static readonly LedColorHsv Yellow = new(60, 100, 100);
	public static readonly LedColorHsv Orange = new(30, 100, 100);

	public static readonly LedColorHsv Purple = new(270, 100, 100);
	public static readonly LedColorHsv Pink = new(350, 50, 100);

	public static readonly LedColorHsv Cyan = new(180, 100, 100);
}