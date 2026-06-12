namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class Account
	{
		/// <summary>
		/// Options: normal operator
		/// The role of the user.
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }

		/// <summary>
		/// Username of the user profile.
		/// </summary>
		[JsonProperty("username")]
		public string? Username { get; set; }
	}
}