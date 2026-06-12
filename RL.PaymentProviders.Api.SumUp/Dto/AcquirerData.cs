namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class AcquirerData
	{
		[JsonProperty("authorization_code")]
		public string? AuthorizationCode { get; set; }

		[JsonProperty("local_time")]
		public string? LocalTime { get; set; }

		[JsonProperty("return_code")]
		public string? ReturnCode { get; set; }

		[JsonProperty("tid")]
		public string? Tid { get; set; }
	}
}