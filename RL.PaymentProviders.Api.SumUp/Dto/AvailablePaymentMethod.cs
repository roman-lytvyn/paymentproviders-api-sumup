namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class AvailablePaymentMethod
{
	/// <summary>
	/// The ID of the payment method.
	/// </summary>
	[JsonProperty("id")]
	public string Id { get; set; }  = null!;
}