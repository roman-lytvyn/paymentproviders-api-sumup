namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Collections.Generic;
	using Newtonsoft.Json;

	public class TransactionsHistory
	{
		[JsonProperty("items")]
		public List<TransactionHistory>? Items { get; set; }

		[JsonProperty("links")]
		public List<Link>? Links { get; set; }
	}
}