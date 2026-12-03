namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpApiKeysApi
	{
		/// <summary>
		/// Returns paginated list of API keys.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="offset"></param>
		/// <param name="limit"></param>
		[Get("/v0.1/merchants/{merchantCode}/api-keys")]
		Task<IApiResponse<ApiKeys>> ListApiKeysAsync([Required] string merchantCode, int offset, int limit, CancellationToken cancellationToken = default);

		/// <summary>
		/// Creates a new API key for the user.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="apiKey"></param>
		[Post("/v0.1/merchants/{merchantCode}/api-keys")]
		Task<IApiResponse<ApiKey>> CreateApiKeysAsync([Required]string merchantCode, ApiKeyToCreate apiKey, CancellationToken cancellationToken = default);

		/// <summary>
		/// Gets an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/api-keys/{keyId}")]
		Task<IApiResponse<ApiKey>> RetrieveApiKeysAsync([Required] string merchantCode, [Required] string keyId, CancellationToken cancellationToken = default);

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
		[Put("/v0.1/merchants/{merchantCode}/api-keys/{keyId}")]
		Task<IApiResponse> UpdateApiKeysAsync([Required]string merchantCode, [Required] string keyId, ApiKey apiKey, CancellationToken cancellationToken = default);

		/// <summary>
		/// Revokes an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		[Delete("/v0.1/merchants/{merchantCode}/api-keys/{keyId}")]
		Task<IApiResponse> RevokeApiKeysAsync([Required] string merchantCode, [Required] string keyId, CancellationToken cancellationToken = default);
	}
}
