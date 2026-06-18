namespace App;

public enum LedEffect : byte
{
	JumpRgb = 0x87,
	JumpRgbYcmw = 0x88,

	CrossfadeRgb = 0x89,
	CrossfadeRgbYcmw = 0x8A,

	CrossfadeRed = 0x8B,
	CrossfadeGreen = 0x8C,
	CrossfadeBlue = 0x8D,

	CrossfadeYellow = 0x8E,
	CrossfadeCyan = 0x8F,
	CrossfadeMagenta = 0x90,
	CrossfadeWhite = 0x91,

	CrossfadeRedGreen = 0x92,
	CrossfadeRedBlue = 0x93,
	CrossfadeGreenBlue = 0x94,

	BlinkRgbYcmw = 0x95,

	BlinkRed = 0x96,
	BlinkGreen = 0x97,
	BlinkBlue = 0x98,

	BlinkYellow = 0x99,
	BlinkCyan = 0x9A,
	BlinkMagenta = 0x9B,
	BlinkWhite = 0x9C
}