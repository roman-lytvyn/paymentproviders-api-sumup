namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class SubAccount
	{
		[JsonProperty("created_at")]
		public string? CreatedAt { get; set; }

		[JsonProperty("disabled")]
		public bool Disabled { get; set; }

		[JsonProperty("id")]
		public long Id { get; set; }

		[JsonProperty("permissions")]
		public Permissions? Permissions { get; set; }

		[JsonProperty("username")]
		public string? Username { get; set; }
	}
}