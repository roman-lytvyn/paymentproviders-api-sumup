namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using Newtonsoft.Json;

	public class VatRate
	{
		[JsonProperty("gross")]
		public int? Gross { get; set; }

		[JsonProperty("net")]
		public int? Net { get; set; }

		[JsonProperty("rate")]
		public int? Rate { get; set; }

		[JsonProperty("vat")]
		public int? Vat { get; set; }
	}
}