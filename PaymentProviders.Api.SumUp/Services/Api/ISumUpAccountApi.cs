namespace PaymentProviders.Api.SumUp
{
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpAccountApi
	{
		/// <summary>
		/// Retrieve a profile
		/// </summary>
		[Get("/v0.1/me")]
		Task<IApiResponse<MyAccount>> RetrieveAccountAsync();

		/// <summary>
		/// Retrieve a personal profile.
		/// </summary>
		[Get("/v0.1/me/personal-profile")]
		Task<IApiResponse<PersonalProfile>> RetrievePersonalProfileAsync();

		/// <summary>
		/// Retrieve a merchant profile
		/// </summary>
		[Get("/v0.1/me/merchant-profile")]
		Task<IApiResponse<MerchantProfile>> RetrieveMerchantProfileAsync();

		/// <summary>
		/// Retrieves bank accounts of the merchant.
		/// </summary>
		/// <param name="primary">The true value will return only the primary bank account (the one used for settlements).</param>
		[Get("/v0.1/me/merchant-profile/bank-accounts")]
		Task<IApiResponse<BankAccount[]>> ListBankAccountsAsync([Query]bool? primary);

		/// <summary>
		/// Retrieves Doing Business As profile.
		/// </summary>
		[Get("/v0.1/me/merchant-profile/doing-business-as")]
		Task<IApiResponse<DoingBusinessAs>> RetrieveDbaAsync();

		/// <summary>
		/// Retrieves merchant settings.
		/// </summary>
		[Get("/v0.1/me/merchant-profile/settings")]
		Task<IApiResponse<Settings>> ListSettingsAsync();
	}
}
