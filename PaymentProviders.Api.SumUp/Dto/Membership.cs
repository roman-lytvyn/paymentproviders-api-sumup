namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>A membership of the authenticated user in a resource such as a merchant.</summary>
public class Membership
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("resource_id")]
	public string? ResourceId { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("roles")]
	public List<string>? Roles { get; set; }

	[JsonProperty("permissions")]
	public List<string>? Permissions { get; set; }

	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	[JsonProperty("updated_at")]
	public DateTime? UpdatedAt { get; set; }

	[JsonProperty("invite")]
	public MembershipInvite? Invite { get; set; }

	/// <summary>One of accepted, pending, expired, disabled, unknown.</summary>
	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("metadata")]
	public Dictionary<string, dynamic>? Metadata { get; set; }

	[JsonProperty("attributes")]
	public Dictionary<string, dynamic>? Attributes { get; set; }

	[JsonProperty("resource")]
	public MembershipResource? Resource { get; set; }
}

/// <summary>Invitation details of a pending membership.</summary>
public class MembershipInvite
{
	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("expires_at")]
	public DateTime? ExpiresAt { get; set; }
}

/// <summary>The resource a membership grants access to.</summary>
public class MembershipResource
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("logo")]
	public string? Logo { get; set; }

	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	[JsonProperty("updated_at")]
	public DateTime? UpdatedAt { get; set; }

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