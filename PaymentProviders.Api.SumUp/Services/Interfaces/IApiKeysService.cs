namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp API keys.</summary>
	public interface IApiKeysService
	{
		/// <summary>
		/// Returns paginated list of API keys.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="offset"></param>
		/// <param name="limit"></param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse<ApiKeys>> ListAsync([Required]string merchantCode, int offset, int limit, CancellationToken cancellationToken = default);

		/// <summary>
		/// Creates a new API key for the user.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="apiKey"></param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse<ApiKey>> CreateAsync([Required]string merchantCode, ApiKeyToCreate apiKey, CancellationToken cancellationToken = default);

		/// <summary>
		/// Gets an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse<ApiKey>> GetAsync([Required]string merchantCode, [Required]string keyId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Updates an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		/// <param name="apiKey"></param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse> UpdateAsync([Required]string merchantCode, [Required]string keyId, ApiKey apiKey, CancellationToken cancellationToken = default);

		/// <summary>
		/// Revokes an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse> RevokeAsync([Required]string merchantCode, [Required]string keyId, CancellationToken cancellationToken = default);
	}
}
