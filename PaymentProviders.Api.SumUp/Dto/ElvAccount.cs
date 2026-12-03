namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>Card account of an ELV transaction.</summary>
public class ElvAccount
{
	[JsonProperty("sort_code")]
	public string? SortCode { get; set; }

	[JsonProperty("last_4_digits")]
	public string? Last4Digits { get; set; }

	[JsonProperty("sequence_no")]
	public int? SequenceNo { get; set; }

	[JsonProperty("iban")]
	public string? Iban { get; set; }
}
