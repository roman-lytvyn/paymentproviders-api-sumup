namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{Type} {Status}")]
	public class Mandate
	{
		/// <summary>
		/// Merchant code which has the mandate
		/// </summary>
		[JsonProperty("merchant_code")]
		public string? MerchantCode { get; set; }

		/// <summary>
		/// Mandate status
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		/// <summary>
		/// Indicates the mandate type
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }
	}
}