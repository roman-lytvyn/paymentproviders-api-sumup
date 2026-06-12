namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{Country} {City} {Line1} {PostalCode}")]
	public class CustomerAddress
	{
		/// <summary>
		/// City name from the address.
		/// </summary>
		[JsonProperty("city")]
		public string? City { get; set; }

		/// <summary>
		/// Two letter country code formatted according to ISO3166-1 alpha-2.
		/// </summary>
		[JsonProperty("country")]
		public string? Country { get; set; }

		/// <summary>
		/// First line of the address with details of the street name and number.
		/// </summary>
		[JsonProperty("line1")]
		public string? Line1 { get; set; }

		/// <summary>
		/// Second line of the address with details of the building, unit, apartment, and floor numbers.
		/// </summary>
		[JsonProperty("line2")]
		public string? Line2 { get; set; }

		/// <summary>
		/// Postal code from the address.
		/// </summary>
		[JsonProperty("postal_code")]
		public string? PostalCode { get; set; }

		/// <summary>
		/// State name or abbreviation from the address.
		/// </summary>
		[JsonProperty("state")]
		public string? State { get; set; }
	}
}