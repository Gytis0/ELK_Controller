namespace App.Weather;

public class WeatherModel
{
	public float Temperature { get; set; }
	public byte Precipitation_chance { get; set; }
	public WeatherCode WeatherCode { get; set; }
	public float Rain { get; set; }
	public float Showers { get; set; }
	public float Snowfall { get; set; }

	public WeatherModel(WeatherResponse response, int index)
	{
		Temperature = response.Hourly.Temperature[index];
		Precipitation_chance = response.Hourly.Precipitation_chance[index];
		WeatherCode = (WeatherCode)response.Hourly.WeatherCode[index];
		Rain = response.Hourly.Rain[index];
		Showers = response.Hourly.Showers[index];
		Snowfall = response.Hourly.Snowfall[index];
	}
}
