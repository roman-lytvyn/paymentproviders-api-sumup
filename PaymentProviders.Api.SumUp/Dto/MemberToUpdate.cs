namespace PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class MemberToUpdate
{
	/// <summary>
	/// Object attributes that modifiable only by SumUp applications.
	/// </summary>
	[JsonProperty("attributes")]
	public Dictionary<string, string>? Attributes { get; set; }
	
	/// <summary>
	/// Metadata as key-value pairs associated with the merchant member.
	/// Example: {"key": "value"}
	/// </summary>
	[JsonProperty("metadata")]
	public Dictionary<string, dynamic>? Metadata { get; set; }
	
	/// <summary>
	/// List of roles to be assigned to the merchant member.
	/// Example: ["Admin", "Support"]
	/// </summary>
	[JsonProperty("roles")]
	public List<string>? Roles { get; set; }
	
	/// <summary>
	/// User information for the merchant member.
	/// </summary>
	[JsonProperty("user")]
	public MemberToUpdateUser? User { get; set; }
}