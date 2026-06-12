namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class Settings
	{
		/// <summary>
		/// Adyen company
		/// </summary>
		[JsonProperty("adyen_company")]
		public string? AdyenCompany { get; set; }

		/// <summary>
		/// Adyen merchant code
		/// </summary>
		[JsonProperty("adyen_merchant_code")]
		public string? AdyenMerchantCode { get; set; }

		/// <summary>
		/// Adyen password
		/// </summary>
		[JsonProperty("adyen_password")]
		public string? AdyenPassword { get; set; }

		/// <summary>
		/// Adyen username
		/// </summary>
		[JsonProperty("adyen_user")]
		public string? AdyenUser { get; set; }

		/// <summary>
		/// Whether merchant will receive daily payout emails
		/// </summary>
		[JsonProperty("daily_payout_email")]
		public bool DailyPayoutEmail { get; set; }

		/// <summary>
		/// Whether merchant has gross settlement enabled
		/// </summary>
		[JsonProperty("gross_settlement")]
		public bool GrossSettlement { get; set; }

		/// <summary>
		/// Whether merchant will receive monthly payout emails
		/// </summary>
		[JsonProperty("monthly_payout_email")]
		public bool MonthlyPayoutEmail { get; set; }

		/// <summary>
		/// Whether merchant can make MOTO payments
		/// Possible values: [UNAVAILABLE, ENFORCED, ON, OFF]
		/// </summary>
		[JsonProperty("moto_payment")]
		public string? MotoPayment { get; set; }

		/// <summary>
		/// Payout Instrument
		/// </summary>
		[JsonProperty("payout_instrument")]
		public string? PayoutInstrument { get; set; }

		/// <summary>
		/// Whether merchant will receive payouts on demand
		/// </summary>
		[JsonProperty("payout_on_demand")]
		public bool PayoutOnDemand { get; set; }

		/// <summary>
		/// Whether merchant can edit payouts on demand
		/// </summary>
		[JsonProperty("payout_on_demand_available")]
		public bool PayoutOnDemandAvailable { get; set; }

		/// <summary>
		/// Payout frequency
		/// </summary>
		[JsonProperty("payout_period")]
		public string? PayoutPeriod { get; set; }

		/// <summary>
		/// Payout type
		/// </summary>
		[JsonProperty("payout_type")]
		public string? PayoutType { get; set; }

		/// <summary>
		/// Whether to show printers in mobile app
		/// </summary>
		[JsonProperty("printers_enabled")]
		public bool PrintersEnabled { get; set; }

		/// <summary>
		/// Stone merchant code
		/// </summary>
		[JsonProperty("stone_merchant_code")]
		public string? StoneMerchantCode { get; set; }

		/// <summary>
		/// Whether to show tax in receipts (saved per transaction)
		/// </summary>
		[JsonProperty("tax_enabled")]
		public bool TaxEnabled { get; set; }
	}
}