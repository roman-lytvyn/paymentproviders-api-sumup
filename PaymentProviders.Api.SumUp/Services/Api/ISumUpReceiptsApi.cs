namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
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
			[AliasAs("tx_event_id")][Query] long? transactionEventId = null);

		/// <summary>
		/// Retrieves receipt specific data for a transaction.
		/// </summary>
		/// <param name="id">SumUp unique transaction ID or transaction code, e.g. TS7HDYLSKD.</param>
		/// <param name="mid">Merchant code.</param>
		/// <param name="transactionEventId">The ID of the transaction event (refund).</param>
		[Get("/v0.1/receipts/{id}")]
		Task<IApiResponse<Receipt>> RetrieveReceiptDetailsAsync([Required]string id, [Required][Query]string mid, [AliasAs("tx_event_id")][Query]long? transactionEventId);
	}
}
