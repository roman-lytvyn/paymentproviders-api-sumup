namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>A membership of the authenticated user in a resource such as a merchant.</summary>
public class Membership
{
	/// <summary>
	/// ID of the membership.
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// ID of the resource the membership is in.
	/// </summary>
	[JsonProperty("resource_id")]
	public string? ResourceId { get; set; }

	/// <summary>
	/// The type of the membership resource.
	/// Possible values are:
	/// * `merchant` - merchant account(s)
	/// * `organization` - organization(s)
	/// </summary>
	/// <seealso cref="SumUpMembershipResourceTypes"/>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>
	/// User's roles.
	/// </summary>
	[JsonProperty("roles")]
	public List<string>? Roles { get; set; }

	/// <summary>
	/// User's permissions.
	/// </summary>
	[JsonProperty("permissions")]
	public List<string>? Permissions { get; set; }

	/// <summary>
	/// The timestamp of when the membership was created.
	/// </summary>
	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	/// <summary>
	/// The timestamp of when the membership was last updated.
	/// </summary>
	[JsonProperty("updated_at")]
	public DateTime? UpdatedAt { get; set; }

	/// <summary>
	/// Pending invitation for membership.
	/// </summary>
	[JsonProperty("invite")]
	public MembershipInvite? Invite { get; set; }

	/// <summary>One of accepted, pending, expired, disabled, unknown.</summary>
	/// <seealso cref="SumUpMembershipStatuses"/>
	[JsonProperty("status")]
	public string? Status { get; set; }

	/// <summary>
	/// Set of user-defined key-value pairs attached to the object. Partial updates are not supported. When updating, always submit whole metadata. Maximum of 64 parameters are allowed in the object.
	/// </summary>
	[JsonProperty("metadata")]
	public Dictionary<string, dynamic>? Metadata { get; set; }

	/// <summary>
	/// Object attributes that are modifiable only by SumUp applications.
	/// </summary>
	[JsonProperty("attributes")]
	public Dictionary<string, dynamic>? Attributes { get; set; }

	/// <summary>
	/// Information about the resource the membership is in.
	/// </summary>
	[JsonProperty("resource")]
	public MembershipResource? Resource { get; set; }
}

/// <summary>Invitation details of a pending membership.</summary>
public class MembershipInvite
{
	/// <summary>
	/// Email address of the invited user.
	/// </summary>
	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("expires_at")]
	public DateTime? ExpiresAt { get; set; }
}

/// <summary>The resource a membership grants access to.</summary>
public class MembershipResource
{
	/// <summary>
	/// ID of the resource the membership is in.
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// The type of the membership resource.
	/// Possible values are:
	/// * `merchant` - merchant account(s)
	/// * `organization` - organization(s)
	/// </summary>
	/// <seealso cref="SumUpMembershipResourceTypes"/>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>
	/// Display name of the resource.
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// Logo fo the resource.
	/// </summary>
	[JsonProperty("logo")]
	public string? Logo { get; set; }

	/// <summary>
	/// The timestamp of when the membership resource was created.
	/// </summary>
	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	/// <summary>
	/// The timestamp of when the membership resource was last updated.
	/// </summary>
	[JsonProperty("updated_at")]
	public DateTime? UpdatedAt { get; set; }

	/// <summary>
	/// Object attributes that are modifiable only by SumUp applications.
	/// </summary>
	[JsonProperty("attributes")]
	public Dictionary<string, dynamic>? Attributes { get; set; }
}

/// <summary>A page of memberships.</summary>
public class Memberships
{
	[JsonProperty("items")]
	public List<Membership>? Items { get; set; }

	[JsonProperty("total_count")]
	public int TotalCount { get; set; }
}