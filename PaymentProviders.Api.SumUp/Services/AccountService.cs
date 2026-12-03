namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class AccountService : IAccountService
	{
		private readonly SumUpTransport _transport;

		internal AccountService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<MyAccount>> GetAsync()
			=> _transport.SendAsync(_transport.Api.RetrieveAccountAsync());

		/// <inheritdoc />
		public Task<SumUpApiResponse<PersonalProfile>> GetPersonalProfileAsync()
			=> _transport.SendAsync(_transport.Api.RetrievePersonalProfileAsync());

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/merchant-profile endpoint is replaced by /v1/merchants/{merchant_code}. Use client.Merchants.GetAsync instead.")]
		public Task<SumUpApiResponse<MerchantProfile>> GetMerchantProfileAsync()
			=> _transport.SendAsync(_transport.Api.RetrieveMerchantProfileAsync());

		/// <inheritdoc />
		public Task<SumUpApiResponse<BankAccount[]>> ListBankAccountsAsync(bool? primary)
			=> _transport.SendAsync(_transport.Api.ListBankAccountsAsync(primary));

		/// <inheritdoc />
		public Task<SumUpApiResponse<DoingBusinessAs>> GetDoingBusinessAsAsync()
			=> _transport.SendAsync(_transport.Api.RetrieveDbaAsync());

		/// <inheritdoc />
		public Task<SumUpApiResponse<Settings>> GetSettingsAsync()
			=> _transport.SendAsync(_transport.Api.ListSettingsAsync());
	}
}
