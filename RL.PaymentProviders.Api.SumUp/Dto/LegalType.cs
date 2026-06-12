namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{Description}")]
	public class LegalType
	{
		/// <summary>
		/// Legal type short description
		/// </summary>
		[JsonProperty("description")]
		public string? Description { get; set; }

		/// <summary>
		/// Legal type description
		/// </summary>
		[JsonProperty("full_description")]
		public string? FullDescription { get; set; }

		/// <summary>
		/// Unique id
		/// </summary>
		[JsonProperty("id")]
		public long Id { get; set; }

		/// <summary>
		/// Sole trader legal type if true
		/// </summary>
		[JsonProperty("sole_trader")]
		public bool SoleTrader { get; set; }
	}
}