namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp receipts.</summary>
	public interface IReceiptsService
	{
		/// <summary>
		/// Retrieves structured receipt data for a transaction.
		/// </summary>
		/// <param name="transactionId">SumUp unique transaction ID or transaction code, e.g. TS7HDYLSKD.</param>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="transactionEventId">Includes a specific transaction event, such as a refund, on the receipt.</param>
		Task<SumUpApiResponse<Receipt>> GetAsync([Required] string transactionId,
			[Required] string merchantCode,
			long? transactionEventId = null);

		/// <summary>
		/// Retrieves receipt specific data for a transaction.
		/// </summary>
		/// <param name="id">SumUp unique transaction ID or transaction code, e.g. TS7HDYLSKD.</param>
		/// <param name="mid">Merchant code.</param>
		/// <param name="transactionEventId">The ID of the transaction event (refund).</param>
		[Obsolete("The /v0.1/receipts endpoint is replaced by /v1.1/receipts. Use client.Receipts.GetAsync instead.")]
		Task<SumUpApiResponse<Receipt>> GetLegacyAsync([Required]string id, [Required]string mid, long? transactionEventId);
	}
}
