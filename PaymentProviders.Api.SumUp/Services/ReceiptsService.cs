namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class ReceiptsService : IReceiptsService
	{
		private readonly SumUpTransport _transport;

		internal ReceiptsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Receipt>> GetAsync(string transactionId, string merchantCode, long? transactionEventId = null)
			=> _transport.SendAsync(_transport.Api.GetReceiptAsync(transactionId, merchantCode, transactionEventId));

		/// <inheritdoc />
		[Obsolete("The /v0.1/receipts endpoint is replaced by /v1.1/receipts. Use client.Receipts.GetAsync instead.")]
		public Task<SumUpApiResponse<Receipt>> GetLegacyAsync(string id, string mid, long? transactionEventId)
			=> _transport.SendAsync(_transport.Api.RetrieveReceiptDetailsAsync(id, mid, transactionEventId));
	}
}
