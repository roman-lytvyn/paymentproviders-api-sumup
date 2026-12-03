namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp merchants and their persons.</summary>
	public interface IMerchantsService
	{
		/// <summary>
		/// Retrieves a merchant (v1).
		/// </summary>
		Task<SumUpApiResponse<MerchantDetails>> GetAsync([Required] string merchantCode, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists persons associated with a merchant.
		/// </summary>
		Task<SumUpApiResponse<MerchantPersons>> ListPersonsAsync([Required] string merchantCode, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves a person associated with a merchant.
		/// </summary>
		Task<SumUpApiResponse<MerchantPerson>> GetPersonAsync([Required] string merchantCode, string personId, CancellationToken cancellationToken = default);
	}
}
