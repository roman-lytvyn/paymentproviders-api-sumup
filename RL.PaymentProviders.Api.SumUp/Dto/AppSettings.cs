namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Collections.Generic;
	using Newtonsoft.Json;

	public class AppSettings
	{
		/// <summary>
		/// Advanced mode.
		/// </summary>
		[JsonProperty("advanced_mode")]
		public string? AdvancedMode { get; set; }

		/// <summary>
		/// Barcode scanner.
		/// </summary>
		[JsonProperty("barcode_scanner")]
		public string? BarcodeScanner { get; set; }

		/// <summary>
		/// Cash payment.
		/// </summary>
		[JsonProperty("cash_payment")]
		public string? CashPayment { get; set; }

		/// <summary>
		/// Checkout preference
		/// </summary>
		[JsonProperty("checkout_preference")]
		public string? CheckoutPreference { get; set; }

		/// <summary>
		/// Expected max transaction amount.
		/// </summary>
		[JsonProperty("expected_max_transaction_amount")]
		public int? ExpectedMaxTransactionAmount { get; set; }

		/// <summary>
		/// Include vat.
		/// </summary>
		[JsonProperty("include_vat")]
		public bool? IncludeVat { get; set; }

		/// <summary>
		/// Manual entry.
		/// </summary>
		[JsonProperty("manual_entry")]
		public string? ManualEntry { get; set; }

		/// <summary>
		/// Manual entry tutorial.
		/// </summary>
		[JsonProperty("manual_entry_tutorial")]
		public bool? ManualEntryTutorial { get; set; }

		/// <summary>
		/// Mobile payment.
		/// </summary>
		[JsonProperty("mobile_payment")]
		public string? MobilePayment { get; set; }

		/// <summary>
		/// Mobile payment tutorial.
		/// </summary>
		[JsonProperty("mobile_payment_tutorial")]
		public bool? MobilePaymentTutorial { get; set; }

		/// <summary>
		/// Reader payment.
		/// </summary>
		[JsonProperty("reader_payment")]
		public string? ReaderPayment { get; set; }

		/// <summary>
		/// Referral.
		/// </summary>
		[JsonProperty("referral")]
		public string? Referral { get; set; }

		/// <summary>
		/// Tax enabled.
		/// </summary>
		[JsonProperty("tax_enabled")]
		public bool? TaxEnabled { get; set; }

		/// <summary>
		/// Terminal mode tutorial.
		/// </summary>
		[JsonProperty("terminal_mode_tutorial")]
		public bool? TerminalModeTutorial { get; set; }

		/// <summary>
		/// Tip rates.
		/// </summary>
		[JsonProperty("tip_rates")]
		public List<int?>? TipRates { get; set; }

		/// <summary>
		/// Tipping.
		/// </summary>
		[JsonProperty("tipping")]
		public string? Tipping { get; set; }
	}
}