namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>Configuration of a payment page hosted by SumUp.</summary>
public class HostedCheckout
{
	/// <summary>Whether the checkout gets a SumUp payment page.</summary>
	[JsonProperty("enabled")]
	public bool Enabled { get; set; }
}
