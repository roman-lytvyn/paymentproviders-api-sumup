namespace PaymentProviders.Api.SumUp.Dto;

using System;
using Newtonsoft.Json;

/// <summary>
/// Last known status of a reader.
/// </summary>
public class ReaderStatusResponse
{
	[JsonProperty("data")]
	public ReaderStatus? Data { get; set; }
}

/// <summary>
/// The status of the reader object gives information about the current state of the reader.
/// 
/// Possible values:
/// 
/// - `unknown` - The reader status is unknown.
/// - `processing` - The reader is created and waits for the physical device to confirm the pairing.
/// - `paired` - The reader is paired with a merchant account and can be used with SumUp APIs.
/// - `expired` - The pairing is expired and no longer usable with the account. The resource needs to get recreated.
/// </summary>
public class ReaderStatus
{
	/// <summary>
	/// Battery level percentage.
	/// </summary>
	[JsonProperty("battery_level")]
	public double? BatteryLevel { get; set; }

	/// <summary>
	/// Battery temperature in Celsius.
	/// </summary>
	[JsonProperty("battery_temperature")]
	public int? BatteryTemperature { get; set; }

	/// <summary>
	/// Type of connection used by the device.
	/// Possible values: [btle, edge, gprs, lte, umts, usb, Wi-Fi]
	/// </summary>
	[JsonProperty("connection_type")]
	public string? ConnectionType { get; set; }

	/// <summary>
	/// Firmware version of the device.
	/// </summary>
	[JsonProperty("firmware_version")]
	public string? FirmwareVersion { get; set; }

	/// <summary>
	/// Timestamp of the last activity from the device.
	/// </summary>
	[JsonProperty("last_activity")]
	public DateTime? LastActivity { get; set; }

	/// <summary>
	/// Latest state of the device.
	/// Possible values: [IDLE, SELECTING_TIP, WAITING_FOR_CARD, WAITING_FOR_PIN, WAITING_FOR_SIGNATURE, UPDATING_FIRMWARE]
	/// </summary>
	[JsonProperty("state")]
	public string? State { get; set; }

	/// <summary>
	/// Status of the device.
	/// Possible values: [ONLINE, OFFLINE]
	/// </summary>
	[JsonProperty("status")]
	public string Status { get; set; } = null!;
}
