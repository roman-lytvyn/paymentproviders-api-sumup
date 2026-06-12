namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class Permissions
	{
		[JsonProperty("create_moto_payments")]
		public bool? CreateMotoPayments { get; set; }

		[JsonProperty("create_referral")]
		public bool? CreateReferral { get; set; }

		[JsonProperty("full_transaction_history_view")]
		public bool? FullTransactionHistoryView { get; set; }

		[JsonProperty("refund_transactions")]
		public bool? RefundTransactions { get; set; }
	}
}