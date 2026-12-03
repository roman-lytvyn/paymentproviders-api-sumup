namespace PaymentProviders.Api.SumUp.Dto
{
	using System;
	using System.Diagnostics;
	using Newtonsoft.Json;

	/// <summary>
	/// High-level transaction event details.
	/// </summary>
	[DebuggerDisplay("{Type} {Status} {Amount}")]
	public class Event
	{
		/// <summary>
		/// Amount of the event.
		/// </summary>
		[JsonProperty("amount")]
		public double Amount { get; set; }

		/// <summary>
		/// Amount deducted for the event.
		/// </summary>
		[JsonProperty("deducted_amount")]
		public double DeductedAmount { get; set; }

		/// <summary>
		/// Fee deducted from the merchant for the event, in major units.
		/// </summary>
		[JsonProperty("deducted_fee_amount")]
		public double DeductedFeeAmount { get; set; }

		/// <summary>
		/// Amount of the fee deducted for the event.
		/// </summary>
		[JsonProperty("fee_amount")]
		public double FeeAmount { get; set; }

		/// <summary>
		/// Unique ID of the transaction event.
		/// </summary>
		[JsonProperty("id")]
		public long Id { get; set; }

		/// <summary>
		/// Consecutive number of the installment.
		/// </summary>
		[JsonProperty("installment_number")]
		public int InstallmentNumber { get; set; }

		/// <summary>
		/// Status of the transaction event.
		/// Possible values: [PENDING, SCHEDULED, FAILED, REFUNDED, SUCCESSFUL, PAID_OUT]
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		/// <summary>
		/// Date and time of the transaction event.
		/// </summary>
		[JsonProperty("timestamp")]
		public DateTime Timestamp { get; set; }

		/// <summary>
		/// Unique ID of the transaction.
		/// </summary>
		[JsonProperty("transaction_id")]
		public string? TransactionId { get; set; }

		/// <summary>
		/// Type of the transaction event.
		/// Possible values: [PAYOUT, CHARGE_BACK, REFUND, PAYOUT_DEDUCTION]
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }

		[JsonProperty("receipt_no")]
		public string? ReceiptNo { get; set; }
	}
}