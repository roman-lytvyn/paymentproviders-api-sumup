namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.IO;
	using System.Threading.Tasks;
	using Dto;
	using Newtonsoft.Json.Linq;
	using Refit;

	public interface ISumUpApiClient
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
		Task<SumUpApiResponse<Token>> CreateTokenAsync([Required] string clientId, [Required] string clientSecret,
			[Required] string grantType, string code = null, string refreshToken = null);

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
		Task<SumUpApiResponse<string>> AuthorizeAsync(string clientId, string redirectUri, string scope,
			string state = null);
		
		/// <summary>
		/// Returns user account information.
		/// </summary>
		Task<SumUpApiResponse<MyAccount>> RetrieveAccountAsync();
		
		/// <summary>
		/// Retrieves personal profile data.
		/// </summary>
		Task<SumUpApiResponse<PersonalProfile>> RetrievePersonalProfileAsync();
		
		/// <summary>
		/// Retrieves merchant profile data.
		/// </summary>
		[Obsolete("The /v0.1/me/merchant-profile endpoint is replaced by /v1/merchants/{merchant_code}. Use GetMerchantAsync instead.")]
		Task<SumUpApiResponse<MerchantProfile>> RetrieveMerchantProfileAsync();
		
		/// <summary>
		/// Retrieves bank accounts of the merchant.
		/// </summary>
		/// <param name="primary">The true value will return only the primary bank account (the one used for settlements).</param>
		Task<SumUpApiResponse<BankAccount[]>> ListBankAccountsAsync(bool? primary);
		
		/// <summary>
		/// Retrieves Doing Business As profile.
		/// </summary>
		Task<SumUpApiResponse<DoingBusinessAs>> RetrieveDbaAsync();
		
		/// <summary>
		/// Retrieves merchant settings.
		/// </summary>
		Task<SumUpApiResponse<Settings>> ListSettingsAsync();
		
		/// <summary>
		/// List subaccounts
		/// </summary>
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use ListMembersAsync instead.")]
		Task<SumUpApiResponse<SubAccount[]>> ListSubAccountsAsync();
		
		/// <summary>
		/// Create a subaccount
		/// </summary>
		/// <param name="username">Username of the new account. Must be a valid email address</param>
		/// <param name="password">Password</param>
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use AddMemberToMerchantAsync instead.")]
		Task<SumUpApiResponse<SubAccount>> CreateSubAccountAsync(string username, string password);
		
		/// <summary>
		/// Deactivate a subaccount
		/// </summary>
		/// <param name="operatorCode">Operator code</param>
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use DeleteMerchantMemberAsync instead.")]
		Task<SumUpApiResponse<SubAccount>> DeactivateSubAccountAsync([Required]string operatorCode);
		
		/// <summary>
		/// Update a subaccount
		/// </summary>
		/// <param name="username">Username of the new account. Must be a valid email address</param>
		/// <param name="password">Password</param>
		/// <param name="operatorCode">Operator code</param>
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use UpdateMerchantMemberAsync instead.")]
		Task<SumUpApiResponse<SubAccount>> UpdateSubAccountAsync([Required]string operatorCode, string username, string password);
		/// <summary>
		/// Lists created checkout resources according to the applied checkout_reference.
		/// </summary>
		/// <param name="checkoutReference">Filters the list of checkout resources by the unique ID of the checkout.</param>
		Task<SumUpApiResponse<Checkout[]>> ListCheckoutsAsync([Required] string checkoutReference);
		
		/// <summary>
		/// Creates a new payment checkout resource. The unique checkout_reference created by this request, is used for further manipulation of the checkout.
		/// For 3DS checkouts, add the redirect_url parameter to your request body schema.
		/// Follow by processing a checkout to charge the provided payment instrument.
		/// </summary>
		Task<SumUpApiResponse<Checkout>> CreateCheckoutAsync(Checkout checkout);
		
		/// <summary>
		/// Deactivates an identified checkout resource. If the checkout has already been processed it can not be deactivated.
		/// </summary>
		/// <param name="id">Checkout id</param>
		Task<SumUpApiResponse<Checkout>> DeactivateCheckoutAsync(string id);
		
		/// <summary>
		/// Retrieves an identified checkout resource.
		/// Use this request after processing a checkout to confirm its status and inform the end user respectively.
		/// </summary>
		/// <param name="id">Checkout id</param>
		Task<SumUpApiResponse<Checkout>> RetrieveCheckoutAsync(string id);

		/// <summary>
		/// Processing a checkout will attempt to charge the provided payment instrument for the amount of the specified checkout resource initiated in the Create a checkout endpoint.
		/// Follow this request with Retrieve a checkout to confirm its status.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="checkout">Details of the payment instrument for processing the checkout.</param>
		Task<SumUpApiResponse<Checkout>> ProcessCheckoutAsync(string id, CheckoutToProcess checkout);

		/// <summary>
		/// Get the list of available payment methods for checkout
		/// </summary>
		/// <param name="id">Checkout id</param>
		[Obsolete("Not part of the current SumUp API description. Use GetAvailablePaymentMethodsAsync instead.")]
		Task<SumUpApiResponse<CheckoutPaymentMethods>> GetCheckoutPaymentMethodsAsync([Required] string id);
		
		/// <summary>
		/// Get payment methods available for the given merchant to use with a checkout.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="amount">The amount for which the payment methods should be eligible, in major units. Note that currency must also be provided when filtering by amount.</param>
		/// <param name="currency">The currency for which the payment methods should be eligible.</param>
		Task<SumUpApiResponse<PaymentMethods>> GetAvailablePaymentMethodsAsync([Required]string merchantCode, double amount, string currency);
		
		/// <summary>
		/// Creates a new saved customer resource which you can later manipulate and save payment instruments to.
		/// </summary>
		Task<SumUpApiResponse<Customer>> CreateCustomerAsync(Customer customer);
		
		/// <summary>
		/// Retrieves an identified saved customer resource through the unique customer_id parameter, generated upon customer creation.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		Task<SumUpApiResponse<Customer>> RetrieveCustomerAsync(string customerId);

		/// <summary>
		/// Retrieves an identified saved customer resource through the unique customer_id parameter, generated upon customer creation.
		/// </summary>
		/// <param name="customer"></param>
		Task<SumUpApiResponse<Customer>> UpdateCustomerAsync(Customer customer);
		
		/// <summary>
		/// Lists all payment instrument resources that are saved for an identified customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		Task<SumUpApiResponse<PaymentInstrument[]>> ListPaymentInstrumentsAsync(string customerId);

		/// <summary>
		/// Lists all payment instrument resources that are saved for an identified customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="paymentInstrument"></param>
		[Obsolete("Not part of the current SumUp API description. Payment instruments are created by processing a checkout.")]
		Task<SumUpApiResponse<PaymentInstrument>> CreatePaymentInstrumentAsync(string customerId, PaymentInstrumentToCreate paymentInstrument);

		/// <summary>
		/// Deactivates an identified card payment instrument resource for a customer.
		/// </summary>
		/// <param name="customerId">Customer id</param>
		/// <param name="token"></param>
		Task<SumUpApiResponse> DeactivatePaymentInstrumentAsync(string customerId, string token);

		/// <summary>
		/// Lists ordered payouts for the merchant account.
		/// </summary>
		/// <param name="startDate">Start date (in ISO8601 format).</param>
		/// <param name="endDate">End date (in ISO8601 format).</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit"></param>
		/// <param name="order">Possible values: [desc, asc]</param>
		[Obsolete("The /v0.1/me/financials/payouts endpoint is replaced by a merchant-scoped one. Use ListMerchantPayoutsAsync instead.")]
		Task<SumUpApiResponse<Payout[]>> ListPayoutsAsync([Required] DateTime startDate, [Required] DateTime endDate,
			ExportFormat? format = null, int? limit = null, SortOrder? order = null);
		
		/// <summary>
		/// Retrieves receipt specific data for a transaction.
		/// </summary>
		/// <param name="id">SumUp unique transaction ID or transaction code, e.g. TS7HDYLSKD.</param>
		/// <param name="mid">Merchant code.</param>
		/// <param name="transactionEventId">The ID of the transaction event (refund).</param>
		[Obsolete("The /v0.1/receipts endpoint is replaced by /v1.1/receipts. Use GetReceiptAsync instead.")]
		Task<SumUpApiResponse<Receipt>> RetrieveReceiptDetailsAsync([Required]string id, [Required]string mid, long? transactionEventId);
		
		/// <summary>
		/// Refunds an identified transaction either in full or partially.
		/// </summary>
		/// <param name="transactionId">Transaction id</param>
		/// <param name="amount">
		///     Amount to be refunded. Eligible amount can't exceed the amount of the transaction and varies based on country and currency.
		///     If you do not specify a value, the system performs a full refund of the transaction.
		/// </param>
		[Obsolete("The /v0.1/me/refund endpoint is replaced by a merchant-scoped one. Use RefundPaymentAsync instead.")]
		Task<SumUpApiResponse> RefundTransactionAsync(string transactionId, double amount);

		/// <summary>
		/// Lists a less detailed history of all transactions associated with the merchant account.
		/// </summary>
		/// <param name="startDate">Start date (in ISO8601 format).</param>
		/// <param name="endDate">End date (in ISO8601 format).</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit"></param>
		/// <param name="order">Possible values: [desc, asc]</param>
		[Obsolete("Not part of the current SumUp API description. Use ListTransactionsHistoryAsync instead.")]
		Task<SumUpApiResponse<FinancialTransaction[]>> ListFinancialTransactionsAsync([Required] DateTime startDate,
			[Required] DateTime endDate, ExportFormat? format = null, int? limit = null, SortOrder? order = null);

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
		[Obsolete("The /v0.1/me/transactions endpoint is replaced by a merchant-scoped one. Use GetTransactionAsync instead.")]
		Task<SumUpApiResponse<Transaction>> RetrieveTransactionAsync(string? id = null, string? internalId = null,
			string? transactionCode = null, string? foreignTransactionId = null, string? clientTransactionId = null);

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
		[Obsolete("The /v0.1/me/transactions/history endpoint is replaced by a merchant-scoped one. Use ListTransactionsHistoryAsync instead.")]
		Task<SumUpApiResponse<TransactionsHistory>> ListTransactionsAsync(SortOrder order = SortOrder.Asc,
			int? limit = null, string[]? users = null, string[]? statuses = null, string[]? types = null,
			string? transactionCode = null, string[]? paymentTypes = null, DateTime? changesSince = null,
			DateTime? newestTime = null, string? newestRef = null, DateTime? oldestTime = null,
			string? oldestRef = null);

		/// <summary>
		/// Returns paginated list of API keys.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="offset"></param>
		/// <param name="limit"></param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse<ApiKeys>> ListApiKeysAsync([Required]string merchantCode, int offset, int limit);

		/// <summary>
		/// Creates a new API key for the user.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="apiKey"></param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse<ApiKey>> CreateApiKeysAsync([Required]string merchantCode, ApiKeyToCreate apiKey);

		/// <summary>
		/// Gets an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse<ApiKey>> RetrieveApiKeysAsync([Required]string merchantCode, [Required]string keyId);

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
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse> UpdateApiKeysAsync([Required]string merchantCode, [Required]string keyId, ApiKey apiKey);

		/// <summary>
		/// Revokes an API key.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="keyId">
		/// Example: sup_pk_1tpmgSzNUHMkxZD1Kz2hdQorZAav6AcZ9
		/// </param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse> RevokeApiKeysAsync([Required]string merchantCode, [Required]string keyId);
		
		/// <summary>
		/// List collections.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse<dynamic>> ListCollectionsAsync([Required]string merchantCode);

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
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse> UpdateCollectionAsync([Required]string merchantCode, [Required]string id, Collection collection);
		
		/// <summary>
		/// Uploads a new file associated with a merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="file"></param>
		/// <param name="fileName"></param>
		/// <param name="contentType"></param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse> UploadFileAsync(string merchantCode, Stream file, string fileName,
			string? contentType = null);
		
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
		Task<SumUpApiResponse<Members>> ListMembersAsync([Required] string merchantCode, int offset, int limit,
			string? email, string? status, string[]? roles);

		/// <summary>
		/// Add member to merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="member"></param>
		Task<SumUpApiResponse<Member>> AddMemberToMerchantAsync([Required] string merchantCode, MemberToCreate member);
		
		/// <summary>
		/// Returns merchant member details.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP
		/// </param>
		Task<SumUpApiResponse<Member>> GetMerchantMemberAsync([Required] string merchantCode, [Required]string id);
		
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
		Task<SumUpApiResponse<Member>> UpdateMerchantMemberAsync([Required] string merchantCode, [Required]string id, MemberToUpdate member);
		
		/// <summary>
		/// Deletes member by ID.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP  
		/// </param>
		Task<SumUpApiResponse> DeleteMerchantMemberAsync([Required] string merchantCode, [Required]string id);
		
		/// <summary>
		/// Returns list of all readers of the merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		Task<SumUpApiResponse<Readers>> ListReadersAsync([Required] string merchantCode);
		
		/// <summary>
		/// Create a new reader linked to the merchant account.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="reader"></param>
		Task<SumUpApiResponse<Reader>> CreateReaderAsync([Required] string merchantCode, ReaderToCreate reader);
		
		/// <summary>
		/// Gets a Reader.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: rdr_3MSAFM23CK82VSTT4BN6RWSQ65
		/// </param>
		Task<SumUpApiResponse<Reader>> RetrieveReaderAsync([Required] string merchantCode, [Required]string id);
		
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
		Task<SumUpApiResponse<Reader>> UpdateReaderAsync([Required] string merchantCode, [Required]string id, ReaderToUpdate reader);
		
		/// <summary>
		/// Deletes a Reader.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: rdr_3MSAFM23CK82VSTT4BN6RWSQ65
		/// </param>
		Task<SumUpApiResponse> DeleteReaderAsync([Required] string merchantCode, [Required]string id); 
		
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
		Task<SumUpApiResponse<ReaderCheckout>> CreateReaderCheckoutAsync([Required] string merchantCode, [Required]string id, ReaderCheckoutToCreate readerCheckout);
		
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
		Task<SumUpApiResponse> CreateReaderTerminateActionAsync([Required] string merchantCode, [Required]string id);
		
		/// <summary>
		/// Updates the amount, currency, description, reference, expiration or customer of an existing checkout. Only the supplied fields are changed.
		/// This request does not charge a payment instrument: process the checkout separately to attempt a payment.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="checkout">The fields to change.</param>
		Task<SumUpApiResponse<Checkout>> UpdateCheckoutAsync(string id, CheckoutUpdate checkout);

		/// <summary>
		/// Creates an Apple Pay merchant session for a checkout.
		/// Call it after the customer selects Apple Pay and before completing merchant validation in the browser.
		/// </summary>
		/// <param name="id">Checkout id</param>
		/// <param name="request">The registered domain and the Apple Pay validation URL.</param>
		/// <returns>The Apple Pay session object to pass to Apple's JavaScript API.</returns>
		Task<SumUpApiResponse<JObject>> CreateApplePaySessionAsync(string id, ApplePaySessionRequest request);

		/// <summary>
		/// Refunds a transaction identified by its SumUp transaction ID, in full or partially.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="transactionId">Unique identifier of the transaction.</param>
		/// <param name="request">Optional amount for a partial refund. Pass null for a full refund.</param>
		Task<SumUpApiResponse> RefundPaymentAsync([Required] string merchantCode, [Required] string transactionId, RefundRequest? request = null);

		/// <summary>
		/// Retrieves the full details of an identified transaction.
		/// One of id, transactionCode, foreignTransactionId or clientTransactionId is required.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The transaction ID.</param>
		/// <param name="transactionCode">The transaction code.</param>
		/// <param name="foreignTransactionId">External transaction identifier supplied by the client.</param>
		/// <param name="clientTransactionId">Client-supplied identifier of the transaction.</param>
		Task<SumUpApiResponse<Transaction>> GetTransactionAsync([Required] string merchantCode,
			string? id = null,
			 string? transactionCode = null,
			 string? foreignTransactionId = null,
			 string? clientTransactionId = null);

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
		Task<SumUpApiResponse<TransactionsHistory>> ListTransactionsHistoryAsync([Required] string merchantCode,
			HistoryOrder? order = null,
			int? limit = null,
			 string[]? users = null,
			 string[]? statuses = null,
			 string[]? types = null,
			 string[]? paymentTypes = null,
			 string[]? entryModes = null,
			 string? transactionCode = null,
			 DateTime? changesSince = null,
			 DateTime? newestTime = null,
			 string? newestRef = null,
			 DateTime? oldestTime = null,
			 string? oldestRef = null);

		/// <summary>
		/// Lists payout and payout-deduction records of the merchant within a date range.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="startDate">Start date, inclusive.</param>
		/// <param name="endDate">End date, inclusive. Must be greater than or equal to the start date.</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit">Maximum number of payout records to return.</param>
		/// <param name="order">Possible values: [desc, asc]</param>
		Task<SumUpApiResponse<Payout[]>> ListMerchantPayoutsAsync([Required] string merchantCode,
			 DateTime startDate,
			 DateTime endDate,
			ExportFormat? format = null, int? limit = null, SortOrder? order = null);

		/// <summary>
		/// Retrieves structured receipt data for a transaction.
		/// </summary>
		/// <param name="transactionId">SumUp unique transaction ID or transaction code, e.g. TS7HDYLSKD.</param>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="transactionEventId">Includes a specific transaction event, such as a refund, on the receipt.</param>
		Task<SumUpApiResponse<Receipt>> GetReceiptAsync([Required] string transactionId,
			[Required] string merchantCode,
			 long? transactionEventId = null);

		/// <summary>
		/// Initiates a payment on a SumUp Go terminal. The client transaction ID in the request is an idempotency key.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="request">Amount, client transaction ID and optional tip and affiliate data.</param>
		Task<SumUpApiResponse<ReaderGoCheckoutResponse>> CreateReaderGoCheckoutAsync([Required] string merchantCode, string id, ReaderGoCheckoutRequest request);

		/// <summary>
		/// Provides the last known status of a reader: its screen state, battery, connectivity and firmware.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		Task<SumUpApiResponse<ReaderStatusResponse>> GetReaderStatusAsync([Required] string merchantCode, string id);

		/// <summary>
		/// Returns the menu lock settings of a Solo reader. For an offline reader, the last saved settings are returned.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		Task<SumUpApiResponse<ReaderSettingsResponse>> GetReaderSettingsAsync([Required] string merchantCode, string id);

		/// <summary>
		/// Updates the menu lock settings of a Solo reader. The reader must be online.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="settings">Include at least one of the menu lock fields.</param>
		Task<SumUpApiResponse<ReaderSettingsUpdateResponse>> UpdateReaderSettingsAsync([Required] string merchantCode, string id, ReaderSettingsToUpdate settings);

		/// <summary>
		/// Retrieves a checkout started on a reader.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The reader ID.</param>
		/// <param name="checkoutId">The checkout ID.</param>
		Task<SumUpApiResponse<ReaderCheckoutDetailsResponse>> GetReaderCheckoutAsync([Required] string merchantCode, string id, string checkoutId);

		// ── Merchants, memberships, roles, tokens and sales ──

		/// <summary>
		/// Retrieves a merchant (v1).
		/// </summary>
		Task<SumUpApiResponse<MerchantDetails>> GetMerchantAsync([Required] string merchantCode);

		/// <summary>
		/// Lists persons associated with a merchant.
		/// </summary>
		Task<SumUpApiResponse<MerchantPersons>> ListMerchantPersonsAsync([Required] string merchantCode);

		/// <summary>
		/// Retrieves a person associated with a merchant.
		/// </summary>
		Task<SumUpApiResponse<MerchantPerson>> GetMerchantPersonAsync([Required] string merchantCode, string personId);

		/// <summary>
		/// Lists memberships of the authenticated user.
		/// </summary>
		Task<SumUpApiResponse<Memberships>> ListMembershipsAsync(int? offset = null, int? limit = null, string? kind = null, string? status = null, string? resourceType = null, bool? resourceSandbox = null, string? resourceName = null, string? resourceId = null, string? resourceParentId = null, string? resourceParentType = null, string[]? roles = null);

		/// <summary>
		/// Lists roles of a merchant.
		/// </summary>
		Task<SumUpApiResponse<Roles>> ListRolesAsync([Required] string merchantCode);

		/// <summary>
		/// Creates a custom role.
		/// </summary>
		Task<SumUpApiResponse<Role>> CreateRoleAsync([Required] string merchantCode, RoleToCreate role);

		/// <summary>
		/// Retrieves a role.
		/// </summary>
		Task<SumUpApiResponse<Role>> GetRoleAsync([Required] string merchantCode, string roleId);

		/// <summary>
		/// Updates a custom role.
		/// </summary>
		Task<SumUpApiResponse<Role>> UpdateRoleAsync([Required] string merchantCode, string roleId, RoleToUpdate role);

		/// <summary>
		/// Deletes a custom role.
		/// </summary>
		Task<SumUpApiResponse> DeleteRoleAsync([Required] string merchantCode, string roleId);

		/// <summary>
		/// Creates a short-lived merchant token for the given actions.
		/// </summary>
		Task<SumUpApiResponse<Token>> CreateMerchantTokenAsync([Required] string merchantCode, MerchantTokenRequest request);

		/// <summary>
		/// Lists sales of a merchant, one page at a time.
		/// </summary>
		Task<SumUpApiResponse<SalePage>> ListSalesAsync([Required] string merchantCode, string? paginationToken = null, int? paginationLimit = null);

		/// <summary>
		/// Retrieves a sale.
		/// </summary>
		Task<SumUpApiResponse<Sale>> GetSaleAsync([Required] string merchantCode, string saleId);

		/// <summary>
		/// Searches sales by date, status and channel.
		/// </summary>
		Task<SumUpApiResponse<SaleSearchResponse>> SearchSalesAsync([Required] string merchantCode, SaleSearchRequest request);
	}
}