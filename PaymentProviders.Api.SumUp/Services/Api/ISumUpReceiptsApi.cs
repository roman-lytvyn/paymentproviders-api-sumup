namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpReceiptsApi
	{
		/// <summary>
		/// Retrieves structured receipt data for a transaction.
		/// </summary>
		/// <param name="transactionId">SumUp unique transaction ID or transaction code, e.g. TS7HDYLSKD.</param>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="transactionEventId">Includes a specific transaction event, such as a refund, on the receipt.</param>
		[Get("/v1.1/receipts/{transactionId}")]
		Task<IApiResponse<Receipt>> GetReceiptAsync([Required] string transactionId,
			[Required][AliasAs("mid")][Query] string merchantCode,
			[AliasAs("tx_event_id")][Query] long? transactionEventId = null, CancellationToken cancellationToken = default);
	}
}
