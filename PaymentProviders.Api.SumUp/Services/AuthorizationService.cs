namespace PaymentProviders.Api.SumUp
{
	using System.Collections.Generic;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class AuthorizationService : IAuthorizationService
	{
		private readonly SumUpTransport _transport;

		internal AuthorizationService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<string>> AuthorizeAsync(string clientId, string redirectUri, string scope, string state = null)
			=> _transport.SendAsync(_transport.Api.AuthorizeAsync(clientId, redirectUri, scope, state));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Token>> CreateTokenAsync(string clientId, string clientSecret,
			string grantType, string code = null, string refreshToken = null)
			=> _transport.SendAsync(_transport.Api.CreateTokenAsync(TokenForm(clientId, clientSecret, grantType, code, refreshToken)));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Token>> CreateMerchantTokenAsync(string merchantCode, MerchantTokenRequest request)
			=> _transport.SendAsync(_transport.Api.CreateMerchantTokenAsync(merchantCode, request));

		private static Dictionary<string, string> TokenForm(string clientId, string clientSecret, string grantType, string? code, string? refreshToken)
		{
			var form = new Dictionary<string, string>
			{
				["client_id"] = clientId,
				["client_secret"] = clientSecret,
				["grant_type"] = grantType
			};
			if (code != null)
				form["code"] = code;
			if (refreshToken != null)
				form["refresh_token"] = refreshToken;
			return form;
		}
	}
}
