namespace App.Weather;

[Flags]
public enum WeatherCategory
{
	None = 0,

	Clear = 1 << 0,
	Cloudy = 1 << 1,

	Fog = 1 << 2,

	Drizzle = 1 << 3,
	Rain = 1 << 4,
	Snow = 1 << 5,

	Showers = 1 << 6,

	Thunderstorm = 1 << 7,
	Hail = 1 << 8,

	Freezing = 1 << 9,
}