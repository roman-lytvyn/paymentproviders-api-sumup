namespace PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	/// <summary>Credentials sent when a sub-account is created or updated.</summary>
	public class SubAccountCredentials
	{
		/// <summary>Username of the account; must be a valid email address.</summary>
		[JsonProperty("username")]
		public string? Username { get; set; }

		[JsonProperty("password")]
		public string? Password { get; set; }
	}
}
