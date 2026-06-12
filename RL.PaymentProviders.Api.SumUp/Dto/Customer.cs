namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class Customer
	{
		/// <summary>
		/// Unique ID of the customer.
		/// </summary>
		[JsonProperty("customer_id")]
		public string CustomerId { get; set; }  = null!;

		/// <summary>
		/// Personal details for the customer.
		/// </summary>
		[JsonProperty("personal_details")]
		public PersonalDetails? PersonalDetails { get; set; }
	}
}