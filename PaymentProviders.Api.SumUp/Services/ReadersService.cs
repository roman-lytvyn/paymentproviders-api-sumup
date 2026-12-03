namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class ReadersService : IReadersService
	{
		private readonly SumUpTransport _transport;

		internal ReadersService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Readers>> ListAsync(string merchantCode, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListReadersAsync(merchantCode, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Reader>> CreateAsync(string merchantCode, ReaderToCreate reader, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateReaderAsync(merchantCode, reader, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Reader>> GetAsync(string merchantCode, string id, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrieveReaderAsync(merchantCode, id, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Reader>> UpdateAsync(string merchantCode, string id, ReaderToUpdate reader, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.UpdateReaderAsync(merchantCode, id, reader, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse> DeleteAsync(string merchantCode, string id, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.DeleteReaderAsync(merchantCode, id, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderStatusResponse>> GetStatusAsync(string merchantCode, string id, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetReaderStatusAsync(merchantCode, id, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderSettingsResponse>> GetSettingsAsync(string merchantCode, string id, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetReaderSettingsAsync(merchantCode, id, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderSettingsUpdateResponse>> UpdateSettingsAsync(string merchantCode, string id, ReaderSettingsToUpdate settings, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.UpdateReaderSettingsAsync(merchantCode, id, settings, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderCheckout>> CreateCheckoutAsync(string merchantCode, string id, ReaderCheckoutToCreate readerCheckout, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateReaderCheckoutAsync(merchantCode, id, readerCheckout, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderCheckoutDetailsResponse>> GetCheckoutAsync(string merchantCode, string id, string checkoutId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetReaderCheckoutAsync(merchantCode, id, checkoutId, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderGoCheckoutResponse>> CreateGoCheckoutAsync(string merchantCode, string id, ReaderGoCheckoutRequest request, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateReaderGoCheckoutAsync(merchantCode, id, request, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse> TerminateCheckoutAsync(string merchantCode, string id, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateReaderTerminateActionAsync(merchantCode, id, cancellationToken));
	}
}
