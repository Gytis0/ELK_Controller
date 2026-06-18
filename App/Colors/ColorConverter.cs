namespace App.Colors;

public class ColorConverter
{
	public static LedColorRgb ToRgb(LedColorHsv hsv)
	{
		double h = hsv.H;
		double s = Math.Clamp(hsv.S / 100.0, 0, 1);
		double v = Math.Clamp(hsv.V / 100.0, 0, 1);

		double c = v * s;
		double x = c * (1 - Math.Abs(((h / 60.0) % 2) - 1));
		double m = v - c;

		double r = 0, g = 0, b = 0;

		if (h < 60) (r, g, b) = (c, x, 0);
		else if (h < 120) (r, g, b) = (x, c, 0);
		else if (h < 180) (r, g, b) = (0, c, x);
		else if (h < 240) (r, g, b) = (0, x, c);
		else if (h < 300) (r, g, b) = (x, 0, c);
		else (r, g, b) = (c, 0, x);

		return new LedColorRgb(
			(byte)Math.Clamp((r + m) * 255, 0, 255),
			(byte)Math.Clamp((g + m) * 255, 0, 255),
			(byte)Math.Clamp((b + m) * 255, 0, 255)
		);
	}

	public static LedColorHsv ToHsv(LedColorRgb rgb)
	{
		double r = rgb.R / 255.0;
		double g = rgb.G / 255.0;
		double b = rgb.B / 255.0;

		double max = Math.Max(r, Math.Max(g, b));
		double min = Math.Min(r, Math.Min(g, b));
		double delta = max - min;

		double h = 0;

		if (delta > 0)
		{
			if (Math.Abs(max - r) < 1e-9)
				h = 60.0 * ((g - b) / delta);
			else if (Math.Abs(max - g) < 1e-9)
				h = 60.0 * ((b - r) / delta + 2);
			else
				h = 60.0 * ((r - g) / delta + 4);
		}

		if (h < 0) h += 360;

		double s = max == 0 ? 0 : delta / max;
		double v = max;

		return new LedColorHsv(h, s * 100, v * 100);
	}

	public static LedColorHsv Lerp(LedColorHsv a, LedColorHsv b, double t)
	{
		t = Math.Clamp(t, 0, 1);

		double dh = b.H - a.H;

		if (dh > 180) dh -= 360;
		if (dh < -180) dh += 360;

		double h = (a.H + dh * t + 360) % 360;

		double s = Math.Clamp(a.S + (b.S - a.S) * t, 0, 100);
		double v = Math.Clamp(a.V + (b.V - a.V) * t, 0, 100);

		return new LedColorHsv(h, s, v);
	}

	public static LedColorRgb Lerp(LedColorRgb a, LedColorRgb b, double t)
	{
		t = Math.Clamp(t, 0, 1);

		return new LedColorRgb(
			(byte)(a.R + (b.R - a.R) * t),
			(byte)(a.G + (b.G - a.G) * t),
			(byte)(a.B + (b.B - a.B) * t)
		);
	}
}