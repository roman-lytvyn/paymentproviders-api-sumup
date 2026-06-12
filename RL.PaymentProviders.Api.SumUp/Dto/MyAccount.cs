namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Collections.Generic;
	using Newtonsoft.Json;

	public class MyAccount
	{
		/// <summary>
		/// Profile information.
		/// </summary>
		[JsonProperty("account")]
		public Account? Account { get; set; }

		/// <summary>
		/// Mobile app settings
		/// </summary>
		[JsonProperty("app_settings")]
		public AppSettings? AppSettings { get; set; }

		/// <summary>
		/// Merchant comes from payleven BR migration
		/// </summary>
		[JsonProperty("is_migrated_payleven_br")]
		public bool? IsMigratedPaylevenBr { get; set; }

		/// <summary>
		/// Account's merchant profile
		/// </summary>
		[JsonProperty("merchant_profile")]
		public MerchantProfile? MerchantProfile { get; set; }

		[JsonProperty("operators")]
		public List<Operator>? Operators { get; set; }

		[JsonProperty("permissions")]
		public Permissions? Permissions { get; set; }

		[JsonProperty("personal_profile")]
		public PersonalProfile? PersonalProfile { get; set; }
	}
}