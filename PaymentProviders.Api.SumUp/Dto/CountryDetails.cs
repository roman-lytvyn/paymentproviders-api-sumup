namespace PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{EnName}")]
	public class CountryDetails
	{
		/// <summary>
		/// Currency ISO 4217 code
		/// </summary>
		/// <seealso cref="SumUpCurrencies"/>
		[JsonProperty("currency")]
		public string? Currency { get; set; }

		/// <summary>
		/// Country EN name
		/// </summary>
		[JsonProperty("en_name")]
		public string? EnName { get; set; }

		/// <summary>
		/// Country ISO code
		/// </summary>
		[JsonProperty("iso_code")]
		public string? IsoCode { get; set; }

		/// <summary>
		/// Country native name
		/// </summary>
		[JsonProperty("native_name")]
		public string? NativeName { get; set; }
	}
}