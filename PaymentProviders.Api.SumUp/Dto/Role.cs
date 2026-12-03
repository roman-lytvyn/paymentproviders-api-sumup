namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>A merchant role: a named set of permissions.</summary>
public class Role
{
	/// <summary>
	/// Unique identifier of the role.
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// User-defined name of the role.
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// User-defined description of the role.
	/// </summary>
	[JsonProperty("description")]
	public string? Description { get; set; }

	/// <summary>
	/// List of permission granted by this role.
	/// </summary>
	[JsonProperty("permissions")]
	public List<string>? Permissions { get; set; }

	/// <summary>True for roles provided by SumUp, which cannot be changed.</summary>
	[JsonProperty("is_predefined")]
	public bool IsPredefined { get; set; }

	/// <summary>
	/// Set of user-defined key-value pairs attached to the object. Partial updates are not supported. When updating, always submit whole metadata. Maximum of 64 parameters are allowed in the object.
	/// </summary>
	[JsonProperty("metadata")]
	public Dictionary<string, dynamic>? Metadata { get; set; }

	/// <summary>
	/// The timestamp of when the role was created.
	/// </summary>
	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	/// <summary>
	/// The timestamp of when the role was last updated.
	/// </summary>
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
	/// <summary>
	/// User-defined name of the role.
	/// </summary>
	[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
	public string? Name { get; set; }

	/// <summary>
	/// User's permissions.
	/// </summary>
	[JsonProperty("permissions", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? Permissions { get; set; }

	/// <summary>
	/// Set of user-defined key-value pairs attached to the object. Partial updates are not supported. When updating, always submit whole metadata. Maximum of 64 parameters are allowed in the object.
	/// </summary>
	[JsonProperty("metadata", NullValueHandling = NullValueHandling.Ignore)]
	public Dictionary<string, dynamic>? Metadata { get; set; }

	/// <summary>
	/// User-defined description of the role.
	/// </summary>
	[JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
	public string? Description { get; set; }
}

/// <summary>Body for updating a role. Only the supplied fields are changed.</summary>
public class RoleToUpdate
{
	/// <summary>
	/// User-defined name of the role.
	/// </summary>
	[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
	public string? Name { get; set; }

	/// <summary>
	/// User's permissions.
	/// </summary>
	[JsonProperty("permissions", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? Permissions { get; set; }

	/// <summary>
	/// User-defined description of the role.
	/// </summary>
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