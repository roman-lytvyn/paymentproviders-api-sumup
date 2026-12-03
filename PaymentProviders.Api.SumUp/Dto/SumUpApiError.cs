namespace PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{ErrorMessage ?? Message} {Param ?? \"\"}->{ErrorCode}")]
	public class SumUpApiError
	{
		[JsonProperty("error_code")]
		public string? ErrorCode { get; set; }

		private string? _message;

		/// <summary>Error text; falls back to <see cref="Detail"/> for RFC 7807 problem responses.</summary>
		[JsonProperty("message")]
		public string? Message
		{
			get => _message ?? Detail;
			set => _message = value;
		}

		/// <summary>Human-readable explanation of an RFC 7807 problem response.</summary>
		[JsonProperty("detail")]
		public string? Detail { get; set; }

		/// <summary>Short summary of an RFC 7807 problem response.</summary>
		[JsonProperty("title")]
		public string? Title { get; set; }

		/// <summary>Problem type URI of an RFC 7807 problem response.</summary>
		[JsonProperty("type")]
		public string? Type { get; set; }

		[JsonProperty("error_message")]
		public string? ErrorMessage { get; set; }

		[JsonProperty("param")]
		public string? Param { get; set; }

		[JsonProperty("status_code")]
		public string? StatusCode { get; set; }
	}
}