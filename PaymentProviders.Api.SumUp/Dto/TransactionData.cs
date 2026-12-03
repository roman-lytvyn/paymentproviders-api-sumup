namespace PaymentProviders.Api.SumUp.Dto
{
	using System.Collections.Generic;
	using Newtonsoft.Json;

	/// <summary>
	/// Transaction details displayed on a receipt.
	/// </summary>
	public class TransactionData
	{
		/// <summary>
		/// Total transaction amount, in major units.
		/// </summary>
		[JsonProperty("amount")]
		public string? Amount { get; set; }

		/// <summary>
		/// Payment card details displayed on the receipt.
		/// </summary>
		[JsonProperty("card")]
		public Card? Card { get; set; }

		/// <summary>
		/// Three-letter ISO 4217 currency code of the transaction.
		/// </summary>
		[JsonProperty("currency")]
		public string? Currency { get; set; }

		[JsonProperty("customer_email")]
		public string? CustomerEmail { get; set; }

		/// <summary>
		/// Entry mode of the payment details.
		/// </summary>
		[JsonProperty("entry_mode")]
		public string? EntryMode { get; set; }

		/// <summary>
		/// Transaction events displayed on the receipt.
		/// </summary>
		[JsonProperty("events")]
		public List<Event>? Events { get; set; }

		/// <summary>
		/// Number of installments.
		/// </summary>
		[JsonProperty("installments_count")]
		public int? InstallmentsCount { get; set; }

		[JsonProperty("location")]
		public Location? Location { get; set; }

		/// <summary>
		/// Payment type used for the transaction.
		/// </summary>
		[JsonProperty("payment_type")]
		public string? PaymentType { get; set; }

		/// <summary>
		/// Products associated with the transaction.
		/// </summary>
		[JsonProperty("products")]
		public List<Product>? Products { get; set; }

		/// <summary>
		/// Receipt number associated with the transaction.
		/// </summary>
		[JsonProperty("receipt_no")]
		public string? ReceiptNo { get; set; }

		/// <summary>
		/// Current processing status of the transaction.
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		/// <summary>
		/// The timestamp of when the transaction was created.
		/// </summary>
		[JsonProperty("timestamp")]
		public string? Timestamp { get; set; }

		/// <summary>
		/// Tip included in the transaction amount, in major units.
		/// </summary>
		[JsonProperty("tip_amount")]
		public string? TipAmount { get; set; }

		/// <summary>
		/// Transaction code returned after processing the transaction.
		/// </summary>
		[JsonProperty("transaction_code")]
		public string? TransactionCode { get; set; }

		/// <summary>
		/// VAT included in the transaction amount, in major units.
		/// </summary>
		[JsonProperty("vat_amount")]
		public string? VatAmount { get; set; }

		/// <summary>
		/// VAT breakdown for the transaction.
		/// </summary>
		[JsonProperty("vat_rates")]
		public List<VatRate>? VatRates { get; set; }

		/// <summary>
		/// Cardholder verification method.
		/// </summary>
		[JsonProperty("verification_method")]
		public string? VerificationMethod { get; set; }
	}
}