namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class TotalAmount
{
	/// <summary>
	/// Currency ISO 4217 code (e.g., EUR, USD).
	/// </summary>
	[JsonProperty("currency")]
	public string Currency { get; set; } = null!;

	/// <summary>
	/// The minor units of the currency.
	/// It represents the number of decimals of the currency.
	/// For the currencies CLP, COP and HUF, the minor unit is 0.
	/// </summary>
	[JsonProperty("minor_unit")]
	public int MinorUnit { get; set; }

	/// <summary>
	/// Total amount of the transaction. It must be a positive integer.
	/// </summary>
	[JsonProperty("value")]
	public int Value { get; set; }
}