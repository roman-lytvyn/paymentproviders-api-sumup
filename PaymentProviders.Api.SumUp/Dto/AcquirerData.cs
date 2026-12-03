namespace PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	/// <summary>
	/// Acquirer-specific metadata related to the card authorization.
	/// </summary>
	public class AcquirerData
	{
		/// <summary>
		/// Authorization code returned by the acquirer.
		/// </summary>
		[JsonProperty("authorization_code")]
		public string? AuthorizationCode { get; set; }

		/// <summary>
		/// Local timestamp of the card authorization.
		/// </summary>
		[JsonProperty("local_time")]
		public string? LocalTime { get; set; }

		/// <summary>
		/// Return code reported by the acquirer.
		/// </summary>
		[JsonProperty("return_code")]
		public string? ReturnCode { get; set; }

		/// <summary>
		/// Identifier of the terminal used for the authorization.
		/// </summary>
		[JsonProperty("tid")]
		public string? Tid { get; set; }
	}
}