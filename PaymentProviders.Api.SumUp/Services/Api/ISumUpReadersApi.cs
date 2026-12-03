namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpReadersApi
	{
		/// <summary>
		/// Returns list of all readers of the merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/readers")]
		Task<IApiResponse<Readers>> ListReadersAsync([Required] string merchantCode, CancellationToken cancellationToken = default);

		/// <summary>
		/// Create a new reader linked to the merchant account.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="reader"></param>
		[Post("/v0.1/merchants/{merchantCode}/readers")]
		Task<IApiResponse<Reader>> CreateReaderAsync([Required] string merchantCode, ReaderToCreate reader, CancellationToken cancellationToken = default);

		/// <summary>
		/// Gets a Reader.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: rdr_3MSAFM23CK82VSTT4BN6RWSQ65
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/readers/{id}")]
		Task<IApiResponse<Reader>> RetrieveReaderAsync([Required] string merchantCode, string id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Updates a Reader.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: rdr_3MSAFM23CK82VSTT4BN6RWSQ65
		/// </param>
		/// <param name="reader"></param>
		/// <returns></returns>
		[Patch("/v0.1/merchants/{merchantCode}/readers/{id}")]
		Task<IApiResponse<Reader>> UpdateReaderAsync([Required] string merchantCode, string id, ReaderToUpdate reader, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deletes a Reader.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: rdr_3MSAFM23CK82VSTT4BN6RWSQ65
		/// </param>
		[Delete("/v0.1/merchants/{merchantCode}/readers/{id}")]
		Task<IApiResponse> DeleteReaderAsync([Required] string merchantCode, string id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Provides the last known status of a reader: its screen state, battery, connectivity and firmware.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		[Get("/v0.1/merchants/{merchantCode}/readers/{id}/status")]
		Task<IApiResponse<ReaderStatusResponse>> GetReaderStatusAsync([Required] string merchantCode, string id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Returns the menu lock settings of a Solo reader. For an offline reader, the last saved settings are returned.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		[Get("/v0.1/merchants/{merchantCode}/readers/{id}/settings")]
		Task<IApiResponse<ReaderSettingsResponse>> GetReaderSettingsAsync([Required] string merchantCode, string id, CancellationToken cancellationToken = default);

		/// <summary>
		/// Updates the menu lock settings of a Solo reader. The reader must be online.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="settings">Include at least one of the menu lock fields.</param>
		[Patch("/v0.1/merchants/{merchantCode}/readers/{id}/settings")]
		Task<IApiResponse<ReaderSettingsUpdateResponse>> UpdateReaderSettingsAsync([Required] string merchantCode, string id, ReaderSettingsToUpdate settings, CancellationToken cancellationToken = default);

		/// <summary>
		/// Create a Checkout for a Reader.
		/// This process is asynchronous and the actual transaction may take some time to be stared on the device.
		/// There are some caveats when using this endpoint:
		/// The target device must be online, otherwise checkout won't be accepted
		/// After the checkout is accepted, the system has 60 seconds to start the payment on the target device. During this time, any other checkout for the same device will be rejected.
		/// Note: If the target device is a Solo, it must be in version 3.3.24.3 or higher.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: rdr_3MSAFM23CK82VSTT4BN6RWSQ65
		/// </param>
		/// <param name="readerCheckout"></param>
		/// <returns></returns>
		[Post("/v0.1/merchants/{merchantCode}/readers/{id}/checkout")]
		Task<IApiResponse<ReaderCheckout>> CreateReaderCheckoutAsync([Required] string merchantCode, string id, ReaderCheckoutToCreate readerCheckout, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves a checkout started on a reader.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="checkoutId">The checkout ID.</param>
		[Get("/v0.1/merchants/{merchantCode}/readers/{id}/checkout/{checkoutId}")]
		Task<IApiResponse<ReaderCheckoutDetailsResponse>> GetReaderCheckoutAsync([Required] string merchantCode, string id, string checkoutId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Initiates a payment on a SumUp Go terminal. The client transaction ID in the request is an idempotency key.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="request">Amount, client transaction ID and optional tip and affiliate data.</param>
		[Post("/v0/merchants/{merchantCode}/readers/{id}/go-checkout")]
		Task<IApiResponse<ReaderGoCheckoutResponse>> CreateReaderGoCheckoutAsync([Required] string merchantCode, string id, ReaderGoCheckoutRequest request, CancellationToken cancellationToken = default);

		/// <summary>
		/// Create a Terminate action for a Reader.
		/// It stops the current transaction on the target device.
		/// This process is asynchronous and the actual termination may take some time to be performed on the device.
		/// There are some caveats when using this endpoint:
		/// The target device must be online, otherwise terminate won't be accepted
		/// The action will succeed only if the device is waiting for cardholder action: e.g: waiting for card, waiting for PIN, etc.
		/// There is no confirmation of the termination.
		/// If a transaction is successfully terminated and return_url was provided on Checkout, the transaction status will be sent as failed to the provided URL.
		/// Note: If the target device is a Solo, it must be in version 3.3.28.0 or higher.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: rdr_3MSAFM23CK82VSTT4BN6RWSQ65
		/// </param>
		[Post("/v0.1/merchants/{merchantCode}/readers/{id}/terminate")]
		Task<IApiResponse> CreateReaderTerminateActionAsync([Required] string merchantCode, string id, CancellationToken cancellationToken = default);
	}
}
