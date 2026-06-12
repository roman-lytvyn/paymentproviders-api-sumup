namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{Type} {Last4Digits}")]
	public class Card
	{
		/// <summary>
		/// Last 4 digits of the payment card number.
		/// </summary>
		[JsonProperty("last_4_digits")]
		public string? Last4Digits { get; set; }

		/// <summary>
		/// Issuing card network of the payment card.
		/// Possible values: [AMEX, CUP, DINERS, DISCOVER, ELO, ELV, HIPERCARD, JCB, MAESTRO, MASTERCARD, VISA, VISA_ELECTRON, VISA_VPAY, UNKNOWN]
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }
		
		[JsonProperty("cardholder_name")]
		public string? CardholderName { get; set; }

		[JsonProperty("expiry_month")]
		public string? ExpiryMonth { get; set; }

		[JsonProperty("expiry_year")]
		public string? ExpiryYear { get; set; }

		[JsonProperty("token")]
		public string? Token { get; set; }
	}
}