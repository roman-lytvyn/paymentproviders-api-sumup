namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class Receipt
	{
		[JsonProperty("acquirer_data")]
		public AcquirerData? AcquirerData { get; set; }

		[JsonProperty("emv_data")]
		public EmvData? EmvData { get; set; }

		[JsonProperty("merchant_data")]
		public MerchantData? MerchantData { get; set; }

		[JsonProperty("transaction_data")]
		public TransactionData? TransactionData { get; set; }
	}
}