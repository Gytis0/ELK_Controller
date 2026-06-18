namespace App.Options;

public class LEDOptions
{
	public string Address { get; set; } = string.Empty;

	public TemperatureOptions Temperature { get; set; } = new();
	public PrecipitationOptions Precipitation { get; set; } = new();
}
