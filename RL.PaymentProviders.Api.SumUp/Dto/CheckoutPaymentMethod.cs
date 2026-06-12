namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class CheckoutPaymentMethod
{
	[JsonProperty("id")]
	public string Id { get; set; }  = null!;
	
	[JsonProperty("name")]
	public string Name { get; set; }  = null!;
}