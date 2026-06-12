namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{BusinessName}")]
	public class DoingBusinessAs
	{
		[JsonProperty("address")]
		public Address? Address { get; set; }

		/// <summary>
		/// Doing business as name
		/// </summary>
		[JsonProperty("business_name")]
		public string? BusinessName { get; set; }

		/// <summary>
		/// Doing business as company registration number
		/// </summary>
		[JsonProperty("company_registration_number")]
		public string? CompanyRegistrationNumber { get; set; }

		/// <summary>
		/// Doing business as email
		/// </summary>
		[JsonProperty("email")]
		public string? Email { get; set; }

		/// <summary>
		/// Doing business as vat id
		/// </summary>
		[JsonProperty("vat_id")]
		public string? VatId { get; set; }

		/// <summary>
		/// Doing business as website
		/// </summary>
		[JsonProperty("website")]
		public string? Website { get; set; }
	}
}