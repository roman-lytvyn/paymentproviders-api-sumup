namespace PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// Instructions for the next action the payer or client must take.
/// </summary>
public class CheckoutNextStep
{
	[JsonProperty("full")]
	public string? Full { get; set; }
	/// <summary>
	/// Allowed presentation mechanisms for the next step. `iframe` means the flow can be embedded, while `browser` means it can be completed through a full-page redirect.
	/// </summary>
	[JsonProperty("mechanism")]
	public string[]? Mechanism { get; set; }
	/// <summary>
	/// HTTP method to use when following the next step.
	/// </summary>
	[JsonProperty("method")]
	public string? Method { get; set; }
	/// <summary>
	/// Parameters required to complete the next step. The exact keys depend on the payment provider and flow type.
	/// </summary>
	[JsonProperty("payload")] 
	public Dictionary<string, string>? Payload { get; set; }
	/// <summary>
	/// URL to open or submit in order to continue processing.
	/// </summary>
	[JsonProperty("url")]
	public string? Url { get; set;  }
}