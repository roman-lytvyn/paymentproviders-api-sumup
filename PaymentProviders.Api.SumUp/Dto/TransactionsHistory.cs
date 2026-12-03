namespace PaymentProviders.Api.SumUp.Dto
{
	using System.Collections.Generic;
	using Newtonsoft.Json;

	public class TransactionsHistory
	{
		/// <summary>
		/// Transactions in the current result page.
		/// </summary>
		[JsonProperty("items")]
		public List<TransactionHistory>? Items { get; set; }

		/// <summary>
		/// Pagination links for navigating the transaction history.
		/// </summary>
		[JsonProperty("links")]
		public List<Link>? Links { get; set; }
	}
}