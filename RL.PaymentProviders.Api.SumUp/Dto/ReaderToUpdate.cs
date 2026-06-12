namespace RL.PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class ReaderToUpdate
{
	/// <summary>
	/// Set of user-defined key-value pairs attached to the object.
	/// Example: {}
	/// </summary>
	[JsonProperty("meta")]
	public Dictionary<string,string> Meta { get; set; }
	
	/// <summary>
	/// Custom human-readable, user-defined name for easier identification of the reader.
	/// Example: "Frontdesk"
	/// </summary>
	[JsonProperty("name")]
	public string Name { get; set; }
}