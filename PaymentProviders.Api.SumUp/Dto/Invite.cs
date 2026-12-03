namespace PaymentProviders.Api.SumUp.Dto;

using System;
using Newtonsoft.Json;

/// <summary>
/// Pending invitation for membership.
/// </summary>
public class Invite
{
	/// <summary>
	/// Email address of the invited user.
	/// Example: "boaty.mcboatface@sumup.com"
	/// </summary>
	[JsonProperty("email")]
	public string? Email { get; set; }

	/// <summary>
	/// Date and time when the invitation was sent.
	/// Example: "2023-12-01T12:00:00Z"
	/// </summary>
	[JsonProperty("expires_at")]
	public DateTime? ExpiresAt   { get; set; }
}