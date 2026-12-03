namespace PaymentProviders.Api.SumUp
{
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class MerchantsService : IMerchantsService
	{
		private readonly SumUpTransport _transport;

		internal MerchantsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<MerchantDetails>> GetAsync(string merchantCode)
			=> _transport.SendAsync(_transport.Api.GetMerchantAsync(merchantCode));

		/// <inheritdoc />
		public Task<SumUpApiResponse<MerchantPersons>> ListPersonsAsync(string merchantCode)
			=> _transport.SendAsync(_transport.Api.ListMerchantPersonsAsync(merchantCode));

		/// <inheritdoc />
		public Task<SumUpApiResponse<MerchantPerson>> GetPersonAsync(string merchantCode, string personId)
			=> _transport.SendAsync(_transport.Api.GetMerchantPersonAsync(merchantCode, personId));
	}
}
