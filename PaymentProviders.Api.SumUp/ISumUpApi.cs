namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.Threading.Tasks;
	using Dto;
	using Newtonsoft.Json.Linq;
	using Refit;

	[Headers("Authorization: Bearer")]
	internal interface ISumUpApi
	{
		/// <summary>
		/// Generate a token or a refresh token
		/// </summary>
		/// <param name="clientId">
		/// The client ID of your application that was generated when you registered it.
		/// Example: "fOcmczrYtYMJ7Li5GjMLLcUeC9dN"
		/// </param>
		/// <param name="clientSecret">
		/// The client secret of your application that was generated when you registered it.
		/// Example: "717bd571b54297494cd7a79b491e8f2c1da6189c4cc2d3481380e8366eef539c"
		/// </param>
		/// <param name="grantType">
		/// The authorization code that you received from requesting an authorization code.
		/// Example: "be366ce9fccd0c337d1da29b31d06dd1135ab95401562883"
		/// </param>
		/// <param name="code">
		/// Options:
		/// authorization_code refresh_token
		/// The grant type used for obtaining an access token.
		/// Example: "refresh_token"
		/// </param>
		/// <param name="refreshToken">
		/// A required parameter when generating a refresh token.
		/// Example: "d180031bfe9bac36c336e5746637810272546865e9c9586012f462a56f3fe9af"
		/// </param>
		[Post("/token")]
		Task<IApiResponse<Token>> CreateTokenAsync(
			[Required][AliasAs("client_id")] string clientId,
			[Required][AliasAs("client_secret")] string clientSecret,
			[Required][AliasAs("grant_type")] string grantType,
			[AliasAs("code")] string code = null,
			[AliasAs("refresh_token")] string refreshToken = null);
		
		/// <summary>
		/// Authorize the user and obtain an authorization code.
		/// This method initiates the user authorization process.
		/// </summary>
		/// <param name="clientId">The client ID of your application.</param>
		/// <param name="redirectUri">The redirect URI where the user will be sent after authorization.</param>
		/// <param name="scope">The scope of permissions that you request from the user.</param>
		/// <param name="state">An optional parameter to protect against CSRF attacks.</param>
		/// <returns>The URL to redirect the user to for authorization.</returns>
		[Get("/authorize")]
		Task<IApiResponse<string>> AuthorizeAsync(
			[AliasAs("client_id")] string clientId,
			[AliasAs("redirect_uri")] string redirectUri,
			[AliasAs("scope")] string scope,
			[AliasAs("state")] string state = null);
		
		/// <summary>
		/// Lists created checkout resources according to the applied checkout_reference.
		/// </summary>
		/// <param name="checkoutReference">Filters the list of checkout resources by the unique ID of the checkout.</param>
		[Get("/v0.1/checkouts")]
		Task<IApiResponse<Checkout[]>> ListCheckoutsAsync([AliasAs("checkout_reference")][Required] string checkoutReference);
		
		/// <summary>
		/// Creates a new payment checkout resource. The unique checkout_reference created by this request, is used for further manipulation of the checkout.
		/// For 3DS checkouts, add the redirect_url parameter to your request body schema.
		/// Follow by processing a checkout to charge the provided payment instrument.
		/// </summary>
		[Post("/v0.1/checkouts")]
		Task<IApiResponse<Checkout>> CreateCheckoutAsync(Checkout checkout);
		
		/// <summary>
		/// Deactivates an identified checkout resource. If the checkout has already been processed it can not be deactivated.
		/// </summary>
		/// <param name="id">Checkout id</param>
		[Delete("/v0.1/checkouts/{id}")]
		Task<IApiResponse<Checkout>> DeactivateCheckoutAsync(string id);
		
		/// <summary>
		/// Retrieves an identified checkout resource.
		/// Use this request after processing a checkout to confirm its status and inform the end user respectively.
		/// </summary>
		/// <param name="id">Checkout id</param>
		[Get("/v0.1/checkouts/{id}")]
		Task<IApiResponse<Checkout>> RetrieveCheckoutAsync(string id);

		/// <summary>
		/// Processing a checkout will attempt to charge the provided payment instrument for the amount of the specified checkout resource initiated in the Create a checkout endpoint.
		/// Follow this request with Retrieve a checkout to confirm its status.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="checkout">Details of the payment instrument for processing the checkout.</param>
		[Put("/v0.1/checkouts/{id}")]
		Task<IApiResponse<Checkout>> ProcessCheckoutAsync(string id, CheckoutToProcess checkout);

		/// <summary>
		/// Get the list of available payment methods for checkout
		/// </summary>
		/// <param name="id">Checkout id</param>
		[Get("/v0.1/checkouts/{id}/payment-methods")]
		Task<IApiResponse<CheckoutPaymentMethods>> GetCheckoutPaymentMethodsAsync([Required] string id);
		
		/// <summary>
		/// Get payment methods available for the given merchant to use with a checkout.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="amount">The amount for which the payment methods should be eligible, in major units. Note that currency must also be provided when filtering by amount.</param>
		/// <param name="currency">The currency for which the payment methods should be eligible.</param>
		[Get("/v0.1/merchants/{merchantCode}/payment-methods")]
		Task<IApiResponse<PaymentMethods>> GetAvailablePaymentMethodsAsync([Required]string merchantCode, double amount, string currency);
		
		/// <summary>
		/// Creates a new saved customer resource which you can later manipulate and save payment instruments to.
		/// </summary>
		[Post("/v0.1/customers")]
		Task<IApiResponse<Customer>> CreateCustomerAsync(Customer customer);
		
		/// <summary>
		/// Retrieves an identified saved customer resource through the unique customer_id parameter, generated upon customer creation.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		[Get("/v0.1/customers/{customerId}")]
		Task<IApiResponse<Customer>> RetrieveCustomerAsync(string customerId);

		/// <summary>
		/// Retrieves an identified saved customer resource through the unique customer_id parameter, generated upon customer creation.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="customer"></param>
		[Put("/v0.1/customers/{customerId}")]
		Task<IApiResponse<Customer>> UpdateCustomerAsync(string customerId, Customer customer);
		
		/// <summary>
		/// Lists all payment instrument resources that are saved for an identified customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		[Get("/v0.1/customers/{customerId}/payment-instruments")]
		Task<IApiResponse<PaymentInstrument[]>> ListPaymentInstrumentsAsync(string customerId);

		/// <summary>
		/// Lists all payment instrument resources that are saved for an identified customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="paymentInstrument"></param>
		[Post("/v0.1/customers/{customerId}/payment-instruments")]
		Task<IApiResponse<PaymentInstrument>> CreatePaymentInstrumentAsync(string customerId, PaymentInstrumentToCreate paymentInstrument);

		/// <summary>
		/// Deactivates an identified card payment instrument resource for a customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="token"></param>
		[Delete("/v0.1/customers/{customerId}/payment-instruments/{token}")]
		Task<IApiResponse> DeactivatePaymentInstrumentAsync(string customerId, string token);
		
		/// <summary>
		/// Lists a less detailed history of all transactions associated with the merchant account.
		/// </summary>
		/// <param name="startDate">Start date (in ISO8601 format).</param>
		/// <param name="endDate">End date (in ISO8601 format).</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit"></param>
		/// <param name="order">Possible values: [desc, asc]</param>
		/// <returns></returns>
		[Get("/v0.1/me/financials/transactions")]
		Task<IApiResponse<FinancialTransaction[]>> ListFinancialTransactionsAsync(
			[AliasAs("start_date")] [Query(Format = "yyyy-MM-dd")] [Required] DateTime startDate, 
			[AliasAs("end_date")] [Query(Format = "yyyy-MM-dd")] [Required] DateTime endDate,
			ExportFormat? format = null, int? limit = null, SortOrder? order = null);
		
		/// <summary>
		/// Retrieves the full details of an identified transaction.
		/// The transaction resource is identified by a query parameter and one of following parameters is required:
		/// id, internal_id, transaction_code, foreign_transaction_id, client_transaction_id
		/// </summary>
		/// <param name="id">Retrieves the transaction resource with the specified transaction ID (the id parameter in the transaction resource).</param>
		/// <param name="internalId">Retrieves the transaction resource with the specified internal transaction ID (the internal_id parameter in the transaction resource).</param>
		/// <param name="transactionCode">Retrieves the transaction resource with the specified transaction code.</param>
		/// <param name="foreignTransactionId"></param>
		/// <param name="clientTransactionId"></param>
		/// <returns></returns>
		[Get("/v0.1/me/transactions")]
		Task<IApiResponse<Transaction>> RetrieveTransactionAsync(string? id = null,
			[AliasAs("internal_id")] string? internalId = null,
			[AliasAs("transaction_code")] string? transactionCode = null,
			[AliasAs("foreign_transaction_id")] string? foreignTransactionId = null,
			[AliasAs("client_transaction_id")] string? clientTransactionId = null);
		
		/// <summary>
		/// Lists detailed history of all transactions associated with the merchant account.
		/// </summary>
		/// <param name="order">
		/// Specifies the order in which the returned results are displayed.
		/// Possible values: [ascending, descending]
		/// Default value: ascending
		/// </param>
		/// <param name="limit">Specifies the maximum number of results per page. Value must be a positive integer and if not specified, will return 10 results.</param>
		/// <param name="users">Filters the returned results by user email.</param>
		/// <param name="statuses">
		/// Filters the returned results by the specified list of final statuses of the transactions.
		/// Possible values: [SUCCESSFUL, CANCELLED, FAILED, REFUNDED, CHARGE_BACK]
		/// </param>
		/// <param name="types">
		/// Filters the returned results by the specified list of transaction types.
		/// Possible values: [PAYMENT, REFUND, CHARGE_BACK]
		/// </param>
		/// <param name="transactionCode">Retrieves the transaction resource with the specified transaction code.</param>
		/// <param name="paymentTypes">
		/// Filters the returned results by the specified list of payment types used for the transactions.
		/// Possible values: [CASH, POS, ECOM, BALANCE, MOTO, BOLETO, UNKNOWN]
		/// </param>
		/// <param name="changesSince">Filters the results by the latest modification time of resources and returns only transactions that are modified at or after the specified timestamp (in ISO8601 format).</param>
		/// <param name="newestTime">Filters the results by the creation time of resources and returns only transactions that are created before the specified timestamp (in ISO8601 format).</param>
		/// <param name="newestRef">Filters the results by the reference ID of transaciton events and returns only transactions with events whose IDs are smaller than the specified value. This parameters supersedes the newest_time parameter (if both are provided in the request).</param>
		/// <param name="oldestTime">Filters the results by the creation time of resources and returns only transactions that are created at or after the specified timestamp (in ISO8601 format).</param>
		/// <param name="oldestRef">Filters the results by the reference ID of transaciton events and returns only transactions with events whose IDs are greater than the specified value. This parameters supersedes the oldest_time parameter (if both are provided in the request).</param>
		/// <returns></returns>
		[Get("/v0.1/me/transactions/history")]
		Task<IApiResponse<TransactionsHistory>> ListTransactionsAsync(
			SortOrder order = SortOrder.Asc,
			int? limit = null,
			string[]? users = null,
			string[]? statuses = null,
			string[]? types = null,
			[AliasAs("transaction_code")] string? transactionCode = null,
			[AliasAs("payment_types")] string[]? paymentTypes = null,
			[AliasAs("changes_since")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? changesSince = null,
			[AliasAs("newest_time")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? newestTime = null,
			[AliasAs("newest_ref")] string? newestRef = null,
			[AliasAs("oldest_time")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? oldestTime = null,
			[AliasAs("oldest_ref")] string? oldestRef = null);
		
		/// <summary>
		/// Lists ordered payouts for the merchant account.
		/// </summary>
		/// <param name="startDate">Start date (in ISO8601 format).</param>
		/// <param name="endDate">End date (in ISO8601 format).</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit"></param>
		/// <param name="order">Possible values: [desc, asc]</param>
		/// <returns></returns>
		[Get("/v0.1/me/financials/payouts")]
		Task<IApiResponse<Payout[]>> ListPayoutsAsync(
			[AliasAs("start_date")] [Query(Format = "yyyy-MM-dd")] [Required] DateTime startDate, 
			[AliasAs("end_date")] [Query(Format = "yyyy-MM-dd")] [Required] DateTime endDate,
			ExportFormat? format = null, int? limit = null, SortOrder? order = null);
		
		/// <summary>
		/// Refunds an identified transaction either in full or partially.
		/// </summary>
		/// <param name="transactionId">Transaction id</param>
		/// <param name="amount">
		///     Amount to be refunded. Eligible amount can't exceed the amount of the transaction and varies based on country and currency.
		///     If you do not specify a value, the system performs a full refund of the transaction.
		/// </param>
		[Post("/v0.1/me/refund/{transactionId}")]
		Task<IApiResponse> RefundTransactionAsync(string transactionId, double amount);
		
		/// <summary>
		/// Retrieves receipt specific data for a transaction.
		/// </summary>
		/// <param name="id">SumUp unique transaction ID or transaction code, e.g. TS7HDYLSKD.</param>
		/// <param name="mid">Merchant code.</param>
		/// <param name="transactionEventId">The ID of the transaction event (refund).</param>
		[Get("/v0.1/receipts/{id}")]
		Task<IApiResponse<Receipt>> RetrieveReceiptDetailsAsync([Required]string id, [Required][Query]string mid, [AliasAs("tx_event_id")][Query]long? transactionEventId);
		
		/// <summary>
		/// Retrieve a profile
		/// </summary>
		[Get("/v0.1/me")]
		Task<IApiResponse<MyAccount>> RetrieveAccountAsync();
		
		/// <summary>
		/// Retrieve a merchant profile
		/// </summary>
		[Get("/v0.1/me/merchant-profile")]
		Task<IApiResponse<MerchantProfile>> RetrieveMerchantProfileAsync();
		
		/// <summary>
		/// Retrieve a personal profile.
		/// </summary>
		[Get("/v0.1/me/personal-profile")]
		Task<IApiResponse<PersonalProfile>> RetrievePersonalProfileAsync();
		
		/// <summary>
		/// Retrieves merchant settings.
		/// </summary>
		[Get("/v0.1/me/merchant-profile/settings")]
		Task<IApiResponse<Settings>> ListSettingsAsync();
		
		/// <summary>
		/// Retrieves bank accounts of the merchant.
		/// </summary>
		/// <param name="primary">The true value will return only the primary bank account (the one used for settlements).</param>
		[Get("/v0.1/me/merchant-profile/bank-accounts")]
		Task<IApiResponse<BankAccount[]>> ListBankAccountsAsync([Query]bool? primary);
		
		/// <summary>
		/// Retrieves Doing Business As profile.
		/// </summary>
		[Get("/v0.1/me/merchant-profile/doing-business-as")]
		Task<IApiResponse<DoingBusinessAs>> RetrieveDbaAsync();
		
		/// <summary>
		/// List subaccounts
		/// </summary>
		[Obsolete("Deprecated")]
		[Get("/v0.1/me/accounts")]
		Task<IApiResponse<SubAccount[]>> ListSubAccountsAsync();
		
		/// <summary>
		/// Create a subaccount
		/// </summary>
		/// <param name="username">Username of the new account. Must be a valid email address</param>
		/// <param name="password">Password</param>
		[Post("/v0.1/me/accounts")]
		[Obsolete("Deprecated")]
		Task<IApiResponse<SubAccount>> CreateSubAccountAsync(string username, string password);
		
		/// <summary>
		/// Deactivate a subaccount
		/// </summary>
		/// <param name="operatorCode">Operator code</param>
		[Obsolete("Deprecated")]
		[Delete("/v0.1/me/accounts/{operatorCode}")]
		Task<IApiResponse<SubAccount>> DeactivateSubAccountAsync([Required]string operatorCode);
		
		/// <summary>
		/// Update a subaccount
		/// </summary>
		/// <param name="username">Username of the new account. Must be a valid email address</param>
		/// <param name="password">Password</param>
		/// <param name="operatorCode">Operator code</param>
		[Obsolete("Deprecated")]
		[Put("/v0.1/me/accounts/{operatorCode}")]
		Task<IApiResponse<SubAccount>> UpdateSubAccountAsync([Required]string operatorCode, string username, string password);

		/// <summary>
		/// Returns paginated list of API keys.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="offset"></param>
		/// <param name="limit"></param>
		[Get("/v0.1/merchants/{merchantCode}/api-keys")]
		Task<IApiResponse<ApiKeys>> ListApiKeysAsync([Required] string merchantCode, int offset, int limit);
		
		/// <summary>
		/// Creates a new API key for the user.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="apiKey"></param>
		[Post("/v0.1/merchants/{merchantCode}/api-keys")]
		Task<IApiResponse<ApiKey>> CreateApiKeysAsync([Required]string merchantCode, ApiKeyToCreate apiKey);

		/// <summary>
		/// Gets an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/api-keys/{keyId}")]
		Task<IApiResponse<ApiKey>> RetrieveApiKeysAsync([Required] string merchantCode, [Required] string keyId);
		
		/// <summary>
		/// Updates an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		/// <param name="apiKey"></param>
		[Put("/v0.1/merchants/{merchantCode}/api-keys/{keyId}")]
		Task<IApiResponse> UpdateApiKeysAsync([Required]string merchantCode, [Required] string keyId, ApiKey apiKey);
		
		/// <summary>
		/// Revokes an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		[Delete("/v0.1/merchants/{merchantCode}/api-keys/{keyId}")]
		Task<IApiResponse> RevokeApiKeysAsync([Required] string merchantCode, [Required] string keyId);
		
		/// <summary>
		/// List collections.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/collections")]
		Task<IApiResponse<dynamic>> ListCollectionsAsync([Required] string merchantCode);

		/// <summary>
		/// Updates a Collection.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: 123e4567-e89b-12d3-a456-426614174000
		/// </param>
		/// <param name="collection"></param>
		[Patch("/v0.1/merchants/{merchantCode}/collections/{id}")]
		Task<IApiResponse> UpdateCollectionAsync([Required] string merchantCode, [Required] string id, Collection collection);

		/// <summary>
		/// Uploads a new file associated with a merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="file">
		/// </param>
		[Multipart]
		[Post("/v0.1/merchants/{merchantCode}/files")]
		Task<IApiResponse> UploadFileAsync([Required] string merchantCode, [AliasAs("file")] StreamPart file);

		/// <summary>
		/// Lists merchant members with their roles and permissions.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="offset"></param>
		/// <param name="limit">Example: 10</param>
		/// <param name="email"></param>
		/// <param name="status"></param>
		/// <param name="roles">Example: role_employee role_accountant</param>
		[Get("/v0.1/merchants/{merchantCode}/members")]
		Task<IApiResponse<Members>> ListMembersAsync([Required] string merchantCode, int offset, int limit,
			string? email, string? status, string[]? roles);

		/// <summary>
		/// Add member to merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="member"></param>
		[Post("/v0.1/merchants/{merchantCode}/members")]
		Task<IApiResponse<Member>> AddMemberToMerchantAsync([Required] string merchantCode, MemberToCreate member);
		
		/// <summary>
		/// Returns merchant member details.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/members/{id}")]
		Task<IApiResponse<Member>> GetMerchantMemberAsync([Required] string merchantCode, string id);
		
		/// <summary>
		/// Update assigned roles of the member.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP 
		/// </param>
		/// <param name="member"></param>
		[Put("/v0.1/merchants/{merchantCode}/members/{id}")]
		Task<IApiResponse<Member>> UpdateMerchantMemberAsync([Required] string merchantCode, string id, MemberToUpdate member);
		
		/// <summary>
		/// Deletes member by ID.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP  
		/// </param>
		[Delete("/v0.1/merchants/{merchantCode}/members/{id}")]
		Task<IApiResponse> DeleteMerchantMemberAsync([Required] string merchantCode, string id);
		
		/// <summary>
		/// Returns list of all readers of the merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/readers")]
		Task<IApiResponse<Readers>> ListReadersAsync([Required] string merchantCode);
		
		/// <summary>
		/// Create a new reader linked to the merchant account.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="reader"></param>
		[Post("/v0.1/merchants/{merchantCode}/readers")]
		Task<IApiResponse<Reader>> CreateReaderAsync([Required] string merchantCode, ReaderToCreate reader);
		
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
		Task<IApiResponse<Reader>> RetrieveReaderAsync([Required] string merchantCode, string id);
		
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
		Task<IApiResponse<Reader>> UpdateReaderAsync([Required] string merchantCode, string id, ReaderToUpdate reader);
		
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
		Task<IApiResponse> DeleteReaderAsync([Required] string merchantCode, string id); 
		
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
		Task<IApiResponse<ReaderCheckout>> CreateReaderCheckoutAsync([Required] string merchantCode, string id, ReaderCheckoutToCreate readerCheckout);
		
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
		Task<IApiResponse> CreateReaderTerminateActionAsync([Required] string merchantCode, string id);
		
		/// <summary>
		/// Updates the amount, currency, description, reference, expiration or customer of an existing checkout. Only the supplied fields are changed.
		/// This request does not charge a payment instrument: process the checkout separately to attempt a payment.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="checkout">The fields to change.</param>
		[Patch("/v0.1/checkouts/{id}")]
		Task<IApiResponse<Checkout>> UpdateCheckoutAsync(string id, CheckoutUpdate checkout);

		/// <summary>
		/// Creates an Apple Pay merchant session for a checkout.
		/// Call it after the customer selects Apple Pay and before completing merchant validation in the browser.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="request">The registered domain and the Apple Pay validation URL.</param>
		/// <returns>The Apple Pay session object to pass to Apple's JavaScript API.</returns>
		[Put("/v0.2/checkouts/{id}/apple-pay-session")]
		Task<IApiResponse<JObject>> CreateApplePaySessionAsync(string id, ApplePaySessionRequest request);

		/// <summary>
		/// Refunds a transaction identified by its SumUp transaction ID, in full or partially.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="transactionId">Unique identifier of the transaction.</param>
		/// <param name="request">Optional amount for a partial refund. Pass null for a full refund.</param>
		[Post("/v1.0/merchants/{merchantCode}/payments/{transactionId}/refunds")]
		Task<IApiResponse> RefundPaymentAsync([Required] string merchantCode, [Required] string transactionId, [Body] RefundRequest? request = null);

		/// <summary>
		/// Retrieves the full details of an identified transaction.
		/// One of id, transactionCode, foreignTransactionId or clientTransactionId is required.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The transaction ID.</param>
		/// <param name="transactionCode">The transaction code.</param>
		/// <param name="foreignTransactionId">External transaction identifier supplied by the client.</param>
		/// <param name="clientTransactionId">Client-supplied identifier of the transaction.</param>
		[Get("/v2.1/merchants/{merchantCode}/transactions")]
		Task<IApiResponse<Transaction>> GetTransactionAsync([Required] string merchantCode,
			string? id = null,
			[AliasAs("transaction_code")] string? transactionCode = null,
			[AliasAs("foreign_transaction_id")] string? foreignTransactionId = null,
			[AliasAs("client_transaction_id")] string? clientTransactionId = null);

		/// <summary>
		/// Lists the transaction history of the merchant, with optional filters.
		/// Use the query string of a returned pagination link (the Links property) to request another page.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="order">Sort direction. Default: ascending.</param>
		/// <param name="limit">Maximum number of transactions per page. Default: 10.</param>
		/// <param name="users">Filters by user email.</param>
		/// <param name="statuses">Filters by final status, for example SUCCESSFUL or REFUNDED.</param>
		/// <param name="types">Filters by transaction type: PAYMENT, REFUND, CHARGE_BACK.</param>
		/// <param name="paymentTypes">Filters by payment type, for example ECOM or POS.</param>
		/// <param name="entryModes">Filters by entry mode.</param>
		/// <param name="transactionCode">Retrieves the transaction with the specified transaction code.</param>
		/// <param name="changesSince">Returns only transactions modified at or after the timestamp.</param>
		/// <param name="newestTime">Returns only transactions created before the timestamp.</param>
		/// <param name="newestRef">Pagination reference: returns results before it. Use the value from a pagination link.</param>
		/// <param name="oldestTime">Returns only transactions created at or after the timestamp.</param>
		/// <param name="oldestRef">Pagination reference: returns results after it. Use the value from a pagination link.</param>
		[Get("/v2.1/merchants/{merchantCode}/transactions/history")]
		Task<IApiResponse<TransactionsHistory>> ListTransactionsHistoryAsync([Required] string merchantCode,
			HistoryOrder? order = null,
			int? limit = null,
			[AliasAs("users[]")][Query(CollectionFormat.Multi)] string[]? users = null,
			[AliasAs("statuses[]")][Query(CollectionFormat.Multi)] string[]? statuses = null,
			[AliasAs("types[]")][Query(CollectionFormat.Multi)] string[]? types = null,
			[AliasAs("payment_types[]")][Query(CollectionFormat.Multi)] string[]? paymentTypes = null,
			[AliasAs("entry_modes[]")][Query(CollectionFormat.Multi)] string[]? entryModes = null,
			[AliasAs("transaction_code")] string? transactionCode = null,
			[AliasAs("changes_since")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? changesSince = null,
			[AliasAs("newest_time")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? newestTime = null,
			[AliasAs("newest_ref")] string? newestRef = null,
			[AliasAs("oldest_time")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? oldestTime = null,
			[AliasAs("oldest_ref")] string? oldestRef = null);

		/// <summary>
		/// Lists payout and payout-deduction records of the merchant within a date range.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="startDate">Start date, inclusive.</param>
		/// <param name="endDate">End date, inclusive. Must be greater than or equal to the start date.</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit">Maximum number of payout records to return.</param>
		/// <param name="order">Possible values: [desc, asc]</param>
		[Get("/v1.0/merchants/{merchantCode}/payouts")]
		Task<IApiResponse<Payout[]>> ListMerchantPayoutsAsync([Required] string merchantCode,
			[AliasAs("start_date")][Query(Format = "yyyy-MM-dd")] DateTime startDate,
			[AliasAs("end_date")][Query(Format = "yyyy-MM-dd")] DateTime endDate,
			ExportFormat? format = null, int? limit = null, SortOrder? order = null);

		/// <summary>
		/// Retrieves structured receipt data for a transaction.
		/// </summary>
		/// <param name="transactionId">SumUp unique transaction ID or transaction code, e.g. TS7HDYLSKD.</param>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="transactionEventId">Includes a specific transaction event, such as a refund, on the receipt.</param>
		[Get("/v1.1/receipts/{transactionId}")]
		Task<IApiResponse<Receipt>> GetReceiptAsync([Required] string transactionId,
			[Required][AliasAs("mid")][Query] string merchantCode,
			[AliasAs("tx_event_id")][Query] long? transactionEventId = null);

		/// <summary>
		/// Initiates a payment on a SumUp Go terminal. The client transaction ID in the request is an idempotency key.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="request">Amount, client transaction ID and optional tip and affiliate data.</param>
		[Post("/v0/merchants/{merchantCode}/readers/{id}/go-checkout")]
		Task<IApiResponse<ReaderGoCheckoutResponse>> CreateReaderGoCheckoutAsync([Required] string merchantCode, string id, ReaderGoCheckoutRequest request);

		/// <summary>
		/// Provides the last known status of a reader: its screen state, battery, connectivity and firmware.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		[Get("/v0.1/merchants/{merchantCode}/readers/{id}/status")]
		Task<IApiResponse<ReaderStatusResponse>> GetReaderStatusAsync([Required] string merchantCode, string id);

		/// <summary>
		/// Returns the menu lock settings of a Solo reader. For an offline reader, the last saved settings are returned.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		[Get("/v0.1/merchants/{merchantCode}/readers/{id}/settings")]
		Task<IApiResponse<ReaderSettingsResponse>> GetReaderSettingsAsync([Required] string merchantCode, string id);

		/// <summary>
		/// Updates the menu lock settings of a Solo reader. The reader must be online.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="settings">Include at least one of the menu lock fields.</param>
		[Patch("/v0.1/merchants/{merchantCode}/readers/{id}/settings")]
		Task<IApiResponse<ReaderSettingsUpdateResponse>> UpdateReaderSettingsAsync([Required] string merchantCode, string id, ReaderSettingsToUpdate settings);

		/// <summary>
		/// Retrieves a checkout started on a reader.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="checkoutId">The checkout ID.</param>
		[Get("/v0.1/merchants/{merchantCode}/readers/{id}/checkout/{checkoutId}")]
		Task<IApiResponse<ReaderCheckoutDetailsResponse>> GetReaderCheckoutAsync([Required] string merchantCode, string id, string checkoutId);

		// ── Merchants, memberships, roles, tokens and sales ──

		/// <summary>
		/// Retrieves a merchant (v1).
		/// </summary>
		[Get("/v1/merchants/{merchantCode}")]
		Task<IApiResponse<MerchantDetails>> GetMerchantAsync(string merchantCode);

		/// <summary>
		/// Lists persons associated with a merchant.
		/// </summary>
		[Get("/v1/merchants/{merchantCode}/persons")]
		Task<IApiResponse<MerchantPersons>> ListMerchantPersonsAsync(string merchantCode);

		/// <summary>
		/// Retrieves a person associated with a merchant.
		/// </summary>
		[Get("/v1/merchants/{merchantCode}/persons/{personId}")]
		Task<IApiResponse<MerchantPerson>> GetMerchantPersonAsync(string merchantCode, string personId);

		/// <summary>
		/// Lists memberships of the authenticated user.
		/// </summary>
		[Get("/v0.1/memberships")]
		Task<IApiResponse<Memberships>> ListMembershipsAsync(int? offset = null, int? limit = null, string? kind = null, string? status = null, [AliasAs("resource.type")] string? resourceType = null, [AliasAs("resource.attributes.sandbox")] string? resourceSandbox = null, [AliasAs("resource.name")] string? resourceName = null, [AliasAs("resource.id")] string? resourceId = null, [AliasAs("resource.parent.id")] string? resourceParentId = null, [AliasAs("resource.parent.type")] string? resourceParentType = null, [Query(CollectionFormat.Multi)] string[]? roles = null);

		/// <summary>
		/// Lists roles of a merchant.
		/// </summary>
		[Get("/v0.1/merchants/{merchantCode}/roles")]
		Task<IApiResponse<Roles>> ListRolesAsync(string merchantCode);

		/// <summary>
		/// Creates a custom role.
		/// </summary>
		[Post("/v0.1/merchants/{merchantCode}/roles")]
		Task<IApiResponse<Role>> CreateRoleAsync(string merchantCode, RoleToCreate role);

		/// <summary>
		/// Retrieves a role.
		/// </summary>
		[Get("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse<Role>> GetRoleAsync(string merchantCode, string roleId);

		/// <summary>
		/// Updates a custom role.
		/// </summary>
		[Patch("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse<Role>> UpdateRoleAsync(string merchantCode, string roleId, RoleToUpdate role);

		/// <summary>
		/// Deletes a custom role.
		/// </summary>
		[Delete("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse> DeleteRoleAsync(string merchantCode, string roleId);

		/// <summary>
		/// Creates a short-lived merchant token for the given actions.
		/// </summary>
		[Post("/v0.1/merchants/{merchantCode}/tokens")]
		Task<IApiResponse<Token>> CreateMerchantTokenAsync(string merchantCode, MerchantTokenRequest request);

		/// <summary>
		/// Lists sales of a merchant, one page at a time.
		/// </summary>
		[Get("/v1.0/merchants/{merchantCode}/sales")]
		Task<IApiResponse<SalePage>> ListSalesAsync(string merchantCode, [AliasAs("pagination_token")] string? paginationToken = null, [AliasAs("pagination_limit")] int? paginationLimit = null);

		/// <summary>
		/// Retrieves a sale.
		/// </summary>
		[Get("/v1.0/merchants/{merchantCode}/sales/{saleId}")]
		Task<IApiResponse<Sale>> GetSaleAsync(string merchantCode, string saleId);

		/// <summary>
		/// Searches sales by date, status and channel.
		/// </summary>
		[Post("/v1.0/merchants/{merchantCode}/sales/search")]
		Task<IApiResponse<SaleSearchResponse>> SearchSalesAsync(string merchantCode, SaleSearchRequest request);
	}
}