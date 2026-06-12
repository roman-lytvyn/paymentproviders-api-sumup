namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class Operator
	{
		[JsonProperty("username")]
		public string? Username { get; set; }
	}
}