namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>Device a transaction was made on.</summary>
public class TransactionDevice
{
	/// <summary>
	/// Device name.
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// Device model.
	/// </summary>
	[JsonProperty("model")]
	public string? Model { get; set; }

	/// <summary>
	/// Device OS.
	/// </summary>
	[JsonProperty("system_name")]
	public string? SystemName { get; set; }

	/// <summary>
	/// Device OS version.
	/// </summary>
	[JsonProperty("system_version")]
	public string? SystemVersion { get; set; }

	/// <summary>
	/// Device UUID.
	/// </summary>
	[JsonProperty("uuid")]
	public string? Uuid { get; set; }
}
