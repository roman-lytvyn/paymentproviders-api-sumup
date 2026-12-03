namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>Card account of an ELV transaction.</summary>
public class ElvAccount
{
	/// <summary>
	/// ELV card sort code.
	/// </summary>
	[JsonProperty("sort_code")]
	public string? SortCode { get; set; }

	/// <summary>
	/// ELV card account number last 4 digits.
	/// </summary>
	[JsonProperty("last_4_digits")]
	public string? Last4Digits { get; set; }

	/// <summary>
	/// ELV card sequence number.
	/// </summary>
	[JsonProperty("sequence_no")]
	public int? SequenceNo { get; set; }

	/// <summary>
	/// ELV IBAN.
	/// </summary>
	[JsonProperty("iban")]
	public string? Iban { get; set; }
}
