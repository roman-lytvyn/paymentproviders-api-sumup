namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Collections.Generic;
	using System.Linq;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class AuthorizationService : IAuthorizationService
	{
		private readonly SumUpTransport _transport;

		internal AuthorizationService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public string BuildAuthorizationUrl(string clientId, string redirectUri, string scope, string state, string? codeChallenge = null)
		{
			var query = new List<(string Name, string Value)>
			{
				("response_type", "code"),
				("client_id", clientId),
				("redirect_uri", redirectUri),
				("scope", scope),
				("state", state)
			};
			if (codeChallenge != null)
			{
				query.Add(("code_challenge", codeChallenge));
				query.Add(("code_challenge_method", "S256"));
			}

			return _transport.BaseAddress.AbsoluteUri.TrimEnd('/') + "/authorize?" +
				string.Join("&", query.Select(p => $"{p.Name}={Uri.EscapeDataString(p.Value)}"));
		}

		/// <inheritdoc />
		public Task<SumUpApiResponse<Token>> CreateTokenAsync(string clientId, string clientSecret,
			string grantType, string? code = null, string? refreshToken = null, string? redirectUri = null,
			string? codeVerifier = null, CancellationToken cancellationToken = default)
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
			if (redirectUri != null)
				form["redirect_uri"] = redirectUri;
			if (codeVerifier != null)
				form["code_verifier"] = codeVerifier;
			return _transport.SendAsync(_transport.Api.CreateTokenAsync(form, cancellationToken));
		}

		/// <inheritdoc />
		public Task<SumUpApiResponse<Token>> CreateMerchantTokenAsync(string merchantCode, MerchantTokenRequest request, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateMerchantTokenAsync(merchantCode, request, cancellationToken));
	}
}
