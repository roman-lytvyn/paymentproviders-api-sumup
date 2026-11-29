namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>A person (owner, director, ...) associated with a merchant.</summary>
public class MerchantPerson
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("user_id")]
	public string? UserId { get; set; }

	[JsonProperty("birthdate")]
	public DateTime? Birthdate { get; set; }

	[JsonProperty("given_name")]
	public string? GivenName { get; set; }

	[JsonProperty("family_name")]
	public string? FamilyName { get; set; }

	[JsonProperty("phone_number")]
	public string? PhoneNumber { get; set; }

	/// <summary>Relationships of the person to the business.</summary>
	[JsonProperty("relationships")]
	public List<string>? Relationships { get; set; }

	[JsonProperty("ownership")]
	public PersonOwnership? Ownership { get; set; }

	[JsonProperty("address")]
	public MerchantAddress? Address { get; set; }

	[JsonProperty("identifiers")]
	public List<Identifier>? Identifiers { get; set; }

	[JsonProperty("citizenship")]
	public string? Citizenship { get; set; }

	[JsonProperty("nationality")]
	public string? Nationality { get; set; }

	[JsonProperty("country_of_residence")]
	public string? CountryOfResidence { get; set; }

	[JsonProperty("version")]
	public string? Version { get; set; }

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