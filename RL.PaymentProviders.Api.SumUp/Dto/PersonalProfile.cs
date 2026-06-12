namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class PersonalProfile
	{
		/// <summary>
		/// Details of the registered address.
		/// </summary>
		[JsonProperty("address")]
		public Address? Address { get; set; }

		[JsonProperty("complete")]
		public bool? Complete { get; set; }

		/// <summary>
		/// Date of birth
		/// </summary>
		[JsonProperty("date_of_birth")]
		public string? DateOfBirth { get; set; }

		/// <summary>
		/// First name of the user 
		/// </summary>
		[JsonProperty("first_name")]
		public string? FirstName { get; set; }

		/// <summary>
		/// Last name of the user
		/// </summary>
		[JsonProperty("last_name")]
		public string? LastName { get; set; }

		/// <summary>
		/// Mobile phone number
		/// </summary>
		[JsonProperty("mobile_phone")]
		public string? MobilePhone { get; set; }
	}
}