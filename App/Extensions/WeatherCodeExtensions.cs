using App.Weather;

namespace App.Extensions;

public static class WeatherCodeExtensions
{
	public static WeatherCategory ToCategory(this WeatherCode code)
	{
		return code switch
		{
			WeatherCode.ClearSky =>
				WeatherCategory.Clear,

			WeatherCode.MainlyClear or
			WeatherCode.PartlyCloudy or
			WeatherCode.Overcast =>
				WeatherCategory.Cloudy,

			WeatherCode.Fog =>
				WeatherCategory.Fog,

			WeatherCode.DepositingRimeFog =>
				WeatherCategory.Fog | WeatherCategory.Freezing,

			WeatherCode.LightDrizzle or
			WeatherCode.ModerateDrizzle or
			WeatherCode.DenseDrizzle =>
				WeatherCategory.Drizzle,

			WeatherCode.LightFreezingDrizzle or
			WeatherCode.DenseFreezingDrizzle =>
				WeatherCategory.Drizzle | WeatherCategory.Freezing,

			WeatherCode.SlightRain or
			WeatherCode.ModerateRain or
			WeatherCode.HeavyRain =>
				WeatherCategory.Rain,

			WeatherCode.LightFreezingRain or
			WeatherCode.HeavyFreezingRain =>
				WeatherCategory.Rain | WeatherCategory.Freezing,

			WeatherCode.SlightSnowFall or
			WeatherCode.ModerateSnowFall or
			WeatherCode.HeavySnowFall or
			WeatherCode.SnowGrains =>
				WeatherCategory.Snow,

			WeatherCode.SlightRainShowers or
			WeatherCode.ModerateRainShowers or
			WeatherCode.ViolentRainShowers =>
				WeatherCategory.Rain | WeatherCategory.Showers,

			WeatherCode.SlightSnowShowers or
			WeatherCode.HeavySnowShowers =>
				WeatherCategory.Snow | WeatherCategory.Showers,

			WeatherCode.SlightOrModerateThunderstorm =>
				WeatherCategory.Thunderstorm,

			WeatherCode.ThunderstormWithSlightHail or
			WeatherCode.ThunderstormWithHeavyHail =>
				WeatherCategory.Thunderstorm | WeatherCategory.Hail,

			_ => WeatherCategory.None
		};
	}
}