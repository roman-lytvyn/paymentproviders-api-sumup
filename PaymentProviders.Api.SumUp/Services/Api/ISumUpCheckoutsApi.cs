namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Newtonsoft.Json.Linq;
	using Refit;

	internal interface ISumUpCheckoutsApi
	{
		/// <summary>
		/// Lists created checkout resources according to the applied checkout_reference.
		/// </summary>
		/// <param name="checkoutReference">Filters the list of checkout resources by the unique ID of the checkout.</param>
		[Get("/v0.1/checkouts")]
		Task<IApiResponse<Checkout[]>> ListCheckoutsAsync([AliasAs("checkout_reference")][Required] string checkoutReference, CancellationToken cancellationToken = default);

		/// <summary>
		/// Creates a new payment checkout resource. The unique checkout_reference created by this request, is used for further manipulation of the checkout.
		/// For 3DS checkouts, add the redirect_url parameter to your request body schema.
		/// Follow by processing a checkout to charge the provided payment instrument.
		/// </summary>
		[Post("/v0.1/checkouts")]
		Task<IApiResponse<Checkout>> CreateCheckoutAsync(Checkout checkout, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves an identified checkout resource.
		/// Use this request after processing a checkout to confirm its status and inform the end user respectively.
		/// </summary>
		/// <param name="id">Checkout id</param>
		[Get("/v0.1/checkouts/{id}")]
		Task<IApiResponse<Checkout>> RetrieveCheckoutAsync(string id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Updates the amount, currency, description, reference, expiration or customer of an existing checkout. Only the supplied fields are changed.
		/// This request does not charge a payment instrument: process the checkout separately to attempt a payment.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="checkout">The fields to change.</param>
		[Patch("/v0.1/checkouts/{id}")]
		Task<IApiResponse<Checkout>> UpdateCheckoutAsync(string id, CheckoutUpdate checkout, CancellationToken cancellationToken = default);

		/// <summary>
		/// Processing a checkout will attempt to charge the provided payment instrument for the amount of the specified checkout resource initiated in the Create a checkout endpoint.
		/// Follow this request with Retrieve a checkout to confirm its status.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="checkout">Details of the payment instrument for processing the checkout.</param>
		[Put("/v0.1/checkouts/{id}")]
		Task<IApiResponse<Checkout>> ProcessCheckoutAsync(string id, CheckoutToProcess checkout, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deactivates an identified checkout resource. If the checkout has already been processed it can not be deactivated.
		/// </summary>
		/// <param name="id">Checkout id</param>
		[Delete("/v0.1/checkouts/{id}")]
		Task<IApiResponse<Checkout>> DeactivateCheckoutAsync(string id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Get payment methods available for the given merchant to use with a checkout.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="amount">The amount for which the payment methods should be eligible, in major units. Note that currency must also be provided when filtering by amount.</param>
		/// <param name="currency">The currency for which the payment methods should be eligible.</param>
		[Get("/v0.1/merchants/{merchantCode}/payment-methods")]
		Task<IApiResponse<PaymentMethods>> GetAvailablePaymentMethodsAsync([Required]string merchantCode, double amount, string currency, CancellationToken cancellationToken = default);

		/// <summary>
		/// Get the list of available payment methods for checkout
		/// </summary>
		/// <param name="id">Checkout id</param>
		[Get("/v0.1/checkouts/{id}/payment-methods")]
		Task<IApiResponse<CheckoutPaymentMethods>> GetCheckoutPaymentMethodsAsync([Required] string id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Creates an Apple Pay merchant session for a checkout.
		/// Call it after the customer selects Apple Pay and before completing merchant validation in the browser.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="request">The registered domain and the Apple Pay validation URL.</param>
		/// <returns>The Apple Pay session object to pass to Apple's JavaScript API.</returns>
		[Put("/v0.2/checkouts/{id}/apple-pay-session")]
		Task<IApiResponse<JObject>> CreateApplePaySessionAsync(string id, ApplePaySessionRequest request, CancellationToken cancellationToken = default);
	}
}
