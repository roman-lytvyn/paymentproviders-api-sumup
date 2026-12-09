namespace PaymentProviders.Api.SumUp.Dto
{
	using System.Collections.Generic;
	using Newtonsoft.Json;

	public class MerchantProfile
	{
		/// <summary>
		/// Details of the registered address.
		/// </summary>
		[JsonProperty("address")]
		public Address? Address { get; set; }

		[JsonProperty("bank_accounts")]
		public List<BankAccount>? BankAccounts { get; set; }

		/// <summary>
		/// Account's business address information
		/// </summary>
		[JsonProperty("business_owners")]
		public List<BusinessOwner>? BusinessOwners { get; set; }

		/// <summary>
		/// Company name
		/// </summary>
		[JsonProperty("company_name")]
		public string? CompanyName { get; set; }

		/// <summary>
		/// Company registration number
		/// </summary>
		[JsonProperty("company_registration_number")]
		public string? CompanyRegistrationNumber { get; set; }

		/// <summary>
		/// Merchant country isocode (for internal usage only)
		/// </summary>
		/// <seealso cref="SumUpCountries"/>
		[JsonProperty("country")]
		public string? Country { get; set; }

		/// <summary>
		/// Doing Business As information
		/// </summary>
		[JsonProperty("doing_business_as")]
		public DoingBusinessAs? DoingBusinessAs { get; set; }

		/// <summary>
		/// True if the merchant is extdev
		/// </summary>
		[JsonProperty("extdev")]
		public bool Extdev { get; set; }

		/// <summary>
		/// Id of the legal type of the merchant profile
		/// </summary>
		[JsonProperty("legal_type")]
		public LegalType? LegalType { get; set; }

		/// <summary>
		/// Merchant locale (for internal usage only)
		/// </summary>
		[JsonProperty("locale")]
		public string? Locale { get; set; }

		/// <summary>
		/// Merchant category code
		/// </summary>
		[JsonProperty("merchant_category_code")]
		public string? MerchantCategoryCode { get; set; }

		/// <summary>
		/// Unique identifying code of the merchant profile
		/// </summary>
		[JsonProperty("merchant_code")]
		public string? MerchantCode { get; set; }

		/// <summary>
		/// Mobile phone number
		/// </summary>
		[JsonProperty("mobile_phone")]
		public string? MobilePhone { get; set; }

		/// <summary>
		/// Nature and purpose of the business
		/// </summary>
		[JsonProperty("nature_and_purpose")]
		public string? NatureAndPurpose { get; set; }

		/// <summary>
		/// True if the payout zone of this merchant is migrated
		/// </summary>
		[JsonProperty("payout_zone_migrated")]
		public bool PayoutZoneMigrated { get; set; }

		/// <summary>
		/// Permanent certificate access code (Portugal)
		/// </summary>
		[JsonProperty("permanent_certificate_access_code")]
		public string? PermanentCertificateAccessCode { get; set; }

		/// <summary>
		/// Merchant settings (like \"payout_type\", \"payout_period\")
		/// </summary>
		[JsonProperty("settings")]
		public Settings? Settings { get; set; }

		/// <summary>
		/// Vat ID
		/// </summary>
		[JsonProperty("vat_id")]
		public string? VatId { get; set; }

		/// <summary>
		/// Merchant VAT rates
		/// </summary>
		[JsonProperty("vat_rates")]
		public VatRates? VatRates { get; set; }

		/// <summary>
		/// Website
		/// </summary>
		[JsonProperty("website")]
		public string? Website { get; set; }

		[JsonProperty("business_name")]
		public string? BusinessName { get; set; }

		[JsonProperty("email")]
		public string? Email { get; set; }
	}
}