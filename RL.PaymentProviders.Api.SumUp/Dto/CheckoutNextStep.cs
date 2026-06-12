namespace RL.PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class CheckoutNextStep
{
	[JsonProperty("full")]
	public string? Full { get; set; }
	[JsonProperty("mechanism")]
	public string[]? Mechanism { get; set; }
	[JsonProperty("method")]
	public string? Method { get; set; }
	[JsonProperty("payload")] 
	public Dictionary<string, string>? Payload { get; set; }
	[JsonProperty("url")]
	public string? Url { get; set;  }
}