namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>Amounts of a transaction at one VAT rate.</summary>
public class TransactionVatRate
{
	[JsonProperty("rate")]
	public double? Rate { get; set; }

	[JsonProperty("net")]
	public double? Net { get; set; }

	[JsonProperty("vat")]
	public double? Vat { get; set; }

	[JsonProperty("gross")]
	public double? Gross { get; set; }
}
