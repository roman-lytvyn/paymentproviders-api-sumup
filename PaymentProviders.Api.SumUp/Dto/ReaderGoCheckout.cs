namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>
/// Amount in minor units together with its currency.
/// </summary>
public class ReaderAmount
{
	/// <summary>
	/// Currency ISO 4217 code. Example: "EUR"
	/// </summary>
	[JsonProperty("currency")]
	public string Currency { get; set; } = null!;

	/// <summary>
	/// Amount in minor units (for example cents): EUR 10.00 is 1000.
	/// </summary>
	[JsonProperty("value")]
	public long Value { get; set; }
}

/// <summary>
/// Context about the integration that initiates a payment.
/// </summary>
public class ReaderAffiliate
{
	/// <summary>
	/// Application ID registered in the SumUp affiliate keys. Example: "com.example.app"
	/// </summary>
	[JsonProperty("app_id")]
	public string AppId { get; set; } = null!;

	/// <summary>
	/// Affiliate key.
	/// </summary>
	[JsonProperty("key")]
	public string Key { get; set; } = null!;
}

/// <summary>
/// Request to start a payment on a SumUp Go terminal.
/// </summary>
public class ReaderGoCheckoutRequest
{
	/// <summary>
	/// Amount charged on the reader, including any tip.
	/// </summary>
	[JsonProperty("total_amount")]
	public ReaderAmount TotalAmount { get; set; } = null!;

	/// <summary>
	/// Caller-supplied correlation identifier. It is used as an idempotency key: repeating the request
	/// with the same value returns the result of the original payment instead of creating a duplicate.
	/// </summary>
	[JsonProperty("client_transaction_id")]
	public string ClientTransactionId { get; set; } = null!;

	/// <summary>
	/// Portion of the total amount that is a tip, in minor units.
	/// </summary>
	[JsonProperty("tip_amount", NullValueHandling = NullValueHandling.Ignore)]
	public long? TipAmount { get; set; }

	/// <summary>
	/// Optional context about the integration initiating the payment.
	/// </summary>
	[JsonProperty("affiliate", NullValueHandling = NullValueHandling.Ignore)]
	public ReaderAffiliate? Affiliate { get; set; }
}

public class ReaderGoCheckoutResponse
{
	[JsonProperty("data")]
	public ReaderGoCheckoutResponseData? Data { get; set; }
}

public class ReaderGoCheckoutResponseData
{
	/// <summary>
	/// Caller-supplied correlation identifier that was provided in the request.
	/// </summary>
	[JsonProperty("client_transaction_id")]
	public string? ClientTransactionId { get; set; }

	/// <summary>
	/// Transaction code returned by the acquirer/processing entity after processing the transaction.
	/// </summary>
	[JsonProperty("transaction_code")]
	public string? TransactionCode { get; set; }
}
