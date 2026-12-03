namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>What Apple Pay hands to the web page after the payer approves (<c>ApplePayPayment</c>).</summary>
public class ApplePayPayment
{
	[JsonProperty("token")]
	public ApplePayToken? Token { get; set; }
}

/// <summary>Payment token of Apple Pay.</summary>
public class ApplePayToken
{
	/// <summary>Encrypted payment data.</summary>
	[JsonProperty("paymentData")]
	public ApplePayPaymentData? PaymentData { get; set; }

	/// <summary>Card the payer chose.</summary>
	[JsonProperty("paymentMethod")]
	public ApplePayPaymentMethod? PaymentMethod { get; set; }

	[JsonProperty("transactionIdentifier")]
	public string? TransactionIdentifier { get; set; }
}

/// <summary>Encrypted payment data of an Apple Pay token.</summary>
public class ApplePayPaymentData
{
	[JsonProperty("data")]
	public string? Data { get; set; }

	[JsonProperty("signature")]
	public string? Signature { get; set; }

	[JsonProperty("header")]
	public ApplePayPaymentDataHeader? Header { get; set; }

	/// <summary>For example <c>EC_v1</c> or <c>RSA_v1</c>.</summary>
	[JsonProperty("version")]
	public string? Version { get; set; }
}

/// <summary>Header of the encrypted payment data.</summary>
public class ApplePayPaymentDataHeader
{
	[JsonProperty("publicKeyHash")]
	public string? PublicKeyHash { get; set; }

	/// <summary>Sent with <c>EC_v1</c>.</summary>
	[JsonProperty("ephemeralPublicKey")]
	public string? EphemeralPublicKey { get; set; }

	/// <summary>Sent with <c>RSA_v1</c>.</summary>
	[JsonProperty("wrappedKey")]
	public string? WrappedKey { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }

	[JsonProperty("applicationData")]
	public string? ApplicationData { get; set; }
}

/// <summary>Card behind an Apple Pay token.</summary>
public class ApplePayPaymentMethod
{
	[JsonProperty("displayName")]
	public string? DisplayName { get; set; }

	[JsonProperty("network")]
	public string? Network { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }
}
