namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class VatRates
	{
		/// <summary>
		/// Country ISO code
		/// </summary>
		[JsonProperty("country")]
		public string? Country { get; set; }

		/// <summary>
		/// Description
		/// </summary>
		[JsonProperty("description")]
		public string? Description { get; set; }

		/// <summary>
		/// Internal ID
		/// </summary>
		[JsonProperty("id")]
		public int Id { get; set; }

		/// <summary>
		/// Ordering
		/// </summary>
		[JsonProperty("ordering")]
		public int Ordering { get; set; }

		/// <summary>
		/// Rate
		/// </summary>
		[JsonProperty("rate")]
		public int Rate { get; set; }
	}
}