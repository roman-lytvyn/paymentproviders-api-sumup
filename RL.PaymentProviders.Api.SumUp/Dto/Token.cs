namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>
/// Response model for the token request containing access and refresh tokens, their expiration, and the token type.
/// </summary>
public class Token
{
	/// <summary>
	/// The access token that is used for API requests.
	/// Example: "ec410d10ad7f06d3c2598473c9cd61189abcc016900a9938068542bcf9754073"
	/// </summary>
	[JsonProperty("access_token")]
	public string? AccessToken { get; set; }

	/// <summary>
	/// The refresh token, which can be used to generate a new access token when the original one expires.
	/// Example: "d180031bfe9bac36c336e5746637810272546865e9c9586012f462a56f3fe9af"
	/// </summary>
	[JsonProperty("refresh_token")]
	public string? RefreshToken { get; set; }

	/// <summary>
	/// The validity period of the access token in seconds.
	/// Example: 3600
	/// </summary>
	[JsonProperty("expires_in")]
	public int ExpiresIn { get; set; }

	/// <summary>
	/// The scope of access granted by the access token, describing the permissions.
	/// Example: "payments user.app-settings transactions.history user.profile_readonly"
	/// </summary>
	[JsonProperty("scope")]
	public string? Scope { get; set; }

	/// <summary>
	/// The type of token returned (always "Bearer").
	/// Example: "Bearer"
	/// </summary>
	[JsonProperty("token_type")]
	public string? TokenType { get; set; }
}
