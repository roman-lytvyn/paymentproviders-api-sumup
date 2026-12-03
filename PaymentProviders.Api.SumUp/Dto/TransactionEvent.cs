namespace PaymentProviders.Api.SumUp.Dto
{
	using System;
	using System.Diagnostics;
	using Newtonsoft.Json;

	/// <summary>
	/// High-level transaction event details.
	/// </summary>
	[DebuggerDisplay("{EventType} {Status} {Amount}")]
	public class TransactionEvent
	{
		/// <summary>
		/// List of transaction events related to the transaction.
		/// </summary>
		[JsonProperty("amount")]
		public double Amount { get; set; }

		/// <summary>
		/// Date when the transaction event occurred.
		/// </summary>
		[JsonProperty("date")]
		public DateTime Date { get; set; }

		/// <summary>
		/// Date when the transaction event is due to occur.
		/// </summary>
		[JsonProperty("due_date")]
		public DateTime DueDate { get; set; }

		/// <summary>
		/// Type of the transaction event.
		/// </summary>
		[JsonProperty("event_type")]
		public string? EventType { get; set; }

		/// <summary>
		/// Unique ID of the transaction event.
		/// </summary>
		[JsonProperty("id")]
		public long Id { get; set; }

		/// <summary>
		/// Consequtive number of the installment that is paid. Applicable only payout events, i.e. event_type = PAYOUT.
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
	}
}