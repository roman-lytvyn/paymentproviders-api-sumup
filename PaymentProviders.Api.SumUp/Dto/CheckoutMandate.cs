namespace PaymentProviders.Api.SumUp.Dto
{
	using System.ComponentModel.DataAnnotations;
	using Newtonsoft.Json;

	/// <summary>
	/// Mandate details used when a checkout should create a reusable card token for future recurring or merchant-initiated payments.
	/// </summary>
	public class CheckoutMandate
	{
		/// <summary>
		/// Possible values: [recurrent]
		/// Indicates the mandate type
		/// </summary>
		[Required]
		[JsonProperty("type")]
		public string? Type { get; set; }

		/// <summary>
		/// Operating system and web client used by the end user
		/// </summary>
		[Required]
		[JsonProperty("user_agent")]
		public string? UserAgent { get; set; }

		/// <summary>
		/// IP address of the end user. Supports IPv4 and IPv6
		/// </summary>
		[JsonProperty("user_ip")]
		public string? UserIp { get; set; }
	}
}