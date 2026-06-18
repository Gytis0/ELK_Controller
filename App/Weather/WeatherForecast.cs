using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace App.Weather;

public class WeatherForecast
{
	private const string _apiUrl = "https://api.open-meteo.com";
	public static WeatherModel? WeatherIn24Hours { get; set; }

	public static async Task FetchForecast(CancellationToken ct = default)
	{
		var builder = new UriBuilder(_apiUrl)
		{
			Path = "v1/forecast"
		};

		string tomorrow = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
		var parameters = new Dictionary<string, string>
		{
			["latitude"] = "59.8588",
			["longitude"] = "17.6389",
			["hourly"] = "temperature_2m,precipitation_probability,weather_code,rain,showers,snowfall",
			["start_date"] = tomorrow,
			["end_date"] = tomorrow,
			["timezone"] = "auto"
		};

		builder.Query = string.Join("&", parameters.Select(x => string.Format("{0}={1}", Uri.EscapeDataString(x.Key), Uri.EscapeDataString(x.Value))));

		using var httpClient = new HttpClient();
		var response = await httpClient.GetAsync(builder.Uri, ct).ConfigureAwait(false);

		response.EnsureSuccessStatusCode();

		string json = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
		WeatherResponse weatherResponse = JsonSerializer.Deserialize<WeatherResponse>(json) ?? throw new Exception("Could not parse response.");
		WeatherIn24Hours = GetWeather(weatherResponse);
	}

	private static WeatherModel GetWeather(WeatherResponse response)
	{
		DateTime tomorrow = DateTime.Now.AddDays(1);
		tomorrow = new DateTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, tomorrow.Hour, 0, 0);
		int index = 0;

		for (int i = 0; i < response.Hourly.Times.Count; i++)
		{
			if (response.Hourly.Times[i].Equals(tomorrow))
			{
				index = i;
				break;
			}
		}

		return new WeatherModel(response, index);
	}
}
