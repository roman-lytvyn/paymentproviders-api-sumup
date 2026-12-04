namespace PaymentProviders.Api.SumUp.Dto;

using System;
using Newtonsoft.Json;

/// <summary>
/// Information about the user associated with the membership.
/// </summary>
public class User
{
	/// <summary>
	/// Classic identifiers of the user.
	/// </summary>
	[JsonProperty("classic")]
	public Classic? Classic { get; set; }
	
	/// <summary>
	/// Time when the user has been disabled (only for virtual users).
	/// </summary>
	[JsonProperty("disabled_at")]
	public DateTime? DisabledAt { get; set; }
	
	/// <summary>
	/// User's email address.
	/// Example: "example@sumup.com"
	/// </summary>
	[JsonProperty("email")]
	public string? Email { get; set; }
	
	/// <summary>
	/// Unique identifier for the user.
	/// Example: "44ca0f5b-813b-46e1-aee7-e6242010662e"
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }
	
	/// <summary>
	/// Indicates if MFA is enabled for the user.
	/// Example: true
	/// </summary>
	[JsonProperty("mfa_on_login_enabled")]
	public bool MfaOnLoginEnabled { get; set; }

	/// <summary>
	/// User's preferred name.
	/// Example: "Test User"
	/// </summary>
	[JsonProperty("nickname")]
	public string? Nickname { get; set; }

	/// <summary>
	/// User's profile picture URL.
	/// Example: "https://usercontent.sumup.com/44ca0f5b-813b-46e1-aee7-e6242010662e.png"
	/// </summary>
	[JsonProperty("picture")]
	public string? Picture { get; set; }

	/// <summary>
	/// True if the user is a virtual user.
	/// </summary>
	[JsonProperty("virtual_user")]
	public bool VirtualUser { get; set; }
}