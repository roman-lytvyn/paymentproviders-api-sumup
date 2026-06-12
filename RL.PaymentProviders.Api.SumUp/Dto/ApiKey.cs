namespace RL.PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// Represents a single API key.
/// </summary>
public class ApiKey
{
	/// <summary>
	/// The creation date of the API key.
	/// </summary>
	[JsonProperty("created_at")]
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// The unique identifier of the API key.
	/// </summary>
	[JsonProperty("id")]
	public string Id { get; set; } = null!;

	/// <summary>
	/// The name of the API key.
	/// </summary>
	[JsonProperty("name")]
	public string Name { get; set; } = null!;
	
	/// <summary>
	/// The plaintext value of the API key. This field is returned only in the response to API key creation and is never again available in the plaintext form.
	/// Example: "sup_sk_LZFWoLydp6S4S4KQpGVs1POzzp6cL1vyZ"
	/// </summary>
	[JsonProperty("plaintext")]
	public string? PlainText { get; set; }

	/// <summary>
	/// Last 8 characters of the API key.
	/// </summary>
	[JsonProperty("preview")]
	public string Preview { get; set; } = null!;

	/// <summary>
	/// The scopes assigned to the API key.
	/// </summary>
	[JsonProperty("scopes")]
	public List<string> Scopes { get; set; } = null!;
	
	/// <summary>
	/// Options: public secret
	/// Example: "secret"
	/// </summary>
	[JsonProperty("type")]
	public string Type { get; set; } = null!;

	/// <summary>
	/// The last update date of the API key.
	/// </summary>
	[JsonProperty("updated_at")]
	public DateTime UpdatedAt { get; set; }
}