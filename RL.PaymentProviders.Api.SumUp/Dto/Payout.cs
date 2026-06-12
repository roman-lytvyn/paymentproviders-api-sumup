namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System;
	using Newtonsoft.Json;

	public class Payout
	{
		[JsonProperty("amount")]
		public double Amount { get; set; }

		[JsonProperty("currency")]
		public string? Currency { get; set; }

		[JsonProperty("date")]
		public DateTime Date { get; set; }

		[JsonProperty("fee")]
		public double Fee { get; set; }

		[JsonProperty("id")]
		public long Id { get; set; }

		[JsonProperty("reference")]
		public string? Reference { get; set; }

		/// <summary>
		/// Possible values: [SUCCESSFUL, FAILED]
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		[JsonProperty("transaction_code")]
		public string? TransactionCode { get; set; }

		/// <summary>
		/// Possible values: [PAYOUT, CHARGE_BACK_DEDUCTION, REFUND_DEDUCTION, DD_RETURN_DEDUCTION, BALANCE_DEDUCTION]
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }
	}
}