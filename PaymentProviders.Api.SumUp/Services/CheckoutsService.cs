namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading.Tasks;
	using Dto;
	using Newtonsoft.Json.Linq;

	/// <inheritdoc />
	public sealed class CheckoutsService : ICheckoutsService
	{
		private readonly SumUpTransport _transport;

		internal CheckoutsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout[]>> ListAsync(string checkoutReference)
			=> _transport.SendAsync(_transport.Api.ListCheckoutsAsync(checkoutReference));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> CreateAsync(Checkout checkout)
			=> _transport.SendAsync(_transport.Api.CreateCheckoutAsync(checkout));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> GetAsync(string id)
			=> _transport.SendAsync(_transport.Api.RetrieveCheckoutAsync(id));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> UpdateAsync(string id, CheckoutUpdate checkout)
			=> _transport.SendAsync(_transport.Api.UpdateCheckoutAsync(id, checkout));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> ProcessAsync(string id, CheckoutToProcess checkout)
			=> _transport.SendAsync(_transport.Api.ProcessCheckoutAsync(id, checkout));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> DeactivateAsync(string id)
			=> _transport.SendAsync(_transport.Api.DeactivateCheckoutAsync(id));

		/// <inheritdoc />
		public Task<SumUpApiResponse<PaymentMethods>> ListAvailablePaymentMethodsAsync(string merchantCode, double amount, string currency)
			=> _transport.SendAsync(_transport.Api.GetAvailablePaymentMethodsAsync(merchantCode, amount, currency));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description. Use client.Checkouts.ListAvailablePaymentMethodsAsync instead.")]
		public Task<SumUpApiResponse<CheckoutPaymentMethods>> GetPaymentMethodsAsync(string id)
			=> _transport.SendAsync(_transport.Api.GetCheckoutPaymentMethodsAsync(id));

		/// <inheritdoc />
		public Task<SumUpApiResponse<JObject>> CreateApplePaySessionAsync(string id, ApplePaySessionRequest request)
			=> _transport.SendAsync(_transport.Api.CreateApplePaySessionAsync(id, request));
	}
}
