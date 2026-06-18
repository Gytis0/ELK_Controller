using App.Colors;
using NAudio.CoreAudioApi;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Storage.Streams;

namespace App;

// TODO : Allow to select whether a command sent to the controller should be delivered reliably or not
// Reliably: Never drop a command.
// Not reliably: If a command is in progress, drop it.
// Sometimes it's better to not queue up the commands and it's okay to drop some
public class LedController : IDisposable
{
	#region UUIDs
	private readonly Guid SERVICE_UUID = Guid.Parse("0000fff0-0000-1000-8000-00805f9b34fb");
	private readonly Guid LIGHT_UUID = Guid.Parse("0000fff3-0000-1000-8000-00805f9b34fb");
	#endregion

	#region Bluetooth
	private readonly ulong _deviceAddress;

	private BluetoothLEDevice? _device;
	private GattCharacteristic? _lightChar;
	#endregion

	#region Audio Volume Peaks
	private MMDevice? _masterAudioDevice;
	private const int _peakHistorySize = 100;
	private readonly float[] _peaks = new float[_peakHistorySize];
	private int _peakIndex = 0;
	private int _peakCount = 0;
	#endregion

	private const int _interval = 50;
	private bool _isOn = false;
	private byte _brightness = 0;

	public LedController(ulong deviceAddress)
	{
		_deviceAddress = deviceAddress;
	}

	public async Task Connect()
	{
		_device = await BluetoothLEDevice.FromBluetoothAddressAsync(_deviceAddress);

		if (_device == null)
			throw new Exception(string.Format("Failed to connect to {0}", _deviceAddress));

		var services = await _device.GetGattServicesAsync(BluetoothCacheMode.Uncached);

		if (services.Status != GattCommunicationStatus.Success)
			throw new Exception("Failed to get services");

		var lightService = services.Services.ToArray().First(s => s.Uuid == SERVICE_UUID);
		var chars = await lightService.GetCharacteristicsAsync();
		_lightChar = chars.Characteristics.First(c => c.Uuid == LIGHT_UUID);
	}

	public async Task Power(bool on)
	{
		EnsureConnected();

		if (on)
		{
			await Write(
			[
				0x7e, 0x00, 0x04,
				0xf0, 0x00, 0x01,
				0xff, 0x00, 0xef
			]);
		}
		else
		{
			await Write(
			[
				0x7e, 0x00, 0x04,
				0x00, 0x00, 0x00,
				0xff, 0x00, 0xef
			]);
		}

		_isOn = on;
	}

	/// <summary>
	/// Sets brightness of the strip.
	/// </summary>
	/// <param name="brightness">Brightness strength. Must be between 0-100.</param>
	/// <returns></returns>
	public async Task SetBrightness(byte brightness)
	{
		EnsureConnected();

		_brightness = brightness;

		await Write(
			[
				0x7e,0x00,0x01,
			_brightness,
			0x00,0x00,0x00,0x00,0xef
			]);
	}

	public async Task SetEffectSpeed(byte speed)
	{
		EnsureConnected();

		speed = Math.Min(speed, (byte)100);

		await Write(
		[
			0x7e,0x00,0x02,
			speed,
			0x00,0x00,0x00,0x00,0xef
		]);
	}

	public async Task SetEffect(LedEffect effect)
	{
		EnsureConnected();

		await Write(
		[
			0x7e,0x00,0x03,
			(byte)effect,
			0x03,0x00,0x00,0x00,0xef
		]);
	}

	public async Task SetColor(byte r, byte g, byte b)
	{
		EnsureConnected();

		if (_brightness == 0)
		{
			r = 0;
			g = 0;
			b = 0;
		}

		await Write(
		[
			0x7e, 0x00, 0x05,0x03,
			r, g, b,
			0x00,0xef
		]);
	}

	public async Task SetColor((byte r, byte g, byte b) tuple)
	{
		await SetColor(tuple.r, tuple.g, tuple.b);
	}

	public async Task SetColor(LedColorRgb color)
	{
		EnsureConnected();

		await SetColor(color.R, color.G, color.B);
	}

	public async Task ChangeBrightnessWithAudio()
	{
		try
		{
			SetupAudioListener();

			while (true)
			{
				await SetBrightness(GetNormalizedPeak());
				await Task.Delay(_interval);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(string.Format("An error occured while changing brightness with audio:\n{0}", ex));
		}
	}

	// TODO : Seperate to another file
	private void SetupAudioListener()
	{
		_masterAudioDevice = new MMDeviceEnumerator().GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
	}

	private byte GetNormalizedPeak()
	{
		float peak = _masterAudioDevice!.AudioMeterInformation.MasterPeakValue;

		AddPeak(peak);

		float min = float.MaxValue;
		float max = float.MinValue;

		for (int i = 0; i < _peakCount; i++)
		{
			float v = _peaks[i];

			if (v < min) min = v;
			if (v > max) max = v;
		}

		if (max - min < 0.01f)
			return 0;

		float normalized = (peak - min) / (max - min);

		return (byte)(normalized * 100);
	}

	private void AddPeak(float peak)
	{
		_peaks[_peakIndex] = peak;

		_peakIndex = (_peakIndex + 1) % _peaks.Length;

		if (_peakCount < _peaks.Length)
			_peakCount++;
	}

	private async Task Write(byte[] data)
	{
		var writer = new DataWriter();
		writer.WriteBytes(data);

		var result = await _lightChar!.WriteValueAsync(writer.DetachBuffer(), GattWriteOption.WriteWithoutResponse);

		if (result != GattCommunicationStatus.Success)
			throw new Exception(string.Format("Write failed: {0}", writer.ToString()));
	}

	private void EnsureConnected()
	{
		if (_device == null || _device.ConnectionStatus == BluetoothConnectionStatus.Disconnected)
			throw new InvalidOperationException("Device is not connected.");
	}

	public void Dispose()
	{
		_device?.Dispose();
		_device = null;
	}
}
