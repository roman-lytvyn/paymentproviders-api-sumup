namespace RL.PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class PaymentMethods
{
	/// <summary>
	/// List of transactions related to the payment.
	/// </summary>
	[JsonProperty("available_payment_methods")]
	public List<AvailablePaymentMethod>? AvailablePaymentMethods { get; set; }
}