namespace PaymentProviders.Api.SumUp.Dto
{
	using System.ComponentModel.DataAnnotations;
	using Newtonsoft.Json;
	using Newtonsoft.Json.Linq;

	public class CheckoutToProcess
	{
		/// <summary>
		/// Required when payment type is card. Details of the payment card.
		/// </summary>
		[JsonProperty("card")]
		public CheckoutCard? Card { get; set; }

		/// <summary>
		/// Required when token is provided. Unique ID of the customer.
		/// </summary>
		[JsonProperty("customer_id")]
		public string? CustomerId { get; set; }

		/// <summary>
		/// Possible values: more or equal 1 and less or equal 12
		/// Number of installments for deferred payments. Available only to merchant users in Brazil.
		/// </summary>
		[JsonProperty("installments")]
		public byte? Installments { get; set; }

		/// <summary>
		/// Mandate is passed when a card is to be tokenised
		/// </summary>
		[Required]
		[JsonProperty("mandate")]
		public CheckoutMandate? Mandate { get; set; }

		/// <summary>
		/// Possible values: [card, boleto, ideal, blik, bancontact, google_pay, apple_pay]
		/// </summary>
		[JsonProperty("payment_type")]
		public string? PaymentType { get; set; }

		/// <summary>
		/// Required when using a tokenized card to process a checkout. Unique token identifying the saved payment card for a customer.
		/// </summary>
		[JsonProperty("token")]
		public string? Token { get; set; }

		/// <summary>
		/// Payment token received from Apple Pay, sent as it is.
		/// </summary>
		[JsonProperty("apple_pay")]
		public JObject? ApplePay { get; set; }

		/// <summary>
		/// <c>PaymentData</c> object received from Google Pay, sent as it is.
		/// </summary>
		[JsonProperty("google_pay")]
		public JObject? GooglePay { get; set; }

		/// <summary>
		/// Details of the payer, required by some payment methods.
		/// </summary>
		[JsonProperty("personal_details")]
		public PersonalDetails? PersonalDetails { get; set; }
	}
}