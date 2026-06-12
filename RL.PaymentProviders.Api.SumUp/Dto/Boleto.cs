namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class Boleto
{
	[JsonProperty("barcode")]
	public string? Barcode { get; set; }
	[JsonProperty("url")]
	public string? Url { get; set; }
}