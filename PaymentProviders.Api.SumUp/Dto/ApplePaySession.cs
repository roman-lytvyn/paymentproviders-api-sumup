namespace PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>Apple Pay merchant session. Pass it to <c>completeMerchantValidation</c> in the browser.</summary>
public class ApplePaySession
{
	[JsonProperty("epochTimestamp")]
	public long? EpochTimestamp { get; set; }

	[JsonProperty("expiresAt")]
	public long? ExpiresAt { get; set; }

	[JsonProperty("merchantSessionIdentifier")]
	public string? MerchantSessionIdentifier { get; set; }

	[JsonProperty("nonce")]
	public string? Nonce { get; set; }

	[JsonProperty("merchantIdentifier")]
	public string? MerchantIdentifier { get; set; }

	[JsonProperty("domainName")]
	public string? DomainName { get; set; }

	[JsonProperty("displayName")]
	public string? DisplayName { get; set; }

	[JsonProperty("signature")]
	public string? Signature { get; set; }

	[JsonProperty("operationalAnalyticsIdentifier")]
	public string? OperationalAnalyticsIdentifier { get; set; }

	[JsonProperty("retries")]
	public int? Retries { get; set; }

	[JsonProperty("pspId")]
	public string? PspId { get; set; }

	// Fields Apple adds later survive a round trip through Newtonsoft.
	[JsonExtensionData]
#pragma warning disable CS0169 // Only the serializer reads and writes it.
	private IDictionary<string, JToken>? _other;
#pragma warning restore CS0169
}
