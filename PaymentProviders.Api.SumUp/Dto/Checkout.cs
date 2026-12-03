namespace PaymentProviders.Api.SumUp.Dto
{
	using System;
	using System.Collections.Generic;
	using System.ComponentModel.DataAnnotations;
	using Newtonsoft.Json;

	/// <summary>
	/// Core checkout resource returned by the Checkouts API. A checkout is created before payment processing and then updated as payment attempts, redirects, and resulting transactions are attached to it.
	/// </summary>
	public class Checkout
	{
		/// <summary>
		/// Amount of the payment.
		/// </summary>
		[JsonProperty("amount")]
		[Required]
		public double Amount { get; set; }

		/// <summary>
		/// Unique ID of the payment checkout specified by the client application when creating the checkout resource.
		/// Possible values: less or equal 90 characters
		/// </summary>
		[JsonProperty("checkout_reference")]
		[Required]
		public string CheckoutReference { get; set; } = null!;

		/// <summary>
		/// Three-letter ISO4217 code of the currency for the amount.
		/// Currently supported currency values are enumerated above.
		/// Possible values: [BGN, BRL, CHF, CLP, CZK, DKK, EUR, GBP, HRK, HUF, NOK, PLN, RON, SEK, USD]
		/// </summary>
		[JsonProperty("currency")]
		[Required]
		public string Currency { get; set; } = null!;

		/// <summary>
		/// Unique identification of a customer.
		/// If specified, the checkout session and payment instrument are associated with the referenced customer.
		/// </summary>
		[JsonProperty("customer_id")]
		public string? CustomerId { get; set; }

		/// <summary>
		/// Date and time of the creation of the payment checkout. Response format expressed according to ISO8601 code.
		/// </summary>
		[JsonProperty("date")]
		public DateTime? Date { get; set; }

		/// <summary>
		/// Short description of the checkout visible in the SumUp dashboard.
		/// The description can contribute to reporting, allowing easier identification of a checkout.
		/// </summary>
		[JsonProperty("description")]
		public string? Description { get; set; }

		/// <summary>
		/// Unique ID of the checkout resource.
		/// </summary>
		[JsonProperty("id")]
		public string? Id { get; set; }

		/// <summary>
		/// Created mandate
		/// </summary>
		[JsonProperty("mandate")]
		public Mandate? Mandate { get; set; }

		/// <summary>
		/// Unique identifying code of the merchant profile.
		/// </summary>
		[JsonProperty("merchant_code")]
		[Required]
		public string MerchantCode { get; set; } = null!;

		/// <summary>
		/// Email address of the registered user (merchant) to whom the payment is made.
		/// </summary>
		[JsonProperty("pay_to_email")]
		public string? PayToEmail { get; set; }
		
		/// <summary>
		/// Alternative payment method name
		/// </summary>
		[JsonProperty("payment_type")]
		public string? PaymentType { get; set; }
        
		/// <summary>
		/// Object containing personal details about the payer, typical for Boleto checkouts
		/// </summary>
		[JsonProperty("personal_details")]
		public PersonalDetails? PersonalDetails { get; set; }
		
		/// <summary>
		/// Purpose of the checkout.
		/// Options: CHECKOUT SETUP_RECURRING_PAYMENT
		/// </summary>
		[JsonProperty("purpose")]
		public string? Purpose { get; set; }
		
		/// <summary>
		/// Required for APMs and recommended for card payments.
		/// Refers to a url where the end user is redirected once the payment processing completes.
		/// If not specified, the Payment Widget renders 3DS challenge within an iframe instead of performing a full-page redirect.
		/// Example: "https://mysite.com/completed_purchase"
		/// </summary>
		[JsonProperty("redirect_url")]
		public string? RedirectUrl   { get; set; }

		/// <summary>
		/// URL to which the SumUp platform sends the processing status of the payment checkout.
		/// </summary>
		[JsonProperty("return_url")]
		public string? ReturnUrl { get; set; }

		/// <summary>
		/// Current status of the checkout.
		/// Possible values: [PENDING, FAILED, PAID]
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		/// <summary>
		/// List of transactions related to the payment.
		/// </summary>
		[JsonProperty("transactions")]
		public List<Transaction>? Transactions { get; set; }

		/// <summary>
		/// Date and time of the checkout expiration before which the client application needs to send a processing request.
		/// If no value is present, the checkout does not have an expiration time.
		/// </summary>
		[JsonProperty("valid_until")]
		public DateTime? ValidUntil { get; set; }

		/// <summary>
		/// Name of the merchant
		/// </summary>
		[JsonProperty("merchant_name")]
		public string? MerchantName { get; set; }

		/// <summary>
		/// Object containing token information for the specified payment instrument
		/// </summary>
		[JsonProperty("payment_instrument")]
		public PaymentInstrument? PaymentInstrument { get; set; }

		/// <summary>
		/// Transaction code of the successful transaction with which the payment for the checkout is completed.
		/// </summary>
		[JsonProperty("transaction_code")]
		public string? TransactionCode { get; set; }

		/// <summary>
		/// Transaction ID of the successful transaction with which the payment for the checkout is completed.
		/// </summary>
		[JsonProperty("transaction_id")]
		public string? TransactionId { get; set; }
		
		[JsonProperty("boleto")]
		public Boleto? Boleto { get; set; }
		
		[JsonProperty("next_step")]
		public CheckoutNextStep? NextStep { get; set; }

		/// <summary>
		/// Set when creating a checkout to also get a payment page hosted by SumUp.
		/// </summary>
		[JsonProperty("hosted_checkout")]
		public HostedCheckout? HostedCheckout { get; set; }

		/// <summary>
		/// Address of the SumUp payment page, returned when <see cref="HostedCheckout"/> is enabled.
		/// </summary>
		[JsonProperty("hosted_checkout_url")]
		public string? HostedCheckoutUrl { get; set; }
	}
}