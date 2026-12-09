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
	/// <seealso cref="SumUpCountries"/>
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
	/// <seealso cref="SumUpCurrencies"/>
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
	/// <seealso cref="SumUpCountries"/>
	[JsonProperty("country")]
	public string? Country { get; set; }

	/// <summary>
	/// The city of the address.
	/// </summary>
	[JsonProperty("city")]
	public string? City { get; set; }

	/// <summary>
	/// The province where the address is located. This may not be relevant in some countries.
	/// </summary>
	[JsonProperty("province")]
	public string? Province { get; set; }

	/// <summary>
	/// The region where the address is located. This may not be relevant in some countries.
	/// </summary>
	[JsonProperty("region")]
	public string? Region { get; set; }

	/// <summary>
	/// A county is a geographic region of a country used for administrative or other purposes in some nations. Used in countries such as Ireland, Romania, etc.
	/// </summary>
	[JsonProperty("county")]
	public string? County { get; set; }

	/// <summary>
	/// In Spain, an autonomous community is the first sub-national level of political and administrative division.
	/// </summary>
	[JsonProperty("autonomous_community")]
	public string? AutonomousCommunity { get; set; }

	/// <summary>
	/// A post town is a required part of all postal addresses in the United Kingdom and Ireland, and a basic unit of the postal delivery system.
	/// </summary>
	[JsonProperty("post_town")]
	public string? PostTown { get; set; }

	/// <summary>
	/// Most often, a country has a single state, with various administrative divisions. The term "state" is sometimes used to refer to the federated polities that make up the federation. Used in countries such as the United States and Brazil.
	/// </summary>
	[JsonProperty("state")]
	public string? State { get; set; }

	/// <summary>
	/// Locality level of the address. Used in countries such as Brazil or Chile.
	/// </summary>
	[JsonProperty("neighborhood")]
	public string? Neighborhood { get; set; }

	/// <summary>
	/// In many countries, terms cognate with "commune" are used, referring to the community living in the area and the common interest. Used in countries such as Chile.
	/// </summary>
	[JsonProperty("commune")]
	public string? Commune { get; set; }

	/// <summary>
	/// A department (French: département, Spanish: departamento) is an administrative or political division in several countries. Used in countries such as Colombia.
	/// </summary>
	[JsonProperty("department")]
	public string? Department { get; set; }

	/// <summary>
	/// A municipality is usually a single administrative division having corporate status and powers of self-government or jurisdiction as granted by national and regional laws to which it is subordinate. Used in countries such as Colombia.
	/// </summary>
	[JsonProperty("municipality")]
	public string? Municipality { get; set; }

	/// <summary>
	/// A district is a type of administrative division that in some countries is managed by the local government. Used in countries such as Portugal.
	/// </summary>
	[JsonProperty("district")]
	public string? District { get; set; }

	/// <summary>
	/// A US system of postal codes used by the United States Postal Service (USPS).
	/// </summary>
	[JsonProperty("zip_code")]
	public string? ZipCode { get; set; }

	/// <summary>
	/// A postal address in Ireland.
	/// </summary>
	[JsonProperty("eircode")]
	public string? Eircode { get; set; }
}

/// <summary>Customer-facing business profile of a merchant.</summary>
public class MerchantBusinessProfile
{
	/// <summary>
	/// The customer-facing business name.
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>Descriptor shown on customer card statements.</summary>
	[JsonProperty("dynamic_descriptor")]
	public string? DynamicDescriptor { get; set; }

	/// <summary>
	/// The business's publicly available website.
	/// </summary>
	[JsonProperty("website")]
	public string? Website { get; set; }

	/// <summary>
	/// A publicly available email address.
	/// </summary>
	[JsonProperty("email")]
	public string? Email { get; set; }

	/// <summary>
	/// A public phone number that customers can call.
	/// </summary>
	[JsonProperty("phone_number")]
	public string? PhoneNumber { get; set; }

	/// <summary>
	/// An address somewhere in the world. The address fields used depend on the country conventions. For example, in Great Britain, `city` is `post_town`. In the United States, the top-level administrative unit used in addresses is `state`, whereas in Chile it's `region`.
	/// Whether an address is valid or not depends on whether the locally required fields are present. Fields not supported in a country will be ignored.
	/// </summary>
	[JsonProperty("address")]
	public MerchantAddress? Address { get; set; }

	/// <summary>
	/// Settings used to apply the Merchant's branding to email receipts, invoices, checkouts, and other products.
	/// </summary>
	[JsonProperty("branding")]
	public MerchantBranding? Branding { get; set; }
}

/// <summary>Branding used on receipts and hosted pages.</summary>
public class MerchantBranding
{
	/// <summary>
	/// Footer text rendered on receipts and other customer-facing products.
	/// </summary>
	[JsonProperty("footer_text")]
	public string? FooterText { get; set; }

	/// <summary>
	/// An icon for the merchant. Must be square.
	/// </summary>
	[JsonProperty("icon")]
	public string? Icon { get; set; }

	/// <summary>
	/// A logo for the merchant that will be used in place of the icon and without the merchant's name next to it if there's sufficient space.
	/// </summary>
	[JsonProperty("logo")]
	public string? Logo { get; set; }

	/// <summary>
	/// Data-URL encoded hero image for the merchant business.
	/// </summary>
	[JsonProperty("hero")]
	public string? Hero { get; set; }

	/// <summary>
	/// A hex color value representing the primary branding color of this merchant (your brand color).
	/// </summary>
	[JsonProperty("primary_color")]
	public string? PrimaryColor { get; set; }

	/// <summary>
	/// A hex color value representing the color of the text displayed on branding color of this merchant.
	/// </summary>
	[JsonProperty("primary_color_fg")]
	public string? PrimaryColorFg { get; set; }

	/// <summary>
	/// A hex color value representing the secondary branding color of this merchant (accent color used for buttons).
	/// </summary>
	[JsonProperty("secondary_color")]
	public string? SecondaryColor { get; set; }

	/// <summary>
	/// A hex color value representing the color of the text displayed on secondary branding color of this merchant.
	/// </summary>
	[JsonProperty("secondary_color_fg")]
	public string? SecondaryColorFg { get; set; }

	/// <summary>
	/// A hex color value representing the preferred background color of this merchant.
	/// </summary>
	[JsonProperty("background_color")]
	public string? BackgroundColor { get; set; }
}