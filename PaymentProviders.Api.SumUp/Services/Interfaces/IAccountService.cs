namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp account of the current user (<c>/me</c>).</summary>
	public interface IAccountService
	{
		/// <summary>
		/// Returns user account information.
		/// </summary>
		Task<SumUpApiResponse<MyAccount>> GetAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves personal profile data.
		/// </summary>
		Task<SumUpApiResponse<PersonalProfile>> GetPersonalProfileAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves merchant profile data.
		/// </summary>
		[Obsolete("The /v0.1/me/merchant-profile endpoint is replaced by /v1/merchants/{merchant_code}. Use client.Merchants.GetAsync instead.")]
		Task<SumUpApiResponse<MerchantProfile>> GetMerchantProfileAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves bank accounts of the merchant.
		/// </summary>
		/// <param name="primary">The true value will return only the primary bank account (the one used for settlements).</param>
		Task<SumUpApiResponse<BankAccount[]>> ListBankAccountsAsync(bool? primary, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves Doing Business As profile.
		/// </summary>
		Task<SumUpApiResponse<DoingBusinessAs>> GetDoingBusinessAsAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves merchant settings.
		/// </summary>
		Task<SumUpApiResponse<Settings>> GetSettingsAsync(CancellationToken cancellationToken = default);
	}
}
