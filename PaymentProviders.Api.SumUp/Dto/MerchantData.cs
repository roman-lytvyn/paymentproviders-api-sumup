namespace PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	/// <summary>
	/// Merchant details displayed on a transaction receipt.
	/// </summary>
	public class MerchantData
	{
		/// <summary>
		/// Locale used for rendering localized receipt fields.
		/// </summary>
		[JsonProperty("locale")]
		public string? Locale { get; set; }

		/// <summary>
		/// Merchant profile details displayed on the receipt.
		/// </summary>
		[JsonProperty("merchant_profile")]
		public MerchantProfile? MerchantProfile { get; set; }
	}
}