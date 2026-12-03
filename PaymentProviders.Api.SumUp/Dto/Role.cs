namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>A merchant role: a named set of permissions.</summary>
public class Role
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("permissions")]
	public List<string>? Permissions { get; set; }

	/// <summary>True for roles provided by SumUp, which cannot be changed.</summary>
	[JsonProperty("is_predefined")]
	public bool IsPredefined { get; set; }

	[JsonProperty("metadata")]
	public Dictionary<string, dynamic>? Metadata { get; set; }

	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	[JsonProperty("updated_at")]
	public DateTime? UpdatedAt { get; set; }
}

/// <summary>Roles of a merchant.</summary>
public class Roles
{
	[JsonProperty("items")]
	public List<Role>? Items { get; set; }
}

/// <summary>Body for creating a role.</summary>
public class RoleToCreate
{
	[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
	public string? Name { get; set; }

	[JsonProperty("permissions", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? Permissions { get; set; }

	[JsonProperty("metadata", NullValueHandling = NullValueHandling.Ignore)]
	public Dictionary<string, dynamic>? Metadata { get; set; }

	[JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
	public string? Description { get; set; }
}

/// <summary>Body for updating a role. Only the supplied fields are changed.</summary>
public class RoleToUpdate
{
	[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
	public string? Name { get; set; }

	[JsonProperty("permissions", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? Permissions { get; set; }

	[JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
	public string? Description { get; set; }
}

/// <summary>Body for requesting a merchant token.</summary>
public class MerchantTokenRequest
{
	/// <summary>Actions the token is allowed to perform. Currently only "checkout".</summary>
	[JsonProperty("actions", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? Actions { get; set; }
}