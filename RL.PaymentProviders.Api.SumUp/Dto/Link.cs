namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{Href}")]
	public class Link
	{
		[JsonProperty("href")]
		public string? Href { get; set; }

		[JsonProperty("rel")]
		public string? Rel { get; set; }

		[JsonProperty("type")]
		public string? Type { get; set; }

		[JsonProperty("max_amount")]
		public double? MaxAmount { get; set; }

		[JsonProperty("min_amount")]
		public double? MinAmount { get; set; }
	}
}