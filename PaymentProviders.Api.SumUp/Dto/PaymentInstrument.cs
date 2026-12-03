namespace PaymentProviders.Api.SumUp.Dto
{
	using System;
	using Newtonsoft.Json;

	/// <summary>
	/// Details of a saved payment instrument.
	/// </summary>
	public class PaymentInstrument
	{
		/// <summary>
		/// Default value: true
		/// Indicates whether the payment instrument is active and can be used for payments. To deactivate it, send a DELETE request to the resource endpoint.
		/// </summary>
		[JsonProperty("active")]
		public bool Active { get; set; }

		/// <summary>
		/// Details of the payment card.
		/// </summary>
		[JsonProperty("card")]
		public Card? Card { get; set; }

		/// <summary>
		/// Creation date of payment instrument. Response format expressed according to ISO8601 code.
		/// </summary>
		[JsonProperty("created_at")]
		public DateTime CreatedAt { get; set; }

		/// <summary>
		/// Created mandate
		/// </summary>
		[JsonProperty("mandate")]
		public Mandate? Mandate { get; set; }

		/// <summary>
		/// Unique token identifying the saved payment card for a customer.
		/// </summary>
		[JsonProperty("token")]
		public string? Token { get; set; }

		/// <summary>
		/// Possible values: [card]
		/// Type of the payment instrument.
		/// </summary>
		[JsonProperty("type")]
		public string? Type { get; set; }
	}
}