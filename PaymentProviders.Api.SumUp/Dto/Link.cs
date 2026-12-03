namespace PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	/// <summary>
	/// Details of a link to a related resource.
	/// </summary>
	[DebuggerDisplay("{Href}")]
	public class Link
	{
		/// <summary>
		/// URL for accessing the related resource.
		/// </summary>
		[JsonProperty("href")]
		public string? Href { get; set; }

		/// <summary>
		/// Relation of the linked resource to the current resource.
		/// </summary>
		[JsonProperty("rel")]
		public string? Rel { get; set; }

		/// <summary>
		/// Media type of the linked resource.
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }

		/// <summary>
		/// Maximum amount allowed for a refund, in major units.
		/// </summary>
		[JsonProperty("max_amount")]
		public double? MaxAmount { get; set; }

		/// <summary>
		/// Minimum amount allowed for a refund, in major units.
		/// </summary>
		[JsonProperty("min_amount")]
		public double? MinAmount { get; set; }
	}
}