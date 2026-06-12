namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.ComponentModel.DataAnnotations;
	using Newtonsoft.Json;

	public class PaymentInstrumentToCreate
	{
		/// <summary>
		/// Required when payment type is card. Details of the payment card.
		/// </summary>
		[Required]
		[JsonProperty("card")]
		public CheckoutCard? Card { get; set; }

		/// <summary>
		/// Possible values: [card]
		/// Type of the payment instrument.
		/// </summary>
		[Required]
		[JsonProperty("type")]
		public string? Type { get; set; }
	}
}