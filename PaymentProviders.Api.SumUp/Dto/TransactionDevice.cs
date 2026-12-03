namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>Device a transaction was made on.</summary>
public class TransactionDevice
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("model")]
	public string? Model { get; set; }

	[JsonProperty("system_name")]
	public string? SystemName { get; set; }

	[JsonProperty("system_version")]
	public string? SystemVersion { get; set; }

	[JsonProperty("uuid")]
	public string? Uuid { get; set; }
}
