namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class ReaderDevice
{
	/// <summary>
	/// A unique identifier of the physical device (e.g. serial number).
	/// Example: "U1DT3NA00-CN"
	/// </summary>
	[JsonProperty("identifier")]
	public string Identifier { get; set; }

	/// <summary>
	/// Options: solo virtual-solo
	/// Identifier of the model of the device.
	/// Example: "solo"
	/// </summary>
	[JsonProperty("model")]
	public string Model { get; set; }
}