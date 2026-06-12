namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class TimeoffsetDetails
	{
		/// <summary>
		/// Daylight Saving Time
		/// </summary>
		[JsonProperty("dst")]
		public bool Dst { get; set; }

		/// <summary>
		/// UTC offset
		/// </summary>
		[JsonProperty("offset")]
		public int Offset { get; set; }

		/// <summary>
		/// Postal code
		/// </summary>
		[JsonProperty("post_code")]
		public string? PostCode { get; set; }
	}
}