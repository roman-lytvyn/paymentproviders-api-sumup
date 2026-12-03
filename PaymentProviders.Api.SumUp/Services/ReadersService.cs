namespace PaymentProviders.Api.SumUp
{
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class ReadersService : IReadersService
	{
		private readonly SumUpTransport _transport;

		internal ReadersService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Readers>> ListAsync(string merchantCode)
			=> _transport.SendAsync(_transport.Api.ListReadersAsync(merchantCode));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Reader>> CreateAsync(string merchantCode, ReaderToCreate reader)
			=> _transport.SendAsync(_transport.Api.CreateReaderAsync(merchantCode, reader));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Reader>> GetAsync(string merchantCode, string id)
			=> _transport.SendAsync(_transport.Api.RetrieveReaderAsync(merchantCode, id));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Reader>> UpdateAsync(string merchantCode, string id, ReaderToUpdate reader)
			=> _transport.SendAsync(_transport.Api.UpdateReaderAsync(merchantCode, id, reader));

		/// <inheritdoc />
		public Task<SumUpApiResponse> DeleteAsync(string merchantCode, string id)
			=> _transport.SendAsync(_transport.Api.DeleteReaderAsync(merchantCode, id));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderStatusResponse>> GetStatusAsync(string merchantCode, string id)
			=> _transport.SendAsync(_transport.Api.GetReaderStatusAsync(merchantCode, id));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderSettingsResponse>> GetSettingsAsync(string merchantCode, string id)
			=> _transport.SendAsync(_transport.Api.GetReaderSettingsAsync(merchantCode, id));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderSettingsUpdateResponse>> UpdateSettingsAsync(string merchantCode, string id, ReaderSettingsToUpdate settings)
			=> _transport.SendAsync(_transport.Api.UpdateReaderSettingsAsync(merchantCode, id, settings));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderCheckout>> CreateCheckoutAsync(string merchantCode, string id, ReaderCheckoutToCreate readerCheckout)
			=> _transport.SendAsync(_transport.Api.CreateReaderCheckoutAsync(merchantCode, id, readerCheckout));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderCheckoutDetailsResponse>> GetCheckoutAsync(string merchantCode, string id, string checkoutId)
			=> _transport.SendAsync(_transport.Api.GetReaderCheckoutAsync(merchantCode, id, checkoutId));

		/// <inheritdoc />
		public Task<SumUpApiResponse<ReaderGoCheckoutResponse>> CreateGoCheckoutAsync(string merchantCode, string id, ReaderGoCheckoutRequest request)
			=> _transport.SendAsync(_transport.Api.CreateReaderGoCheckoutAsync(merchantCode, id, request));

		/// <inheritdoc />
		public Task<SumUpApiResponse> TerminateCheckoutAsync(string merchantCode, string id)
			=> _transport.SendAsync(_transport.Api.CreateReaderTerminateActionAsync(merchantCode, id));
	}
}
