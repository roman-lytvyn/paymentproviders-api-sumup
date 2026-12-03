namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpMerchantsApi
	{
		/// <summary>
		/// Retrieves a merchant (v1).
		/// </summary>
		[Get("/v1/merchants/{merchantCode}")]
		Task<IApiResponse<MerchantDetails>> GetMerchantAsync(string merchantCode, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists persons associated with a merchant.
		/// </summary>
		[Get("/v1/merchants/{merchantCode}/persons")]
		Task<IApiResponse<MerchantPersons>> ListMerchantPersonsAsync(string merchantCode, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves a person associated with a merchant.
		/// </summary>
		[Get("/v1/merchants/{merchantCode}/persons/{personId}")]
		Task<IApiResponse<MerchantPerson>> GetMerchantPersonAsync(string merchantCode, string personId, CancellationToken cancellationToken = default);
	}
}
