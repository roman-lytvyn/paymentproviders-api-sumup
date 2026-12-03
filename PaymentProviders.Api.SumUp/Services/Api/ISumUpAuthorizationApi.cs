namespace PaymentProviders.Api.SumUp
{
	using System.Collections.Generic;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpAuthorizationApi
	{
		/// <summary>
		/// Exchanges an authorization code or a refresh token for an access token.
		/// </summary>
		[Post("/token")]
		Task<IApiResponse<Token>> CreateTokenAsync([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form, CancellationToken cancellationToken = default);

		/// <summary>
		/// Creates a short-lived merchant token for the given actions.
		/// </summary>
		[Post("/v0.1/merchants/{merchantCode}/tokens")]
		Task<IApiResponse<Token>> CreateMerchantTokenAsync(string merchantCode, MerchantTokenRequest request, CancellationToken cancellationToken = default);
	}
}
