using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace App.Weather;

public class WeatherResponse
{
	[JsonPropertyName("timezone_abbreviation")]
	public string Timezone { get; set; } = string.Empty;

	[JsonPropertyName("hourly")]
	public HourlyReport Hourly { get; set; } = new();

	public class HourlyReport
	{
		[JsonPropertyName("time")]
		public List<DateTime> Times { get; set; } = [];

		[JsonPropertyName("temperature_2m")]
		public List<float> Temperature { get; set; } = [];

		[JsonPropertyName("precipitation_probability")]
		public List<byte> Precipitation_chance { get; set; } = [];
		
		[JsonPropertyName("weather_code")]
		public List<byte> WeatherCode { get; set; } = [];

		[JsonPropertyName("rain")]
		public List<float> Rain { get; set; } = [];

		[JsonPropertyName("showers")]
		public List<float> Showers { get; set; } = [];

		[JsonPropertyName("snowfall")]
		public List<float> Snowfall { get; set; } = [];
	}
}
