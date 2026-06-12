namespace RL.PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class CheckoutPaymentMethods
{
	[JsonProperty("items")]
	public List<CheckoutPaymentMethod>? Items { get; set; }
}