using App.Colors;
using App.Extensions;
using App.Options;
using App.Weather;
using Microsoft.Extensions.Options;

namespace App.Workers;

public sealed class LEDWorker(
	IOptionsMonitor<LEDOptions> options,
	ILogger<LEDWorker> logger) : BackgroundService
{
	private WeatherModel? _cachedWeather;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		using var led = new LedController(ulong.Parse(options.CurrentValue.Address));

		while (!stoppingToken.IsCancellationRequested)
		{
			try
			{
				await led.Connect();
				await led.Power(true);
				await led.SetBrightness(50);
				logger.LogInformation("Connected to the LED strip successfully.");
				break;
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Could not connect to the LED. Retrying in 15 seconds...");
				await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
			}
		}

		while (!stoppingToken.IsCancellationRequested)
		{
			try
			{
				await CacheWeather(stoppingToken);

				await SetLightBasedOnWeather(led);

				await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Weather loop failed.");
				await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
			}
		}
	}

	private async Task CacheWeather(CancellationToken ct)
	{
		while (!ct.IsCancellationRequested)
		{
			var weather = WeatherForecast.WeatherIn24Hours;

			if (weather != null)
			{
				_cachedWeather = weather;
				return;
			}

			await Task.Delay(TimeSpan.FromSeconds(10), ct);
		}
	}

	private async Task SetLightBasedOnWeather(LedController led)
	{
		if (_cachedWeather == null) return;

		logger.LogInformation(string.Format("Changing category to: {0}.", _cachedWeather.WeatherCode));

		var category = _cachedWeather.WeatherCode.ToCategory();
		if (category == WeatherCategory.Clear)
			await led.SetColor(LedColorRgb.Yellow);
		else if (category == WeatherCategory.Cloudy)
			await led.SetColor(LedColorRgb.Blue_Dark);
		else if (category == WeatherCategory.Rain)
			await led.SetColor(LedColorRgb.Blue);
		else if(category == WeatherCategory.Showers)
			await led.SetColor(LedColorRgb.Blue_Light);
		else if (category == WeatherCategory.Drizzle)
			await led.SetColor(LedColorRgb.Blue_Light_Light);
		else if(category == WeatherCategory.Thunderstorm)
			await led.SetColor(LedColorRgb.Red_Dark);
		else if (category == WeatherCategory.Snow)
			await led.SetColor(LedColorRgb.Purple);
	}
}