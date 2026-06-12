namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{Country} {City} {AddressLine1} {PostCode}")]
	public class Address
	{
		/// <summary>
		/// Address line 1
		/// </summary>
		[JsonProperty("address_line1")]
		public string? AddressLine1 { get; set; }

		/// <summary>
		/// Address line 2
		/// </summary>
		[JsonProperty("address_line2")]
		public string? AddressLine2 { get; set; }

		/// <summary>
		/// City
		/// </summary>
		[JsonProperty("city")]
		public string? City { get; set; }

		/// <summary>
		/// undefined
		/// </summary>
		[JsonProperty("company")]
		public string? Company { get; set; }

		/// <summary>
		/// Country ISO 3166-1 code
		/// </summary>
		[JsonProperty("country")]
		public string? Country { get; set; }

		[JsonProperty("country_en_name")]
		public string? CountryEnName { get; set; }

		[JsonProperty("country_native_name")]
		public string? CountryNativeName { get; set; }

		/// <summary>
		/// Country Details
		/// </summary>
		[JsonProperty("country_details")]
		public CountryDetails? CountryDetails { get; set; }

		/// <summary>
		/// undefined
		/// </summary>
		[JsonProperty("first_name")]
		public string? FirstName { get; set; }

		/// <summary>
		/// Landline number
		/// </summary>
		[JsonProperty("landline")]
		public string? Landline { get; set; }

		/// <summary>
		/// undefined
		/// </summary>
		[JsonProperty("last_name")]
		public string? LastName { get; set; }

		/// <summary>
		/// Postal code
		/// </summary>
		[JsonProperty("post_code")]
		public string? PostCode { get; set; }

		/// <summary>
		/// Region code
		/// </summary>
		[JsonProperty("region_code")]
		public string? RegionCode { get; set; }

		/// <summary>
		/// Country region id
		/// </summary>
		[JsonProperty("region_id")]
		public long RegionId { get; set; }

		/// <summary>
		/// Region name
		/// </summary>
		[JsonProperty("region_name")]
		public string? RegionName { get; set; }

		/// <summary>
		/// undefined
		/// </summary>
		[JsonProperty("state_id")]
		public string? StateId { get; set; }

		/// <summary>
		/// TimeOffset Details
		/// </summary>
		[JsonProperty("timeoffset_details")]
		public TimeoffsetDetails? TimeOffsetDetails { get; set; }
	}
}