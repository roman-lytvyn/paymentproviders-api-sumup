namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Newtonsoft.Json.Linq;

	/// <inheritdoc />
	public sealed class CheckoutsService : ICheckoutsService
	{
		private readonly SumUpTransport _transport;

		internal CheckoutsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout[]>> ListAsync(string checkoutReference, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListCheckoutsAsync(checkoutReference, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> CreateAsync(Checkout checkout, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateCheckoutAsync(checkout, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> GetAsync(string id, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrieveCheckoutAsync(id, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> UpdateAsync(string id, CheckoutUpdate checkout, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.UpdateCheckoutAsync(id, checkout, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> ProcessAsync(string id, CheckoutToProcess checkout, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ProcessCheckoutAsync(id, checkout, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Checkout>> DeactivateAsync(string id, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.DeactivateCheckoutAsync(id, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<PaymentMethods>> ListAvailablePaymentMethodsAsync(string merchantCode, double amount, string currency, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetAvailablePaymentMethodsAsync(merchantCode, amount, currency, cancellationToken));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description. Use client.Checkouts.ListAvailablePaymentMethodsAsync instead.")]
		public Task<SumUpApiResponse<CheckoutPaymentMethods>> GetPaymentMethodsAsync(string id, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetCheckoutPaymentMethodsAsync(id, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<JObject>> CreateApplePaySessionAsync(string id, ApplePaySessionRequest request, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateApplePaySessionAsync(id, request, cancellationToken));
	}
}
