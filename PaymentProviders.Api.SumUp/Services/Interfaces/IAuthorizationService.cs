namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp authorization and access tokens.</summary>
	public interface IAuthorizationService
	{
		/// <summary>
		/// Authorize the user and obtain an authorization code.
		/// This method initiates the user authorization process.
		/// </summary>
		/// <param name="clientId">The client ID of your application.</param>
		/// <param name="redirectUri">The redirect URI where the user will be sent after authorization.</param>
		/// <param name="scope">The scope of permissions that you request from the user.</param>
		/// <param name="state">An optional parameter to protect against CSRF attacks.</param>
		/// <returns>The URL to redirect the user to for authorization.</returns>
		Task<SumUpApiResponse<string>> AuthorizeAsync(string clientId, string redirectUri, string scope,
			string state = null);

		/// <summary>
		/// Generate a token or a refresh token
		/// </summary>
		/// <param name="clientId">
		/// The client ID of your application that was generated when you registered it.
		/// Example: "fOcmczrYtYMJ7Li5GjMLLcUeC9dN"
		/// </param>
		/// <param name="clientSecret">
		/// The client secret of your application that was generated when you registered it.
		/// Example: "717bd571b54297494cd7a79b491e8f2c1da6189c4cc2d3481380e8366eef539c"
		/// </param>
		/// <param name="grantType">
		/// The authorization code that you received from requesting an authorization code.
		/// Example: "be366ce9fccd0c337d1da29b31d06dd1135ab95401562883"
		/// </param>
		/// <param name="code">
		/// Options:
		/// authorization_code refresh_token
		/// The grant type used for obtaining an access token.
		/// Example: "refresh_token"
		/// </param>
		/// <param name="refreshToken">
		/// A required parameter when generating a refresh token.
		/// Example: "d180031bfe9bac36c336e5746637810272546865e9c9586012f462a56f3fe9af"
		/// </param>
		Task<SumUpApiResponse<Token>> CreateTokenAsync([Required] string clientId, [Required] string clientSecret,
			[Required] string grantType, string code = null, string refreshToken = null);

		/// <summary>
		/// Creates a short-lived merchant token for the given actions.
		/// </summary>
		Task<SumUpApiResponse<Token>> CreateMerchantTokenAsync([Required] string merchantCode, MerchantTokenRequest request);
	}
}
