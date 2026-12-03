namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// A merchant as returned by <c>GET /v1/merchants/{merchant_code}</c>.
/// </summary>
public class MerchantDetails
{
	/// <summary>SumUp merchant code. Example: MH4H92C7</summary>
	[JsonProperty("merchant_code")]
	public string? MerchantCode { get; set; }

	/// <summary>The organization the merchant belongs to.</summary>
	[JsonProperty("organization_id")]
	public string? OrganizationId { get; set; }

	/// <summary>Business type of the merchant.</summary>
	[JsonProperty("business_type")]
	public string? BusinessType { get; set; }

	/// <summary>Company information.</summary>
	[JsonProperty("company")]
	public MerchantCompany? Company { get; set; }

	/// <summary>Two-letter ISO country code of the merchant.</summary>
	[JsonProperty("country")]
	public string? Country { get; set; }

	/// <summary>Customer-facing business profile.</summary>
	[JsonProperty("business_profile")]
	public MerchantBusinessProfile? BusinessProfile { get; set; }

	/// <summary>URL of the merchant avatar.</summary>
	[JsonProperty("avatar")]
	public string? Avatar { get; set; }

	/// <summary>Merchant alias.</summary>
	[JsonProperty("alias")]
	public string? Alias { get; set; }

	/// <summary>Default currency (ISO 4217).</summary>
	[JsonProperty("default_currency")]
	public string? DefaultCurrency { get; set; }

	/// <summary>Default locale. Example: en-GB</summary>
	[JsonProperty("default_locale")]
	public string? DefaultLocale { get; set; }

	/// <summary>True for sandbox merchants.</summary>
	[JsonProperty("sandbox")]
	public bool? Sandbox { get; set; }

	/// <summary>Free-form metadata.</summary>
	[JsonProperty("meta")]
	public Dictionary<string, string>? Meta { get; set; }

	/// <summary>Classic (legacy) merchant data.</summary>
	[JsonProperty("classic")]
	public MerchantClassic? Classic { get; set; }

	/// <summary>Version of the merchant resource.</summary>
	[JsonProperty("version")]
	public string? Version { get; set; }

	/// <summary>Change status of the merchant resource.</summary>
	[JsonProperty("change_status")]
	public string? ChangeStatus { get; set; }

	/// <summary>Creation time.</summary>
	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	/// <summary>Last update time.</summary>
	[JsonProperty("updated_at")]
	public DateTime? UpdatedAt { get; set; }
}

/// <summary>Legacy identifiers of a merchant.</summary>
public class MerchantClassic
{
	/// <summary>Legacy merchant ID.</summary>
	[JsonProperty("id")]
	public long? Id { get; set; }
}

/// <summary>Company information of a merchant.</summary>
public class MerchantCompany
{
	/// <summary>Company name.</summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>Merchant category code.</summary>
	[JsonProperty("merchant_category_code")]
	public string? MerchantCategoryCode { get; set; }

	/// <summary>Legal type of the company.</summary>
	[JsonProperty("legal_type")]
	public string? LegalType { get; set; }

	/// <summary>Registered address.</summary>
	[JsonProperty("address")]
	public MerchantAddress? Address { get; set; }

	/// <summary>Trading address.</summary>
	[JsonProperty("trading_address")]
	public MerchantAddress? TradingAddress { get; set; }

	/// <summary>Registration identifiers such as a VAT number.</summary>
	[JsonProperty("identifiers")]
	public List<Identifier>? Identifiers { get; set; }

	/// <summary>Contact phone number.</summary>
	[JsonProperty("phone_number")]
	public string? PhoneNumber { get; set; }

	/// <summary>Company website.</summary>
	[JsonProperty("website")]
	public string? Website { get; set; }

	/// <summary>Additional attributes.</summary>
	[JsonProperty("attributes")]
	public Dictionary<string, string>? Attributes { get; set; }
}

/// <summary>A reference/value pair identifying a company or person (for example a tax number).</summary>
public class Identifier
{
	/// <summary>Identifier kind.</summary>
	[JsonProperty("ref")]
	public string? Ref { get; set; }

	/// <summary>Identifier value.</summary>
	[JsonProperty("value")]
	public string? Value { get; set; }
}

/// <summary>Postal address used by the merchant, persons and the business profile.</summary>
public class MerchantAddress
{
	/// <summary>Street address lines.</summary>
	[JsonProperty("street_address")]
	public List<string>? StreetAddress { get; set; }

	/// <summary>Postal code.</summary>
	[JsonProperty("post_code")]
	public string? PostCode { get; set; }

	/// <summary>Two-letter ISO country code.</summary>
	[JsonProperty("country")]
	public string? Country { get; set; }

	[JsonProperty("city")]
	public string? City { get; set; }

	[JsonProperty("province")]
	public string? Province { get; set; }

	[JsonProperty("region")]
	public string? Region { get; set; }

	[JsonProperty("county")]
	public string? County { get; set; }

	[JsonProperty("autonomous_community")]
	public string? AutonomousCommunity { get; set; }

	[JsonProperty("post_town")]
	public string? PostTown { get; set; }

	[JsonProperty("state")]
	public string? State { get; set; }

	[JsonProperty("neighborhood")]
	public string? Neighborhood { get; set; }

	[JsonProperty("commune")]
	public string? Commune { get; set; }

	[JsonProperty("department")]
	public string? Department { get; set; }

	[JsonProperty("municipality")]
	public string? Municipality { get; set; }

	[JsonProperty("district")]
	public string? District { get; set; }

	[JsonProperty("zip_code")]
	public string? ZipCode { get; set; }

	[JsonProperty("eircode")]
	public string? Eircode { get; set; }
}

/// <summary>Customer-facing business profile of a merchant.</summary>
public class MerchantBusinessProfile
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>Descriptor shown on customer card statements.</summary>
	[JsonProperty("dynamic_descriptor")]
	public string? DynamicDescriptor { get; set; }

	[JsonProperty("website")]
	public string? Website { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("phone_number")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("address")]
	public MerchantAddress? Address { get; set; }

	[JsonProperty("branding")]
	public MerchantBranding? Branding { get; set; }
}

/// <summary>Branding used on receipts and hosted pages.</summary>
public class MerchantBranding
{
	[JsonProperty("footer_text")]
	public string? FooterText { get; set; }

	[JsonProperty("icon")]
	public string? Icon { get; set; }

	[JsonProperty("logo")]
	public string? Logo { get; set; }

	[JsonProperty("hero")]
	public string? Hero { get; set; }

	[JsonProperty("primary_color")]
	public string? PrimaryColor { get; set; }

	[JsonProperty("primary_color_fg")]
	public string? PrimaryColorFg { get; set; }

	[JsonProperty("secondary_color")]
	public string? SecondaryColor { get; set; }

	[JsonProperty("secondary_color_fg")]
	public string? SecondaryColorFg { get; set; }

	[JsonProperty("background_color")]
	public string? BackgroundColor { get; set; }
}