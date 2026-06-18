using App.Options;
using App.Weather;
using App.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddWindowsService(options =>
{
	options.ServiceName = "LED Controller";
});

builder.Services.AddHttpClient<WeatherForecast>(client =>
{
	client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.Configure<LEDOptions>(builder.Configuration.GetSection(nameof(LEDOptions)));

builder.Services.AddHostedService<WeatherWorker>();
builder.Services.AddHostedService<LEDWorker>();

var host = builder.Build();

await host.RunAsync();
