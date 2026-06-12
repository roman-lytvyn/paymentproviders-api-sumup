namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class Collection
{
	[JsonProperty("status")]
	public string? Status { get; set; }
}