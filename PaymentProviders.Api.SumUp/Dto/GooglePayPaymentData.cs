namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary><c>PaymentData</c> object received from Google Pay.</summary>
public class GooglePayPaymentData
{
	[JsonProperty("apiVersion")]
	public int? ApiVersion { get; set; }

	[JsonProperty("apiVersionMinor")]
	public int? ApiVersionMinor { get; set; }

	[JsonProperty("paymentMethodData")]
	public GooglePayPaymentMethodData? PaymentMethodData { get; set; }
}

/// <summary>Chosen Google Pay payment method.</summary>
public class GooglePayPaymentMethodData
{
	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("info")]
	public GooglePayCardInfo? Info { get; set; }

	[JsonProperty("tokenizationData")]
	public GooglePayTokenizationData? TokenizationData { get; set; }
}

/// <summary>Card behind a Google Pay payment method.</summary>
public class GooglePayCardInfo
{
	[JsonProperty("cardNetwork")]
	public string? CardNetwork { get; set; }

	/// <summary>Last digits of the card.</summary>
	[JsonProperty("cardDetails")]
	public string? CardDetails { get; set; }
}

/// <summary>Payment token of Google Pay.</summary>
public class GooglePayTokenizationData
{
	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("token")]
	public string? Token { get; set; }
}
