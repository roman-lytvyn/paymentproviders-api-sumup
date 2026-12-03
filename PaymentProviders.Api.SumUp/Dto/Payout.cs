namespace PaymentProviders.Api.SumUp.Dto
{
	using System;
	using Newtonsoft.Json;

	/// <summary>
	/// A single payout-related record.
	/// 
	/// A record can represent either:
	/// - an actual payout sent to the merchant (`type = PAYOUT`)
	/// - a deduction applied against merchant funds for a refund, chargeback, direct debit return, or balance adjustment
	/// </summary>
	public class Payout
	{
		/// <summary>
		/// Amount of the payout or deduction in major units.
		/// </summary>
		[JsonProperty("amount")]
		public double Amount { get; set; }

		/// <summary>
		/// Three-letter ISO 4217 currency code of the payout.
		/// </summary>
		[JsonProperty("currency")]
		public string? Currency { get; set; }

		/// <summary>
		/// Payout date associated with the record, in `YYYY-MM-DD` format.
		/// </summary>
		[JsonProperty("date")]
		public DateTime Date { get; set; }

		/// <summary>
		/// Fee amount associated with the payout record, in major units.
		/// </summary>
		[JsonProperty("fee")]
		public double Fee { get; set; }

		/// <summary>
		/// Unique identifier of the payout-related record.
		/// </summary>
		[JsonProperty("id")]
		public long Id { get; set; }

		/// <summary>
		/// Processor or payout reference associated with the record.
		/// </summary>
		[JsonProperty("reference")]
		public string? Reference { get; set; }

		/// <summary>
		/// Possible values: [SUCCESSFUL, FAILED]
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		/// <summary>
		/// Transaction code of the original sale associated with the payout or deduction.
		/// </summary>
		[JsonProperty("transaction_code")]
		public string? TransactionCode { get; set; }

		/// <summary>
		/// Possible values: [PAYOUT, CHARGE_BACK_DEDUCTION, REFUND_DEDUCTION, DD_RETURN_DEDUCTION, BALANCE_DEDUCTION]
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }
	}
}