namespace PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class Readers
{
	/// <summary>
	/// List of available readers.
	/// </summary>
	[JsonProperty("items")]
	public List<Reader> Items { get; set; } = new();

	/// <summary>
	/// Total count of readers.
	/// Example: 3
	/// </summary>
	[JsonProperty("total_count")]
	public int TotalCount { get; set; }
}