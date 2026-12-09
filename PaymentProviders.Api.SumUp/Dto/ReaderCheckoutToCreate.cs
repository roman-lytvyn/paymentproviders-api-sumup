namespace PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// Payment details for a Reader Checkout.
/// </summary>
public class ReaderCheckoutToCreate
{
	/// <summary>
	/// AAffiliate metadata for the transaction.
	/// It is an optional field that allow for integrators to track the source of the transaction.
	/// </summary>
	[JsonProperty("affiliate")]
	public AffiliateMetadata? Affiliate { get; set; }

	/// <summary>
	/// The card type of the card used for the transaction. Is is required only for some countries (e.g: Brazil).
	/// Example: "credit"
	/// </summary>
	/// <seealso cref="SumUpCardFundingTypes"/>
	[JsonProperty("card_type")]
	public string? CardType { get; set; }

	/// <summary>
	/// Description of the checkout to be shown in the Merchant Sales
	/// </summary>
	[JsonProperty("description")]
	public string? Description { get; set; }

	/// <summary>
	/// Number of installments for the transaction.
	/// It may vary according to the merchant country.
	/// For example, in Brazil, the maximum number of installments is 12.
	/// </summary>
	[JsonProperty("installments")]
	public int? Installments { get; set; }

	/// <summary>
	/// Webhook URL to which the payment result will be sent. It must be a HTTPS url.
	/// Example: "https://www.example.com"
	/// </summary>
	[JsonProperty("return_url")]
	public string? ReturnUrl { get; set; }

	/// <summary>
	/// List of tipping rates to be displayed to the cardholder.
	/// The rates are in percentage and should be between 0.01 and 0.99.
	/// The list should be sorted in ascending order.
	/// </summary>
	[JsonProperty("tip_rates")]
	public List<decimal>? TipRates { get; set; }

	/// <summary>
	/// Amount of the transaction.
	/// The amount is represented as an integer value altogether with the currency and the minor unit.
	/// For example, EUR 1.00 is represented as value 100 with minor unit of 2.
	/// </summary>
	[JsonProperty("total_amount")]
	public TotalAmount TotalAmount { get; set; } = null!;

	/// <summary>
	/// Options: card pix
	/// </summary>
	[JsonProperty("payment_type")]
	public string? PaymentType { get; set; }

	/// <summary>
	/// Seconds the cardholder has to choose a tip.
	/// </summary>
	[JsonProperty("tip_timeout")]
	public int? TipTimeout { get; set; }

	/// <summary>
	/// Fiscal data for the Greek tax authority (AADE).
	/// </summary>
	[JsonProperty("aade")]
	public ReaderCheckoutAade? Aade { get; set; }
}