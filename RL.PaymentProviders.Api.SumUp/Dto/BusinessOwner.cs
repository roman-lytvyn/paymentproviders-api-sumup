namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{FirstName} {LastName}")]
	public class BusinessOwner
	{
		/// <summary>
		/// Date of birth
		/// </summary>
		[JsonProperty("date_of_birth")]
		public string? DateOfBirth { get; set; }

		/// <summary>
		/// BO's first name
		/// </summary>
		[JsonProperty("first_name")]
		public string? FirstName { get; set; }

		/// <summary>
		/// BO's Landline
		/// </summary>
		[JsonProperty("landline")]
		public string? Landline { get; set; }

		/// <summary>
		/// BO's last name of the user
		/// </summary>
		[JsonProperty("last_name")]
		public string? LastName { get; set; }

		/// <summary>
		/// Mobile phone number
		/// </summary>
		[JsonProperty("mobile_phone")]
		public string? MobilePhone { get; set; }

		/// <summary>
		/// Ownership percentage
		/// </summary>
		[JsonProperty("ownership")]
		public int Ownership { get; set; }
	}
}