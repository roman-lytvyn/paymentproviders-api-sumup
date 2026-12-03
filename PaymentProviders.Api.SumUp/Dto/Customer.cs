namespace PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	/// <summary>
	/// Saved payer details identified by the `customer_id` supplied by your integration. A customer can have saved payment instruments for subsequent payments.
	/// </summary>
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