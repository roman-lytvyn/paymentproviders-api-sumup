namespace PaymentProviders.Api.SumUp.Dto
{
	using System;
	using System.Diagnostics;
	using Newtonsoft.Json;

	/// <summary>
	/// Transaction entry returned in history listing responses.
	/// </summary>
	[DebuggerDisplay("{Type} {ProductSummary} {Amount.ToString(\"0.00\")}{Currency} {Status}")]
	public class TransactionHistory
	{
		/// <summary>
		/// Total amount of the transaction.
		/// Example: 10.1
		/// </summary>
		[JsonProperty("amount")]
		public double Amount { get; set; }

		/// <summary>
		/// Three-letter ISO4217 code of the currency for the amount. Currently supported currency values are enumerated above.
		/// Example: "EUR"
		/// </summary>
		[JsonProperty("currency")]
		public string? Currency { get; set; }

		/// <summary>
		/// Unique ID of the transaction.
		/// Example: "6b425463-3e1b-431d-83fa-1e51c2925e99"
		/// </summary>
		[JsonProperty("id")]
		public string Id { get; set; } = null!;

		/// <summary>
		/// Current number of the installment for deferred payments.
		/// </summary>
		[JsonProperty("installments_count")]
		public int InstallmentsCount { get; set; }

		/// <summary>
		/// Options: ECOM RECURRING BOLETO
		/// Payment type used for the transaction.
		/// </summary>
		[JsonProperty("payment_type")]
		public string? PaymentType { get; set; }

		/// <summary>
		/// Options: SUCCESSFUL CANCELLED FAILED PENDING
		/// Current status of the transaction.
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		/// <summary>
		/// Date and time of the creation of the transaction. Response format expressed according to ISO8601 code.
		/// Example: "2020-02-29T10:56:56.876Z"
		/// </summary>
		[JsonProperty("timestamp")]
		public DateTime Timestamp { get; set; }

		/// <summary>
		/// Transaction code returned by the acquirer/processing entity after processing the transaction.
		/// Example: "TEENSK4W2K"
		/// </summary>
		[JsonProperty("transaction_code")]
		public string? TransactionCode { get; set; }

		/// <summary>
		/// Options: SINGLE_PAYMENT TRUE_INSTALLMENT ACCELERATED_INSTALLMENT
		/// Payout plan of the registered user at the time when the transaction was made.
		/// </summary>
		[JsonProperty("payout_plan")]
		public string? PayoutPlan { get; set; }

		/// <summary>
		/// Number of payouts that are made to the registered user specified in the user property.
		/// </summary>
		[JsonProperty("payouts_received")]
		public int PayoutsReceived { get; set; }

		/// <summary>
		/// Total number of payouts to the registered user specified in the user property.
		/// </summary>
		[JsonProperty("payouts_total")]
		public int PayoutsTotal { get; set; }

		/// <summary>
		/// Short description of the payment. The value is taken from the description property of the related checkout resource.
		/// </summary>
		[JsonProperty("product_summary")]
		public string? ProductSummary { get; set; }

		/// <summary>
		/// Options: VISA AMEX CUP DINERS DISCOVER ELO ELV HIPERCARD JCB MAESTRO MASTERCARD VISA_ELECTRON VISA_VPAY UNKNOWN
		/// Issuing card network of the payment card used for the transaction.
		/// </summary>
		[JsonProperty("card_type")]
		public string? CardType { get; set; }

		/// <summary>
		/// Client-specific ID of the transaction.
		/// </summary>
		[JsonProperty("client_transaction_id")]
		public string? ClientTransactionId   { get; set; }
		
		/// <summary>
		/// Unique ID of the transaction.
		/// </summary>
		[JsonProperty("transaction_id")]
		public string? TransactionId { get; set; }

		/// <summary>
		/// Options: PAYMENT REFUND CHARGE_BACK
		/// Type of the transaction for the registered user specified in the user property.
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }

		/// <summary>
		/// Email address of the registered user (merchant) to whom the payment is made.
		/// </summary>
		[JsonProperty("user")]
		public string? User { get; set; }
	}
}