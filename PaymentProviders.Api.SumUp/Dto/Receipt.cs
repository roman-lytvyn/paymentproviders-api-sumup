namespace PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	/// <summary>
	/// Structured receipt details for a transaction. The transaction's `amount`, `vat_amount`, and `tip_amount`, as well as event amounts, are returned as decimal strings in major currency units, for example `"10.10"` for EUR 10.10.
	/// </summary>
	public class Receipt
	{
		/// <summary>
		/// Acquirer-specific metadata related to the card authorization.
		/// </summary>
		[JsonProperty("acquirer_data")]
		public AcquirerData? AcquirerData { get; set; }

		/// <summary>
		/// EMV-specific metadata returned for card-present payments.
		/// </summary>
		[JsonProperty("emv_data")]
		public EmvData? EmvData { get; set; }

		/// <summary>
		/// Merchant details displayed on a transaction receipt.
		/// </summary>
		[JsonProperty("merchant_data")]
		public MerchantData? MerchantData { get; set; }

		/// <summary>
		/// Transaction details displayed on a receipt.
		/// </summary>
		[JsonProperty("transaction_data")]
		public TransactionData? TransactionData { get; set; }
	}
}