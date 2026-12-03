namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp authorization and access tokens.</summary>
	public interface IAuthorizationService
	{
		/// <summary>
		/// Builds the address of the SumUp page where a user allows your application to act for them. Send the user's
		/// browser there; SumUp then redirects it to <paramref name="redirectUri"/> with a <c>code</c> and the same
		/// <c>state</c>. No request is sent.
		/// </summary>
		/// <param name="clientId">Client ID of your application.</param>
		/// <param name="redirectUri">Redirect address registered for your application.</param>
		/// <param name="scope">Permissions you ask for, separated by spaces.</param>
		/// <param name="state">Random value you check on the way back, against request forgery.</param>
		/// <param name="codeChallenge">PKCE challenge: the base64url-encoded SHA-256 of your code verifier.</param>
		string BuildAuthorizationUrl([Required] string clientId, [Required] string redirectUri, [Required] string scope,
			[Required] string state, string? codeChallenge = null);

		/// <summary>
		/// Exchanges an authorization code or a refresh token for an access token.
		/// </summary>
		/// <param name="clientId">Client ID of your application.</param>
		/// <param name="clientSecret">Client secret of your application.</param>
		/// <param name="grantType">Options: authorization_code refresh_token client_credentials</param>
		/// <param name="code">Code received on the redirect address, for <c>authorization_code</c>.</param>
		/// <param name="refreshToken">Refresh token, for <c>refresh_token</c>.</param>
		/// <param name="redirectUri">The redirect address the code was sent to.</param>
		/// <param name="codeVerifier">PKCE code verifier matching the challenge of the authorization address.</param>
		Task<SumUpApiResponse<Token>> CreateTokenAsync([Required] string clientId, [Required] string clientSecret,
			[Required] string grantType, string? code = null, string? refreshToken = null, string? redirectUri = null,
			string? codeVerifier = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Creates a short-lived merchant token for the given actions.
		/// </summary>
		Task<SumUpApiResponse<Token>> CreateMerchantTokenAsync([Required] string merchantCode, MerchantTokenRequest request, CancellationToken cancellationToken = default);
	}
}
