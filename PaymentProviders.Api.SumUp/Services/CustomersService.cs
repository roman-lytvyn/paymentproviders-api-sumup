namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class CustomersService : ICustomersService
	{
		private readonly SumUpTransport _transport;

		internal CustomersService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateCustomerAsync(customer, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Customer>> GetAsync(string customerId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrieveCustomerAsync(customerId, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Customer>> UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.UpdateCustomerAsync(customer.CustomerId, customer, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<PaymentInstrument[]>> ListPaymentInstrumentsAsync(string customerId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListPaymentInstrumentsAsync(customerId, cancellationToken));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description. Payment instruments are created by processing a checkout.")]
		public Task<SumUpApiResponse<PaymentInstrument>> CreatePaymentInstrumentAsync(string customerId, PaymentInstrumentToCreate paymentInstrument, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreatePaymentInstrumentAsync(customerId, paymentInstrument, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse> DeactivatePaymentInstrumentAsync(string customerId, string token, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.DeactivatePaymentInstrumentAsync(customerId, token, cancellationToken));
	}
}
