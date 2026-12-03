namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>A person (owner, director, ...) associated with a merchant.</summary>
public class MerchantPerson
{
	/// <summary>
	/// The unique identifier for the Person. This is a typeid.
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// A corresponding identity user ID for the Person, if they have a user account.
	/// </summary>
	[JsonProperty("user_id")]
	public string? UserId { get; set; }

	/// <summary>
	/// The date of birth of the individual, represented as an ISO 8601:2004 [ISO8601‑2004] YYYY-MM-DD format.
	/// </summary>
	[JsonProperty("birthdate")]
	public DateTime? Birthdate { get; set; }

	/// <summary>
	/// The first name(s) of the individual.
	/// </summary>
	[JsonProperty("given_name")]
	public string? GivenName { get; set; }

	/// <summary>
	/// The last name(s) of the individual.
	/// </summary>
	[JsonProperty("family_name")]
	public string? FamilyName { get; set; }

	/// <summary>
	/// The (mobile) phone number of the individual (used for verification) in E.164 format.
	/// </summary>
	[JsonProperty("phone_number")]
	public string? PhoneNumber { get; set; }

	/// <summary>Relationships of the person to the business.</summary>
	[JsonProperty("relationships")]
	public List<string>? Relationships { get; set; }

	[JsonProperty("ownership")]
	public PersonOwnership? Ownership { get; set; }

	/// <summary>
	/// An address somewhere in the world. The address fields used depend on the country conventions. For example, in Great Britain, `city` is `post_town`. In the United States, the top-level administrative unit used in addresses is `state`, whereas in Chile it's `region`.
	/// Whether an address is valid or not depends on whether the locally required fields are present. Fields not supported in a country will be ignored.
	/// </summary>
	[JsonProperty("address")]
	public MerchantAddress? Address { get; set; }

	/// <summary>
	/// A list of country-specific personal identifiers.
	/// </summary>
	[JsonProperty("identifiers")]
	public List<Identifier>? Identifiers { get; set; }

	/// <summary>
	/// The Alpha-2 ISO code of the country where the Person is a citizen.
	/// </summary>
	[JsonProperty("citizenship")]
	public string? Citizenship { get; set; }

	/// <summary>
	/// The Person's nationality. May be an ISO3166-1 alpha-2 country code, but legacy data may not conform to this standard.
	/// </summary>
	[JsonProperty("nationality")]
	public string? Nationality { get; set; }

	/// <summary>
	/// An ISO3166-1 alpha-2 country code representing the country where the Person resides.
	/// </summary>
	[JsonProperty("country_of_residence")]
	public string? CountryOfResidence { get; set; }

	/// <summary>
	/// The version of the resource. The version reflects a specific change submitted to the API via one of the `PATCH` endpoints.
	/// </summary>
	[JsonProperty("version")]
	public string? Version { get; set; }

	/// <summary>
	/// Reflects the status of changes submitted through the `PATCH` endpoints for the Merchant or Persons. If some changes have not been applied yet, the status will be `pending`. If all changes have been applied, the status `done`.
	/// The status is only returned after write operations or on read endpoints when the `version` query parameter is provided.
	/// </summary>
	[JsonProperty("change_status")]
	public string? ChangeStatus { get; set; }
}

/// <summary>Ownership share of a person.</summary>
public class PersonOwnership
{
	/// <summary>Ownership share in percent.</summary>
	[JsonProperty("share")]
	public int? Share { get; set; }
}

/// <summary>Persons of a merchant.</summary>
public class MerchantPersons
{
	[JsonProperty("items")]
	public List<MerchantPerson>? Items { get; set; }
}