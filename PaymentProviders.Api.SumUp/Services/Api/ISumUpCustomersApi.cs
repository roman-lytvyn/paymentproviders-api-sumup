namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpCustomersApi
	{
		/// <summary>
		/// Creates a new saved customer resource which you can later manipulate and save payment instruments to.
		/// </summary>
		[Post("/v0.1/customers")]
		Task<IApiResponse<Customer>> CreateCustomerAsync(Customer customer, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves an identified saved customer resource through the unique customer_id parameter, generated upon customer creation.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		[Get("/v0.1/customers/{customerId}")]
		Task<IApiResponse<Customer>> RetrieveCustomerAsync(string customerId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves an identified saved customer resource through the unique customer_id parameter, generated upon customer creation.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="customer"></param>
		[Put("/v0.1/customers/{customerId}")]
		Task<IApiResponse<Customer>> UpdateCustomerAsync(string customerId, Customer customer, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists all payment instrument resources that are saved for an identified customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		[Get("/v0.1/customers/{customerId}/payment-instruments")]
		Task<IApiResponse<PaymentInstrument[]>> ListPaymentInstrumentsAsync(string customerId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists all payment instrument resources that are saved for an identified customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="paymentInstrument"></param>
		[Post("/v0.1/customers/{customerId}/payment-instruments")]
		Task<IApiResponse<PaymentInstrument>> CreatePaymentInstrumentAsync(string customerId, PaymentInstrumentToCreate paymentInstrument, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deactivates an identified card payment instrument resource for a customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="token"></param>
		[Delete("/v0.1/customers/{customerId}/payment-instruments/{token}")]
		Task<IApiResponse> DeactivatePaymentInstrumentAsync(string customerId, string token, CancellationToken cancellationToken = default);
	}
}
