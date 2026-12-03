namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class ReceiptsService : IReceiptsService
	{
		private readonly SumUpTransport _transport;

		internal ReceiptsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Receipt>> GetAsync(string transactionId, string merchantCode, long? transactionEventId = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetReceiptAsync(transactionId, merchantCode, transactionEventId, cancellationToken));
	}
}
