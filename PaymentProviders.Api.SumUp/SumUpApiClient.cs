namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Collections.Generic;
	using System.IO;
	using System.Net.Http;
	using System.Net.Http.Headers;
	using System.Threading.Tasks;
	using Core;
	using Dto;
	using Newtonsoft.Json;
	using Newtonsoft.Json.Linq;
	using Refit;

	public class SumUpApiClient: ISumUpApiClient
	{
		private readonly ISumUpApi _api;

		public SumUpApiClient(SumUpApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
		{
			var logHandler = logger != null ? new HttpLoggingHandler(logger, innerHandler) : innerHandler;
			var authHandler = new BearerAuthHeaderHandler(settings.ApiToken, logHandler);
			
			var httpClient = new HttpClient(authHandler)
			{
				BaseAddress = new Uri("https://api.sumup.com")
			};
			// SumUp rejects requests without a User-Agent (the sales operations answer 412).
			httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(
				"PaymentProviders.Api.SumUp", typeof(SumUpApiClient).Assembly.GetName().Version?.ToString(3) ?? "1.0.0"));

			// Unset properties are left out of the body: SumUp rejects an explicit null where it expects an object.
			var jsonSettings = JsonConvert.DefaultSettings?.Invoke() ?? new JsonSerializerSettings();
			jsonSettings.NullValueHandling = NullValueHandling.Ignore;

			var refitSettings = new RefitSettings
			{
				ContentSerializer = new NewtonsoftJsonContentSerializer(jsonSettings)
			};

			_api = RestService.For<ISumUpApi>(httpClient, refitSettings);
		}

		public static SumUpApiClient Create(string apiToken) => new(new SumUpApiSettings { ApiToken = apiToken });
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<string>> AuthorizeAsync(string clientId, string redirectUri, string scope, string state = null)
			=> await ToSumUpResponseAsync(await _api.AuthorizeAsync(clientId, redirectUri, scope, state));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Token>> CreateTokenAsync(string clientId, string clientSecret,
			string grantType, string code = null, string refreshToken = null)
			=> await ToSumUpResponseAsync(await _api.CreateTokenAsync(TokenForm(clientId, clientSecret, grantType, code, refreshToken)));

		private static Dictionary<string, string> TokenForm(string clientId, string clientSecret, string grantType, string? code, string? refreshToken)
		{
			var form = new Dictionary<string, string>
			{
				["client_id"] = clientId,
				["client_secret"] = clientSecret,
				["grant_type"] = grantType
			};
			if (code != null)
				form["code"] = code;
			if (refreshToken != null)
				form["refresh_token"] = refreshToken;
			return form;
		}

		/// <inheritdoc />
		public async Task<SumUpApiResponse<MyAccount>> RetrieveAccountAsync() 
			=> await ToSumUpResponseAsync(await _api.RetrieveAccountAsync());

		/// <inheritdoc />
		public async Task<SumUpApiResponse<PersonalProfile>> RetrievePersonalProfileAsync()
			=> await ToSumUpResponseAsync(await _api.RetrievePersonalProfileAsync());

		/// <inheritdoc />
		public async Task<SumUpApiResponse<MerchantProfile>> RetrieveMerchantProfileAsync()
			=> await ToSumUpResponseAsync(await _api.RetrieveMerchantProfileAsync());

		/// <inheritdoc />
		public async Task<SumUpApiResponse<BankAccount[]>> ListBankAccountsAsync(bool? primary)
			=> await ToSumUpResponseAsync(await _api.ListBankAccountsAsync(primary));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<DoingBusinessAs>> RetrieveDbaAsync()
			=> await ToSumUpResponseAsync(await _api.RetrieveDbaAsync());

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Settings>> ListSettingsAsync()
			=> await ToSumUpResponseAsync(await _api.ListSettingsAsync());

		/// <inheritdoc />
		[Obsolete("Deprecated")]
		public async Task<SumUpApiResponse<SubAccount[]>> ListSubAccountsAsync()
			=> await ToSumUpResponseAsync(await _api.ListSubAccountsAsync());

		/// <inheritdoc />
		[Obsolete("Deprecated")]
		public async Task<SumUpApiResponse<SubAccount>> CreateSubAccountAsync(string username, string password)
			=> await ToSumUpResponseAsync(await _api.CreateSubAccountAsync(new SubAccountCredentials { Username = username, Password = password }));

		/// <inheritdoc />
		[Obsolete("Deprecated")]
		public async Task<SumUpApiResponse<SubAccount>> DeactivateSubAccountAsync(string operatorCode)
			=> await ToSumUpResponseAsync(await _api.DeactivateSubAccountAsync(operatorCode));

		/// <inheritdoc />
		[Obsolete("Deprecated")]
		public async Task<SumUpApiResponse<SubAccount>> UpdateSubAccountAsync(string operatorCode, string username, string password)
			=> await ToSumUpResponseAsync(await _api.UpdateSubAccountAsync(operatorCode, new SubAccountCredentials { Username = username, Password = password }));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Checkout[]>> ListCheckoutsAsync(string checkoutReference)
			=> await ToSumUpResponseAsync(await _api.ListCheckoutsAsync(checkoutReference));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Checkout>> CreateCheckoutAsync(Checkout checkout)
			=> await ToSumUpResponseAsync(await _api.CreateCheckoutAsync(checkout));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Checkout>> DeactivateCheckoutAsync(string id)
			=> await ToSumUpResponseAsync(await _api.DeactivateCheckoutAsync(id));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Checkout>> RetrieveCheckoutAsync(string id)
			=> await ToSumUpResponseAsync(await _api.RetrieveCheckoutAsync(id));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Checkout>> ProcessCheckoutAsync(string id, CheckoutToProcess checkout)
			=> await ToSumUpResponseAsync(await _api.ProcessCheckoutAsync(id, checkout));
		
		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description. Use GetAvailablePaymentMethodsAsync instead.")]
		public async Task<SumUpApiResponse<CheckoutPaymentMethods>> GetCheckoutPaymentMethodsAsync(string id)
			=> await ToSumUpResponseAsync(await _api.GetCheckoutPaymentMethodsAsync(id));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<PaymentMethods>> GetAvailablePaymentMethodsAsync(string merchantCode, double amount, string currency)
			=> await ToSumUpResponseAsync(await _api.GetAvailablePaymentMethodsAsync(merchantCode, amount, currency));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Customer>> CreateCustomerAsync(Customer customer)
			=> await ToSumUpResponseAsync(await _api.CreateCustomerAsync(customer));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Customer>> RetrieveCustomerAsync(string customerId)
			=> await ToSumUpResponseAsync(await _api.RetrieveCustomerAsync(customerId));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Customer>> UpdateCustomerAsync(Customer customer)
			=> await ToSumUpResponseAsync(await _api.UpdateCustomerAsync(customer.CustomerId, customer));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<PaymentInstrument[]>> ListPaymentInstrumentsAsync(string customerId)
			=> await ToSumUpResponseAsync(await _api.ListPaymentInstrumentsAsync(customerId));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description. Payment instruments are created by processing a checkout.")]
		public async Task<SumUpApiResponse<PaymentInstrument>> CreatePaymentInstrumentAsync(string customerId, PaymentInstrumentToCreate paymentInstrument)
			=> await ToSumUpResponseAsync(await _api.CreatePaymentInstrumentAsync(customerId, paymentInstrument));

		/// <inheritdoc />
		public async Task<SumUpApiResponse> DeactivatePaymentInstrumentAsync(string customerId, string token)
			=> await ToSumUpResponseAsync(await _api.DeactivatePaymentInstrumentAsync(customerId, token));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/financials/payouts endpoint is replaced by a merchant-scoped one. Use ListMerchantPayoutsAsync instead.")]
		public async Task<SumUpApiResponse<Payout[]>> ListPayoutsAsync(DateTime startDate, DateTime endDate, ExportFormat? format = null, int? limit = null, SortOrder? order = null)
			=> await ToSumUpResponseAsync(await _api.ListPayoutsAsync(startDate, endDate, format, limit, order));

		/// <inheritdoc />
		[Obsolete("The /v0.1/receipts endpoint is replaced by /v1.1/receipts. Use GetReceiptAsync instead.")]
		public async Task<SumUpApiResponse<Receipt>> RetrieveReceiptDetailsAsync(string id, string mid, long? transactionEventId)
			=> await ToSumUpResponseAsync(await _api.RetrieveReceiptDetailsAsync(id, mid, transactionEventId));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/refund endpoint is replaced by a merchant-scoped one. Use RefundPaymentAsync instead.")]
		public async Task<SumUpApiResponse> RefundTransactionAsync(string transactionId, double amount)
			=> await ToSumUpResponseAsync(await _api.RefundTransactionAsync(transactionId, new Dictionary<string, double> { ["amount"] = amount }));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description. Use ListTransactionsHistoryAsync instead.")]
		public async Task<SumUpApiResponse<FinancialTransaction[]>> ListFinancialTransactionsAsync(DateTime startDate,
			DateTime endDate, ExportFormat? format = null, int? limit = null, SortOrder? order = null)
			=> await ToSumUpResponseAsync(
				await _api.ListFinancialTransactionsAsync(startDate, endDate, format, limit, order));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/transactions endpoint is replaced by a merchant-scoped one. Use GetTransactionAsync instead.")]
		public async Task<SumUpApiResponse<Transaction>> RetrieveTransactionAsync(string? id = null,
			string? internalId = null, string? transactionCode = null, string? foreignTransactionId = null,
			string? clientTransactionId = null)
			=> await ToSumUpResponseAsync(await _api.RetrieveTransactionAsync(id, internalId, transactionCode,
				foreignTransactionId, clientTransactionId));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/transactions/history endpoint is replaced by a merchant-scoped one. Use ListTransactionsHistoryAsync instead.")]
		public async Task<SumUpApiResponse<TransactionsHistory>> ListTransactionsAsync(SortOrder order = SortOrder.Asc,
			int? limit = null, string[]? users = null, string[]? statuses = null, string[]? types = null,
			string? transactionCode = null, string[]? paymentTypes = null, DateTime? changesSince = null,
			DateTime? newestTime = null, string? newestRef = null, DateTime? oldestTime = null,
			string? oldestRef = null)
			=> await ToSumUpResponseAsync(await _api.ListTransactionsAsync(order, limit, users, statuses, types,
				transactionCode, paymentTypes, changesSince, newestTime, newestRef, oldestTime, oldestRef));
		
		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public async Task<SumUpApiResponse<ApiKeys>> ListApiKeysAsync(string merchantCode, int offset, int limit)
			=> await ToSumUpResponseAsync(await _api.ListApiKeysAsync(merchantCode, offset, limit));
		
		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public async Task<SumUpApiResponse<ApiKey>> CreateApiKeysAsync(string merchantCode, ApiKeyToCreate apiKey)
			=> await ToSumUpResponseAsync(await _api.CreateApiKeysAsync(merchantCode, apiKey));
		
		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public async Task<SumUpApiResponse<ApiKey>> RetrieveApiKeysAsync(string merchantCode,  string keyId)
			=> await ToSumUpResponseAsync(await _api.RetrieveApiKeysAsync(merchantCode, keyId));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public async Task<SumUpApiResponse> UpdateApiKeysAsync(string merchantCode, string keyId, ApiKey apiKey)
			=> await ToSumUpResponseAsync(await _api.UpdateApiKeysAsync(merchantCode, keyId, apiKey));
		
		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public async Task<SumUpApiResponse> RevokeApiKeysAsync(string merchantCode, string keyId)
			=> await ToSumUpResponseAsync(await _api.RevokeApiKeysAsync(merchantCode, keyId));
		
		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public async Task<SumUpApiResponse<dynamic>> ListCollectionsAsync(string merchantCode)
			=> await ToSumUpResponseAsync(await _api.ListCollectionsAsync(merchantCode));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public async Task<SumUpApiResponse> UpdateCollectionAsync(string merchantCode, string id, Collection collection)
			=> await ToSumUpResponseAsync(await _api.UpdateCollectionAsync(merchantCode, id, collection));
		
		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public async Task<SumUpApiResponse> UploadFileAsync(string merchantCode, Stream file, string fileName, string? contentType = null)
			=> await ToSumUpResponseAsync(await _api.UploadFileAsync(merchantCode, new StreamPart(file, fileName, contentType)));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Members>> ListMembersAsync(string merchantCode, int offset, int limit, string? email, string? status, string[]? roles)
			=> await ToSumUpResponseAsync(await _api.ListMembersAsync(merchantCode, offset, limit, email, status, roles));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Member>> AddMemberToMerchantAsync(string merchantCode, MemberToCreate member)
			=> await ToSumUpResponseAsync(await _api.AddMemberToMerchantAsync(merchantCode, member));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Member>> GetMerchantMemberAsync(string merchantCode, string id)
			=> await ToSumUpResponseAsync(await _api.GetMerchantMemberAsync(merchantCode, id));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Member>> UpdateMerchantMemberAsync(string merchantCode, string id, MemberToUpdate member)
			=> await ToSumUpResponseAsync(await _api.UpdateMerchantMemberAsync(merchantCode, id, member));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse> DeleteMerchantMemberAsync(string merchantCode, string id)
			=> await ToSumUpResponseAsync(await _api.DeleteMerchantMemberAsync(merchantCode, id));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Readers>> ListReadersAsync(string merchantCode)
			=> await ToSumUpResponseAsync(await _api.ListReadersAsync(merchantCode));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Reader>> CreateReaderAsync(string merchantCode, ReaderToCreate reader)
			=> await ToSumUpResponseAsync(await _api.CreateReaderAsync(merchantCode, reader));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Reader>> RetrieveReaderAsync(string merchantCode, string id)
			=> await ToSumUpResponseAsync(await _api.RetrieveReaderAsync(merchantCode, id));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Reader>> UpdateReaderAsync(string merchantCode, string id, ReaderToUpdate reader)
			=> await ToSumUpResponseAsync(await _api.UpdateReaderAsync(merchantCode, id, reader));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse> DeleteReaderAsync(string merchantCode, string id)
			=> await ToSumUpResponseAsync(await _api.DeleteReaderAsync(merchantCode, id));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<ReaderCheckout>> CreateReaderCheckoutAsync(string merchantCode, string id, ReaderCheckoutToCreate readerCheckout)
			=> await ToSumUpResponseAsync(await _api.CreateReaderCheckoutAsync(merchantCode, id, readerCheckout));
		
		/// <inheritdoc />
		public async Task<SumUpApiResponse> CreateReaderTerminateActionAsync(string merchantCode, string id)
			=> await ToSumUpResponseAsync(await _api.CreateReaderTerminateActionAsync(merchantCode, id));

		
		/// <inheritdoc />
		public async Task<SumUpApiResponse<Checkout>> UpdateCheckoutAsync(string id, CheckoutUpdate checkout)
			=> await ToSumUpResponseAsync(await _api.UpdateCheckoutAsync(id, checkout));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<JObject>> CreateApplePaySessionAsync(string id, ApplePaySessionRequest request)
			=> await ToSumUpResponseAsync(await _api.CreateApplePaySessionAsync(id, request));

		/// <inheritdoc />
		public async Task<SumUpApiResponse> RefundPaymentAsync(string merchantCode, string transactionId, RefundRequest? request = null)
			=> await ToSumUpResponseAsync(await _api.RefundPaymentAsync(merchantCode, transactionId, request));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Transaction>> GetTransactionAsync(string merchantCode, string? id = null,
			string? transactionCode = null, string? foreignTransactionId = null, string? clientTransactionId = null)
			=> await ToSumUpResponseAsync(await _api.GetTransactionAsync(merchantCode, id, transactionCode,
				foreignTransactionId, clientTransactionId));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<TransactionsHistory>> ListTransactionsHistoryAsync(string merchantCode,
			HistoryOrder? order = null, int? limit = null, string[]? users = null, string[]? statuses = null,
			string[]? types = null, string[]? paymentTypes = null, string[]? entryModes = null,
			string? transactionCode = null, DateTime? changesSince = null, DateTime? newestTime = null,
			string? newestRef = null, DateTime? oldestTime = null, string? oldestRef = null)
			=> await ToSumUpResponseAsync(await _api.ListTransactionsHistoryAsync(merchantCode, order, limit, users,
				statuses, types, paymentTypes, entryModes, transactionCode, changesSince, newestTime, newestRef,
				oldestTime, oldestRef));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Payout[]>> ListMerchantPayoutsAsync(string merchantCode, DateTime startDate,
			DateTime endDate, ExportFormat? format = null, int? limit = null, SortOrder? order = null)
			=> await ToSumUpResponseAsync(await _api.ListMerchantPayoutsAsync(merchantCode, startDate, endDate, format, limit, order));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Receipt>> GetReceiptAsync(string transactionId, string merchantCode, long? transactionEventId = null)
			=> await ToSumUpResponseAsync(await _api.GetReceiptAsync(transactionId, merchantCode, transactionEventId));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<ReaderGoCheckoutResponse>> CreateReaderGoCheckoutAsync(string merchantCode, string id, ReaderGoCheckoutRequest request)
			=> await ToSumUpResponseAsync(await _api.CreateReaderGoCheckoutAsync(merchantCode, id, request));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<ReaderStatusResponse>> GetReaderStatusAsync(string merchantCode, string id)
			=> await ToSumUpResponseAsync(await _api.GetReaderStatusAsync(merchantCode, id));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<ReaderSettingsResponse>> GetReaderSettingsAsync(string merchantCode, string id)
			=> await ToSumUpResponseAsync(await _api.GetReaderSettingsAsync(merchantCode, id));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<ReaderSettingsUpdateResponse>> UpdateReaderSettingsAsync(string merchantCode, string id, ReaderSettingsToUpdate settings)
			=> await ToSumUpResponseAsync(await _api.UpdateReaderSettingsAsync(merchantCode, id, settings));

		// ── Merchants, memberships, roles, tokens and sales ──

		/// <inheritdoc />
		public async Task<SumUpApiResponse<MerchantDetails>> GetMerchantAsync(string merchantCode)
			=> await ToSumUpResponseAsync(await _api.GetMerchantAsync(merchantCode));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<MerchantPersons>> ListMerchantPersonsAsync(string merchantCode)
			=> await ToSumUpResponseAsync(await _api.ListMerchantPersonsAsync(merchantCode));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<MerchantPerson>> GetMerchantPersonAsync(string merchantCode, string personId)
			=> await ToSumUpResponseAsync(await _api.GetMerchantPersonAsync(merchantCode, personId));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Memberships>> ListMembershipsAsync(int? offset = null, int? limit = null, string? kind = null, string? status = null, string? resourceType = null, bool? resourceSandbox = null, string? resourceName = null, string? resourceId = null, string? resourceParentId = null, string? resourceParentType = null, string[]? roles = null)
			=> await ToSumUpResponseAsync(await _api.ListMembershipsAsync(offset, limit, kind, status, resourceType, resourceSandbox?.ToString().ToLowerInvariant(), resourceName, resourceId, resourceParentId, resourceParentType, roles));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Roles>> ListRolesAsync(string merchantCode)
			=> await ToSumUpResponseAsync(await _api.ListRolesAsync(merchantCode));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Role>> CreateRoleAsync(string merchantCode, RoleToCreate role)
			=> await ToSumUpResponseAsync(await _api.CreateRoleAsync(merchantCode, role));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Role>> GetRoleAsync(string merchantCode, string roleId)
			=> await ToSumUpResponseAsync(await _api.GetRoleAsync(merchantCode, roleId));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Role>> UpdateRoleAsync(string merchantCode, string roleId, RoleToUpdate role)
			=> await ToSumUpResponseAsync(await _api.UpdateRoleAsync(merchantCode, roleId, role));

		/// <inheritdoc />
		public async Task<SumUpApiResponse> DeleteRoleAsync(string merchantCode, string roleId)
			=> await ToSumUpResponseAsync(await _api.DeleteRoleAsync(merchantCode, roleId));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Token>> CreateMerchantTokenAsync(string merchantCode, MerchantTokenRequest request)
			=> await ToSumUpResponseAsync(await _api.CreateMerchantTokenAsync(merchantCode, request));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<SalePage>> ListSalesAsync(string merchantCode, string? paginationToken = null, int? paginationLimit = null)
			=> await ToSumUpResponseAsync(await _api.ListSalesAsync(merchantCode, paginationToken, paginationLimit));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<Sale>> GetSaleAsync(string merchantCode, string saleId)
			=> await ToSumUpResponseAsync(await _api.GetSaleAsync(merchantCode, saleId));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<SaleSearchResponse>> SearchSalesAsync(string merchantCode, SaleSearchRequest request)
			=> await ToSumUpResponseAsync(await _api.SearchSalesAsync(merchantCode, request));

		/// <inheritdoc />
		public async Task<SumUpApiResponse<ReaderCheckoutDetailsResponse>> GetReaderCheckoutAsync(string merchantCode, string id, string checkoutId)
			=> await ToSumUpResponseAsync(await _api.GetReaderCheckoutAsync(merchantCode, id, checkoutId));
		private Task<SumUpApiResponse> ToSumUpResponseAsync(IApiResponse response)
			=> Task.FromResult(new SumUpApiResponse
			{
				IsSuccessStatusCode = response.IsSuccessStatusCode,
				StatusCode = response.StatusCode,
				Errors = ReadErrors(response.Error)
			});

		private Task<SumUpApiResponse<T>> ToSumUpResponseAsync<T>(IApiResponse<T> response) where T : class
			=> Task.FromResult(new SumUpApiResponse<T>
			{
				Content = response.Content,
				IsSuccessStatusCode = response.IsSuccessStatusCode,
				StatusCode = response.StatusCode,
				Errors = ReadErrors(response.Error)
			});

		/// <summary>
		/// Reads the error body, which is one error object, an array of them, or (e.g. an HTML page) not JSON at all;
		/// the last case is returned as one error whose message is the body.
		/// </summary>
		private static SumUpApiError[]? ReadErrors(ApiException? exception)
		{
			var content = exception?.Content;
			if (string.IsNullOrWhiteSpace(content))
				return null;

			try
			{
				if (content!.TrimStart().StartsWith("["))
					return JsonConvert.DeserializeObject<SumUpApiError[]>(content);

				var error = JsonConvert.DeserializeObject<SumUpApiError>(content);
				return error == null ? null : [error];
			}
			catch (JsonException)
			{
				return [new SumUpApiError { Message = content }];
			}
		}
	}
}
