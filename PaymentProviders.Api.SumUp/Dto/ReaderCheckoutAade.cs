namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>Fiscal data of a reader checkout for the Greek tax authority (AADE).</summary>
public class ReaderCheckoutAade
{
	/// <summary>
	/// The identifier of the AADE signature provider.
	/// </summary>
	[JsonProperty("provider_id")]
	public string? ProviderId { get; set; }

	/// <summary>
	/// The base64 encoded signature of the transaction data.
	/// </summary>
	[JsonProperty("signature")]
	public string? Signature { get; set; }

	/// <summary>
	/// The string containing the signed transaction data.
	/// </summary>
	[JsonProperty("signature_data")]
	public string? SignatureData { get; set; }
}
