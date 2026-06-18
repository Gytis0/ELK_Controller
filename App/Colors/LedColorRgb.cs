namespace App.Colors;

public readonly record struct LedColorRgb(byte R, byte G, byte B)
{
	//public static readonly LedColorRgb Red = new(255, 0, 0);
	//public static readonly LedColorRgb Red_Dark = new(153, 0, 0);
	//public static readonly LedColorRgb Red_Light = new(255, 51, 51);

	//public static readonly LedColorRgb Green = new(0, 255, 0);
	//public static readonly LedColorRgb Green_Light = new(128, 255, 0);

	//public static readonly LedColorRgb Blue_Dark = new(0, 0, 153);
	//public static readonly LedColorRgb Blue = new(0, 0, 255);
	//public static readonly LedColorRgb Blue_Light = new(0, 128, 255);
	//public static readonly LedColorRgb Blue_Light_Light = new(0, 255, 255);

	//public static readonly LedColorRgb Orange = new(255, 128, 0);

	//public static readonly LedColorRgb Yellow = new(255, 255, 0);

	//public static readonly LedColorRgb White = new(255, 255, 255);
	//public static readonly LedColorRgb Black = new(0, 0, 0);

	//public static readonly LedColorRgb Pink = new(255, 192, 203);

	//public static readonly LedColorRgb Purple = new(128, 0, 255);
	//public static readonly LedColorRgb Purple_Dark = new(102, 0, 204);

	public static readonly LedColorRgb Red = new(255, 0, 0);
	public static readonly LedColorRgb Red_Dark = new(153, 0, 0);
	public static readonly LedColorRgb Red_Light = new(255, 1, 1);

	public static readonly LedColorRgb Green = new(0, 255, 0);
	public static readonly LedColorRgb Green_Light = new(128, 255, 0);

	public static readonly LedColorRgb Blue_Dark = new(0, 0, 153);
	public static readonly LedColorRgb Blue = new(0, 0, 255);
	public static readonly LedColorRgb Blue_Light = new(0, 128, 255);
	public static readonly LedColorRgb Blue_Light_Light = new(0, 255, 255);

	public static readonly LedColorRgb Orange = new(255, 15, 0);

	public static readonly LedColorRgb Yellow = new(255, 53, 0);

	public static readonly LedColorRgb White = new(255, 255, 255);
	public static readonly LedColorRgb Black = new(0, 0, 0);

	public static readonly LedColorRgb Pink = new(255, 0, 11);

	public static readonly LedColorRgb Purple = new(255, 0, 120);
	public static readonly LedColorRgb Purple_Dark = new(102, 0, 204);
}