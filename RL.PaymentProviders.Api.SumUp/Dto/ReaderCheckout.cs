namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class ReaderCheckout
{
	[JsonProperty("data")]
	public ReaderCheckoutData? Data { get; set; }
}