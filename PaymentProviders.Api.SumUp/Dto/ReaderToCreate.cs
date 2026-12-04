namespace PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class ReaderToCreate
{
	/// <summary>
	/// Set of user-defined key-value pairs attached to the object.
	/// Example: {}
	/// </summary>
	[JsonProperty("metadata")]
	public Dictionary<string, dynamic>? Metadata { get; set; }
	
	/// <summary>
	/// Custom human-readable, user-defined name for easier identification of the reader.
	/// Example: "Frontdesk"
	/// </summary>
	[JsonProperty("name")]
	public string Name { get; set; } = null!;
	
	/// <summary>
	/// The pairing code is a 8 or 9 character alphanumeric string that is displayed on a SumUp Device after initiating the pairing.
	/// It is used to link the physical device to the created pairing.
	/// Example: "4WLFDSBF"
	/// </summary>
	[JsonProperty("pairing_code")]
	public string PairingCode { get; set; } = null!;
}