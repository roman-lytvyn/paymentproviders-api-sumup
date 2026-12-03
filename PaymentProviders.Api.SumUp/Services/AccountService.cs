namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class AccountService : IAccountService
	{
		private readonly SumUpTransport _transport;

		internal AccountService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<MyAccount>> GetAsync(CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrieveAccountAsync(cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<PersonalProfile>> GetPersonalProfileAsync(CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrievePersonalProfileAsync(cancellationToken));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/merchant-profile endpoint is replaced by /v1/merchants/{merchant_code}. Use client.Merchants.GetAsync instead.")]
		public Task<SumUpApiResponse<MerchantProfile>> GetMerchantProfileAsync(CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrieveMerchantProfileAsync(cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<BankAccount[]>> ListBankAccountsAsync(bool? primary, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListBankAccountsAsync(primary, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<DoingBusinessAs>> GetDoingBusinessAsAsync(CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrieveDbaAsync(cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Settings>> GetSettingsAsync(CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListSettingsAsync(cancellationToken));
	}
}
