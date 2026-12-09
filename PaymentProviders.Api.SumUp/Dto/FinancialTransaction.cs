namespace PaymentProviders.Api.SumUp.Dto
{
	using System;
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{Type} {Amount.ToString(\"0.00\")}{Currency}")]
	public class FinancialTransaction
	{
		[JsonProperty("amount")]
		public double Amount { get; set; }

		/// <seealso cref="SumUpCurrencies"/>
		[JsonProperty("currency")]
		public string? Currency { get; set; }

		[JsonProperty("external_reference")]
		public string? ExternalReference { get; set; }

		[JsonProperty("id")]
		public string Id { get; set; } = null!;

		[JsonProperty("timestamp")]
		public DateTime Timestamp { get; set; }

		[JsonProperty("transaction_code")]
		public string? TransactionCode { get; set; }

		/// <seealso cref="SumUpTransactionHistoryTypes"/>
		[JsonProperty("type")]
		public string? Type { get; set; }
	}
}