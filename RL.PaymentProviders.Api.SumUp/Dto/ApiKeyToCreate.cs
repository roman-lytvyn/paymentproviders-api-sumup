namespace RL.PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class ApiKeyToCreate
{
	/// <summary>
	/// The name of the API key.
	/// </summary>
	[JsonProperty("name")]
	public string Name { get; set; } = null!;
	
	/// <summary>
	/// The scopes assigned to the API key.
	/// </summary>
	[JsonProperty("scopes")]
	public List<string> Scopes { get; set; } = null!;
}