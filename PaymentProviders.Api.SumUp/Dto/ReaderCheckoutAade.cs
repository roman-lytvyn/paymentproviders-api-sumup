namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>Fiscal data of a reader checkout for the Greek tax authority (AADE).</summary>
public class ReaderCheckoutAade
{
	[JsonProperty("provider_id")]
	public string? ProviderId { get; set; }

	[JsonProperty("signature")]
	public string? Signature { get; set; }

	[JsonProperty("signature_data")]
	public string? SignatureData { get; set; }
}
