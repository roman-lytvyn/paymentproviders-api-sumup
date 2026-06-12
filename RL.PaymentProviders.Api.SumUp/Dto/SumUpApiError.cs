namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{ErrorMessage ?? Message} {Param ?? \"\"}->{ErrorCode}")]
	public class SumUpApiError
	{
		[JsonProperty("error_code")]
		public string? ErrorCode { get; set; }

		[JsonProperty("message")]
		public string? Message { get; set; }

		[JsonProperty("error_message")]
		public string? ErrorMessage { get; set; }

		[JsonProperty("param")]
		public string? Param { get; set; }

		[JsonProperty("status_code")]
		public string? StatusCode { get; set; }
	}
}