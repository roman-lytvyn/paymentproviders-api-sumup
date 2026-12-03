namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class CustomersService : ICustomersService
	{
		private readonly SumUpTransport _transport;

		internal CustomersService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Customer>> CreateAsync(Customer customer)
			=> _transport.SendAsync(_transport.Api.CreateCustomerAsync(customer));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Customer>> GetAsync(string customerId)
			=> _transport.SendAsync(_transport.Api.RetrieveCustomerAsync(customerId));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Customer>> UpdateAsync(Customer customer)
			=> _transport.SendAsync(_transport.Api.UpdateCustomerAsync(customer.CustomerId, customer));

		/// <inheritdoc />
		public Task<SumUpApiResponse<PaymentInstrument[]>> ListPaymentInstrumentsAsync(string customerId)
			=> _transport.SendAsync(_transport.Api.ListPaymentInstrumentsAsync(customerId));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description. Payment instruments are created by processing a checkout.")]
		public Task<SumUpApiResponse<PaymentInstrument>> CreatePaymentInstrumentAsync(string customerId, PaymentInstrumentToCreate paymentInstrument)
			=> _transport.SendAsync(_transport.Api.CreatePaymentInstrumentAsync(customerId, paymentInstrument));

		/// <inheritdoc />
		public Task<SumUpApiResponse> DeactivatePaymentInstrumentAsync(string customerId, string token)
			=> _transport.SendAsync(_transport.Api.DeactivatePaymentInstrumentAsync(customerId, token));
	}
}
