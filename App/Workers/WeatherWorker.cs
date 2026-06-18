using App.Weather;

namespace App.Workers;

public sealed class WeatherWorker(ILogger<WeatherWorker> logger) : BackgroundService
{
	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		while (!stoppingToken.IsCancellationRequested)
		{
			try
			{
				logger.LogInformation("Fetching weather forecast...");
				await WeatherForecast.FetchForecast(stoppingToken);
				logger.LogInformation("Fetched weather forecast.");

				await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Failed to retrieve weather. Retrying in 1 minute...");
				await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
			}
		}
	}
}