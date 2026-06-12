namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class Classic
{
	/// <summary>
	/// User's ID in classic systems.
	/// </summary>
	[JsonProperty("user_id")]
	public int UserId { get; set; }
}