namespace PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class MemberToCreate
{
	/// <summary>
	/// Object attributes that modifiable only by SumUp applications.
	/// </summary>
	[JsonProperty("attributes")]
	public Dictionary<string, string>? Attributes { get; set; }
	
	/// <summary>
	/// Email address of the user to be added as a merchant member.
	/// Example: "new.member@sumup.com"
	/// </summary>
	[JsonProperty("email")]
	public string Email { get; set; } = null!;
	
	  /// <summary>
	  /// True if the user is managed by the merchant. In this case, we'll created a virtual user with the provided password and nickname.
	  /// </summary>
	[JsonProperty("is_managed_user")]
	public bool IsManagedUser { get; set; }  
	
	/// <summary>
	/// Metadata as key-value pairs associated with the merchant member.
	/// Example: {"key": "value"}
	/// </summary>
	[JsonProperty("metadata")]
	public Dictionary<string, dynamic>? Metadata { get; set; }
	
	/// <summary>
	/// Nickname of the member to add. Only used if is_managed_user is true. Used for display purposes only.
	/// Example: "Test User"
	/// </summary>
	[JsonProperty("nickname")]
	public string? Nickname { get; set; }
	
	/// <summary>
	/// Password of the member to add. Only used if is_managed_user is true.
	/// </summary>
	[JsonProperty("password")]
	public string? Password { get; set; }
	
	/// <summary>
	/// List of roles to be assigned to the merchant member.
	/// Example: ["Admin", "Support"]
	/// </summary>
	[JsonProperty("roles")]
	public List<string> Roles { get; set; } = null!;
}