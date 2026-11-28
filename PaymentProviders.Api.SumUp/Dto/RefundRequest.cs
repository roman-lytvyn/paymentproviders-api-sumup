namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>
/// Optional body of a refund request. Omit the request (or the amount) to refund the transaction in full.
/// </summary>
public class RefundRequest
{
	/// <summary>
	/// Amount to refund in minor units of the transaction's currency, for example 500 for EUR 5.00.
	/// It must be greater than zero and cannot exceed the amount eligible for a refund.
	/// </summary>
	[JsonProperty("amount", NullValueHandling = NullValueHandling.Ignore)]
	public long? Amount { get; set; }
}
