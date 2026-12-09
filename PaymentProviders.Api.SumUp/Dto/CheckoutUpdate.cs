namespace PaymentProviders.Api.SumUp.Dto;

using System;
using Newtonsoft.Json;

/// <summary>
/// Fields of an existing checkout that should be changed. Only the supplied (non-null) fields are updated.
/// </summary>
public class CheckoutUpdate
{
	/// <summary>
	/// Updated amount to be charged to the payer, expressed in major units.
	/// </summary>
	[JsonProperty("amount", NullValueHandling = NullValueHandling.Ignore)]
	public double? Amount { get; set; }

	/// <summary>
	/// Updated three-letter ISO 4217 currency code.
	/// </summary>
	/// <seealso cref="SumUpCurrencies"/>
	[JsonProperty("currency", NullValueHandling = NullValueHandling.Ignore)]
	public string? Currency { get; set; }

	/// <summary>
	/// Updated short merchant-defined description shown in SumUp tools and reporting.
	/// </summary>
	[JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
	public string? Description { get; set; }

	/// <summary>
	/// Updated merchant-defined reference for the checkout (up to 64 characters).
	/// </summary>
	[JsonProperty("checkout_reference", NullValueHandling = NullValueHandling.Ignore)]
	public string? CheckoutReference { get; set; }

	/// <summary>
	/// Updated expiration timestamp. The checkout must be processed before this moment, otherwise it becomes unusable.
	/// </summary>
	[JsonProperty("valid_until", NullValueHandling = NullValueHandling.Ignore)]
	public DateTime? ValidUntil { get; set; }

	/// <summary>
	/// Updated merchant-scoped customer identifier associated with the checkout.
	/// </summary>
	[JsonProperty("customer_id", NullValueHandling = NullValueHandling.Ignore)]
	public string? CustomerId { get; set; }
}
