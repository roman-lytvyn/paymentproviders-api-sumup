namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpAccountApi
	{
		/// <summary>
		/// Retrieve a profile
		/// </summary>
		[Get("/v0.1/me")]
		Task<IApiResponse<MyAccount>> RetrieveAccountAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieve a personal profile.
		/// </summary>
		[Get("/v0.1/me/personal-profile")]
		Task<IApiResponse<PersonalProfile>> RetrievePersonalProfileAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieve a merchant profile
		/// </summary>
		[Get("/v0.1/me/merchant-profile")]
		Task<IApiResponse<MerchantProfile>> RetrieveMerchantProfileAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves bank accounts of the merchant.
		/// </summary>
		/// <param name="primary">The true value will return only the primary bank account (the one used for settlements).</param>
		[Get("/v0.1/me/merchant-profile/bank-accounts")]
		Task<IApiResponse<BankAccount[]>> ListBankAccountsAsync([Query]bool? primary, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves Doing Business As profile.
		/// </summary>
		[Get("/v0.1/me/merchant-profile/doing-business-as")]
		Task<IApiResponse<DoingBusinessAs>> RetrieveDbaAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves merchant settings.
		/// </summary>
		[Get("/v0.1/me/merchant-profile/settings")]
		Task<IApiResponse<Settings>> ListSettingsAsync(CancellationToken cancellationToken = default);
	}
}
