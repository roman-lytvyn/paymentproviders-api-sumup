namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>
/// Information about the underlying physical device.
/// </summary>
public class ReaderDevice
{
	/// <summary>
	/// A unique identifier of the physical device (e.g. serial number).
	/// Example: "U1DT3NA00-CN"
	/// </summary>
	[JsonProperty("identifier")]
	public string? Identifier { get; set; }

	/// <summary>
	/// Identifier of the model of the device.
	/// Example: "solo"
	/// </summary>
	/// <seealso cref="SumUpReaderModels"/>
	[JsonProperty("model")]
	public string? Model { get; set; }
}