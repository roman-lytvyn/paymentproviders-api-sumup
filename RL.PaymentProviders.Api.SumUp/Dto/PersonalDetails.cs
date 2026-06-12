namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System;
	using System.Diagnostics;
	using Newtonsoft.Json;
	using Newtonsoft.Json.Converters;

	[DebuggerDisplay("{FirstName} {LastName}")]
	public class PersonalDetails
	{
		/// <summary>
		/// Account's personal address information.
		/// </summary>
		[JsonProperty("address")]
		public CustomerAddress? Address { get; set; }

		/// <summary>
		/// Date of birth of the customer.
		/// </summary>
		[JsonProperty("birthdate")]
		public string? Birthdate { get; set; }

		/// <summary>
		/// Email address of the customer.
		/// </summary>
		[JsonProperty("email")]
		public string? Email { get; set; }

		/// <summary>
		/// First name of the customer.
		/// </summary>
		[JsonProperty("first_name")]
		public string? FirstName { get; set; }

		/// <summary>
		/// Last name of the customer.
		/// </summary>
		[JsonProperty("last_name")]
		public string? LastName { get; set; }

		/// <summary>
		/// Phone number of the customer.
		/// </summary>
		[JsonProperty("phone")]
		public string? Phone { get; set; }
	}
}