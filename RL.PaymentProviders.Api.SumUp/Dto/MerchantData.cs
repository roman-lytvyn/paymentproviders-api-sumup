namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class MerchantData
	{
		[JsonProperty("locale")]
		public string? Locale { get; set; }

		[JsonProperty("merchant_profile")]
		public MerchantProfile? MerchantProfile { get; set; }
	}
}