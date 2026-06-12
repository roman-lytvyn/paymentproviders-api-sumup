namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Collections.Generic;
	using Newtonsoft.Json;

	public class TransactionData
	{
		[JsonProperty("amount")]
		public string? Amount { get; set; }

		[JsonProperty("card")]
		public Card? Card { get; set; }

		[JsonProperty("currency")]
		public string? Currency { get; set; }

		[JsonProperty("customer_email")]
		public string? CustomerEmail { get; set; }

		[JsonProperty("entry_mode")]
		public string? EntryMode { get; set; }

		[JsonProperty("events")]
		public List<Event>? Events { get; set; }

		[JsonProperty("installments_count")]
		public int? InstallmentsCount { get; set; }

		[JsonProperty("location")]
		public Location? Location { get; set; }

		[JsonProperty("payment_type")]
		public string? PaymentType { get; set; }

		[JsonProperty("products")]
		public List<Product>? Products { get; set; }

		[JsonProperty("receipt_no")]
		public string? ReceiptNo { get; set; }

		[JsonProperty("status")]
		public string? Status { get; set; }

		[JsonProperty("timestamp")]
		public string? Timestamp { get; set; }

		[JsonProperty("tip_amount")]
		public string? TipAmount { get; set; }

		[JsonProperty("transaction_code")]
		public string? TransactionCode { get; set; }

		[JsonProperty("vat_amount")]
		public string? VatAmount { get; set; }

		[JsonProperty("vat_rates")]
		public List<VatRate>? VatRates { get; set; }

		[JsonProperty("verification_method")]
		public string? VerificationMethod { get; set; }
	}
}