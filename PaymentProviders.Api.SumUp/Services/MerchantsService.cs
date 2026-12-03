namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class MerchantsService : IMerchantsService
	{
		private readonly SumUpTransport _transport;

		internal MerchantsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<MerchantDetails>> GetAsync(string merchantCode, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetMerchantAsync(merchantCode, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<MerchantPersons>> ListPersonsAsync(string merchantCode, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListMerchantPersonsAsync(merchantCode, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<MerchantPerson>> GetPersonAsync(string merchantCode, string personId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetMerchantPersonAsync(merchantCode, personId, cancellationToken));
	}
}
