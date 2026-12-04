namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>
/// Allows you to update user data of managed users.
/// </summary>
public class MemberToUpdateUser
{
	/// <summary>
	/// User's preferred name.
	/// Example: "Test User"
	/// </summary>
	[JsonProperty("nickname")]
	public string? Nickname { get; set; }
	
	/// <summary>
	/// Password of the member to add. Only used if is_managed_user is true.
	/// </summary>
	[JsonProperty("password")]
	public string? Password { get; set; }
}