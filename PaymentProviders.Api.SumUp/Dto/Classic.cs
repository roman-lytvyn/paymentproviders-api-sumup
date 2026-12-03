namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>
/// Classic identifiers of the user.
/// </summary>
public class Classic
{
	/// <summary>
	/// User's ID in classic systems.
	/// </summary>
	[JsonProperty("user_id")]
	public int UserId { get; set; }
}