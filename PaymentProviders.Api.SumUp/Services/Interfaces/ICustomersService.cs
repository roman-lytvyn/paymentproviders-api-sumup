namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp customers and their payment instruments.</summary>
	public interface ICustomersService
	{
		/// <summary>
		/// Creates a new saved customer resource which you can later manipulate and save payment instruments to.
		/// </summary>
		Task<SumUpApiResponse<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves an identified saved customer resource through the unique customer_id parameter, generated upon customer creation.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		Task<SumUpApiResponse<Customer>> GetAsync(string customerId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves an identified saved customer resource through the unique customer_id parameter, generated upon customer creation.
		/// </summary>
		/// <param name="customer"></param>
		Task<SumUpApiResponse<Customer>> UpdateAsync(Customer customer, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists all payment instrument resources that are saved for an identified customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		Task<SumUpApiResponse<PaymentInstrument[]>> ListPaymentInstrumentsAsync(string customerId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists all payment instrument resources that are saved for an identified customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="paymentInstrument"></param>
		[Obsolete("Not part of the current SumUp API description. Payment instruments are created by processing a checkout.")]
		Task<SumUpApiResponse<PaymentInstrument>> CreatePaymentInstrumentAsync(string customerId, PaymentInstrumentToCreate paymentInstrument, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deactivates an identified card payment instrument resource for a customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="token"></param>
		Task<SumUpApiResponse> DeactivatePaymentInstrumentAsync(string customerId, string token, CancellationToken cancellationToken = default);
	}
}
