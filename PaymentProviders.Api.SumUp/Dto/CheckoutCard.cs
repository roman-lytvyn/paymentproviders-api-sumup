namespace PaymentProviders.Api.SumUp.Dto
{
	using System.ComponentModel.DataAnnotations;
	using Newtonsoft.Json;

	/// <summary>
	/// __Required when payment type is `card`.__ Details of the payment card.
	/// </summary>
	public class CheckoutCard
	{
		/// <summary>
		/// Possible values: more or equal 3 characters and less or equal 4 characters
		/// Three or four-digit card verification value (security code) of the payment card.
		/// </summary>
		[Required]
		[JsonProperty("cvv")]
		public string Cvv { get; set; } = null!;

		/// <summary>
		/// Possible values: [01, 02, 03, 04, 05, 06, 07, 08, 09, 10, 11, 12]
		/// Month from the expiration time of the payment card. Accepted format is MM.
		/// </summary>
		[Required]
		[JsonProperty("expiry_month")]
		public string ExpiryMonth { get; set; } = null!;

		/// <summary>
		/// Possible values: more or equal 2 characters and less or equal 4 characters
		/// Year from the expiration time of the payment card. Accepted formats are YY and YYYY.
		/// </summary>
		[Required]
		[JsonProperty("expiry_year")]
		public string ExpiryYear { get; set; } = null!;
		
		/// <summary>
		/// Last 4 digits of the payment card number.
		/// Example: "3456"
		/// </summary>
		[Required]
		[JsonProperty("last_4_digits")]
		public string Last4Digits { get; set; } = null!;

		/// <summary>
		/// Name of the cardholder as it appears on the payment card.
		/// </summary>
		[Required]
		[JsonProperty("name")]
		public string Name { get; set; } = null!;

		/// <summary>
		/// Number of the payment card (without spaces).
		/// </summary>
		[Required]
		[JsonProperty("number")]
		public string Number { get; set; } = null!;
		
		/// <summary>
		/// Options: AMEX CUP DINERS DISCOVER ELO ELV HIPERCARD JCB MAESTRO MASTERCARD VISA VISA_ELECTRON VISA_VPAY UNKNOWN
		/// Issuing card network of the payment card.
		/// </summary>
		[Required]
		[JsonProperty("type")]
		public string Type { get; set; } = null!;
		
		/// <summary>
		/// Possible values: &gt;= 5 characters and &lt;= 5 characters
		/// Required five-digit ZIP code. Applicable only to merchant users in the USA.
		/// </summary>
		[JsonProperty("zip_code")]
		public string? ZipCode { get; set; }
	}
}