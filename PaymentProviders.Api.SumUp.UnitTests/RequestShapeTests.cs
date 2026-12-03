namespace PaymentProviders.Api.SumUp.UnitTests;

using System.Net;
using System.Text;
using PaymentProviders.Api.SumUp.Dto;

/// <summary>
/// Offline tests: they check the HTTP requests the client sends and how it reads responses, without calling SumUp.
/// </summary>
public class RequestShapeTests
{
	private sealed class StubHandler : HttpMessageHandler
	{
		private readonly string _responseJson;
		private readonly HttpStatusCode _status;

		public HttpRequestMessage? Request { get; private set; }
		public string? Body { get; private set; }

		public StubHandler(string responseJson = "{}", HttpStatusCode status = HttpStatusCode.OK)
		{
			_responseJson = responseJson;
			_status = status;
		}

		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			Request = request;
			Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
			return new HttpResponseMessage(_status)
			{
				Content = new StringContent(_responseJson, Encoding.UTF8, "application/json")
			};
		}
	}

	private static SumUpApiClient Create(StubHandler handler)
		=> new(new SumUpApiSettings { ApiToken = "token" }, null, handler);

	[Test]
	public async Task UpdateCheckout_SendsPatchWithOnlySuppliedFields()
	{
		var handler = new StubHandler("{\"id\":\"c1\"}");
		var result = await Create(handler).Checkouts.UpdateAsync("c1", new CheckoutUpdate { Amount = 12.5, Description = "x" });

		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(handler.Request!.Method, Is.EqualTo(new HttpMethod("PATCH")));
		Assert.That(handler.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/checkouts/c1"));
		Assert.That(handler.Body, Is.EqualTo("{\"amount\":12.5,\"description\":\"x\"}"));
		Assert.That(handler.Request.Headers.Authorization!.Scheme, Is.EqualTo("Bearer"));
	}

	[Test]
	public async Task CreateApplePaySession_SendsPutAndReturnsTheSession()
	{
		var handler = new StubHandler("{\"epochTimestamp\":1775323532665,\"nonce\":\"n1\",\"addedLater\":true}");
		var result = await Create(handler).Checkouts.CreateApplePaySessionAsync("c1",
			new ApplePaySessionRequest { Context = "example.com", Target = "https://apple.example/start" });

		Assert.That(handler.Request!.Method, Is.EqualTo(HttpMethod.Put));
		Assert.That(handler.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v0.2/checkouts/c1/apple-pay-session"));
		Assert.That(handler.Body, Is.EqualTo("{\"context\":\"example.com\",\"target\":\"https://apple.example/start\"}"));
		Assert.That(result.Content!.EpochTimestamp, Is.EqualTo(1775323532665));
		Assert.That(result.Content.Nonce, Is.EqualTo("n1"));
		Assert.That(Newtonsoft.Json.JsonConvert.SerializeObject(result.Content), Does.Contain("\"addedLater\":true"));
	}

	[Test]
	public async Task RefundPayment_PartialRefundSendsAmountInMinorUnits()
	{
		var handler = new StubHandler("{}", HttpStatusCode.Created);
		var result = await Create(handler).Transactions.RefundAsync("MC1", "tx-1", new RefundRequest { Amount = 500 });

		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(handler.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(handler.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/payments/tx-1/refunds"));
		Assert.That(handler.Body, Is.EqualTo("{\"amount\":500}"));
	}

	[Test]
	public async Task RefundPayment_FullRefundSendsNoBody()
	{
		var handler = new StubHandler("{}", HttpStatusCode.Created);
		await Create(handler).Transactions.RefundAsync("MC1", "tx-1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/payments/tx-1/refunds"));
		Assert.That(string.IsNullOrEmpty(handler.Body) || handler.Body == "null", Is.True);
	}

	[Test]
	public async Task GetTransaction_UsesMerchantScopedPathAndQuery()
	{
		var handler = new StubHandler("{\"id\":\"t1\",\"fee_amount\":0.5,\"client_transaction_id\":\"cti\"}");
		var result = await Create(handler).Transactions.GetAsync("MC1", transactionCode: "TEENSK4W2K");

		Assert.That(handler.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(handler.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v2.1/merchants/MC1/transactions"));
		Assert.That(handler.Request.RequestUri.Query, Is.EqualTo("?transaction_code=TEENSK4W2K"));
		Assert.That(result.Content!.FeeAmount, Is.EqualTo(0.5));
		Assert.That(result.Content.ClientTransactionId, Is.EqualTo("cti"));
	}

	[Test]
	public async Task ListTransactionsHistory_RepeatsArrayParametersWithBrackets()
	{
		var handler = new StubHandler("{\"items\":[],\"links\":[{\"rel\":\"next\",\"href\":\"limit=10&oldest_ref=r\"}]}");
		var result = await Create(handler).Transactions.ListAsync("MC1",
			order: HistoryOrder.Descending, limit: 5,
			statuses: new[] { "SUCCESSFUL", "REFUNDED" },
			paymentTypes: new[] { "ECOM" },
			oldestTime: new DateTime(2024, 1, 2, 3, 4, 5));

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v2.1/merchants/MC1/transactions/history"));
		var query = Uri.UnescapeDataString(handler.Request.RequestUri.Query);
		Assert.That(query, Does.Contain("order=descending"));
		Assert.That(query, Does.Contain("limit=5"));
		Assert.That(query, Does.Contain("statuses[]=SUCCESSFUL"));
		Assert.That(query, Does.Contain("statuses[]=REFUNDED"));
		Assert.That(query, Does.Contain("payment_types[]=ECOM"));
		Assert.That(query, Does.Contain("oldest_time=2024-01-02T03:04:05"));
		Assert.That(result.Content!.Links![0].Rel, Is.EqualTo("next"));
	}

	[Test]
	public async Task ListMerchantPayouts_UsesMerchantScopedPathAndDateOnlyFormat()
	{
		var handler = new StubHandler("[]");
		await Create(handler).Payouts.ListAsync("MC1", new DateTime(2024, 1, 1), new DateTime(2024, 1, 31));

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/payouts"));
		Assert.That(handler.Request.RequestUri.Query, Is.EqualTo("?start_date=2024-01-01&end_date=2024-01-31"));
	}

	[Test]
	public async Task GetReceipt_SendsMerchantCodeAsMid()
	{
		var handler = new StubHandler("{}");
		await Create(handler).Receipts.GetAsync("TS7HDYLSKD", "MC1", 42);

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1.1/receipts/TS7HDYLSKD"));
		Assert.That(handler.Request.RequestUri.Query, Is.EqualTo("?mid=MC1&tx_event_id=42"));
	}

	[Test]
	public async Task CreateReaderGoCheckout_SendsAmountAndIdempotencyKey()
	{
		var handler = new StubHandler("{\"data\":{\"client_transaction_id\":\"cti\",\"transaction_code\":\"TC\"}}");
		var result = await Create(handler).Readers.CreateGoCheckoutAsync("MC1", "rdr_1", new ReaderGoCheckoutRequest
		{
			ClientTransactionId = "cti",
			TotalAmount = new ReaderAmount { Currency = "EUR", Value = 1000 }
		});

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0/merchants/MC1/readers/rdr_1/go-checkout"));
		Assert.That(handler.Body, Is.EqualTo("{\"total_amount\":{\"currency\":\"EUR\",\"value\":1000},\"client_transaction_id\":\"cti\"}"));
		Assert.That(result.Content!.Data!.TransactionCode, Is.EqualTo("TC"));
	}

	[Test]
	public async Task GetReaderStatus_ReadsState()
	{
		var handler = new StubHandler("{\"data\":{\"status\":\"ONLINE\",\"state\":\"IDLE\",\"battery_level\":10.5,\"last_activity\":\"2025-09-25T15:20:00Z\"}}");
		var result = await Create(handler).Readers.GetStatusAsync("MC1", "rdr_1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/status"));
		Assert.That(result.Content!.Data!.State, Is.EqualTo("IDLE"));
		Assert.That(result.Content.Data.Status, Is.EqualTo("ONLINE"));
		Assert.That(result.Content.Data.BatteryLevel, Is.EqualTo(10.5));
	}

	[Test]
	public async Task ReaderSettings_GetAndUpdate()
	{
		var getHandler = new StubHandler("{\"data\":{\"menu_lock\":{\"enabled\":true,\"passcode\":\"1234\"}}}");
		var settings = await Create(getHandler).Readers.GetSettingsAsync("MC1", "rdr_1");
		Assert.That(getHandler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/settings"));
		Assert.That(settings.Content!.Data!.MenuLock!.Enabled, Is.True);

		var patchHandler = new StubHandler("{\"data\":{\"status\":\"applied\",\"menu_lock\":{\"enabled\":false}}}");
		var updated = await Create(patchHandler).Readers.UpdateSettingsAsync("MC1", "rdr_1",
			new ReaderSettingsToUpdate { MenuLock = new ReaderMenuLock { Enabled = false } });
		Assert.That(patchHandler.Request!.Method, Is.EqualTo(new HttpMethod("PATCH")));
		Assert.That(patchHandler.Body, Is.EqualTo("{\"menu_lock\":{\"enabled\":false}}"));
		Assert.That(updated.Content!.Data!.Status, Is.EqualTo("applied"));
	}

	[Test]
	public async Task GetReaderCheckout_ReadsCheckoutState()
	{
		var handler = new StubHandler("{\"data\":{\"checkout_id\":\"co1\",\"client_transaction_id\":\"cti\",\"status\":\"pending\",\"payment_status\":null,\"total_amount\":{\"currency\":\"EUR\",\"value\":10000},\"valid_until\":null}}");
		var result = await Create(handler).Readers.GetCheckoutAsync("MC1", "rdr_1", "co1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/checkout/co1"));
		Assert.That(result.Content!.Data!.Status, Is.EqualTo("pending"));
		Assert.That(result.Content.Data.TotalAmount!.Value, Is.EqualTo(10000));
		Assert.That(result.Content.Data.ValidUntil, Is.Null);
	}

	[Test]
	public async Task GetMerchant_ReadsNestedProfile()
	{
		var handler = new StubHandler("{\"merchant_code\":\"MC1\",\"classic\":{\"id\":7},\"company\":{\"name\":\"Acme\",\"address\":{\"country\":\"DE\",\"street_address\":[\"a\",\"b\"]}},\"business_profile\":{\"branding\":{\"primary_color\":\"#fff\"}}}");
		var result = await Create(handler).Merchants.GetAsync("MC1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1/merchants/MC1"));
		Assert.That(result.Content!.Classic!.Id, Is.EqualTo(7));
		Assert.That(result.Content.Company!.Address!.StreetAddress, Is.EqualTo(new[] { "a", "b" }));
		Assert.That(result.Content.BusinessProfile!.Branding!.PrimaryColor, Is.EqualTo("#fff"));
	}

	[Test]
	public async Task ListMerchantPersons_ReadsItems()
	{
		var handler = new StubHandler("{\"items\":[{\"id\":\"p1\",\"given_name\":\"Jane\",\"ownership\":{\"share\":50},\"relationships\":[\"owner\"]}]}");
		var result = await Create(handler).Merchants.ListPersonsAsync("MC1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1/merchants/MC1/persons"));
		Assert.That(result.Content!.Items![0].Ownership!.Share, Is.EqualTo(50));
	}

	[Test]
	public async Task ListMemberships_SendsDottedFiltersAndRepeatedRoles()
	{
		var handler = new StubHandler("{\"items\":[{\"id\":\"m1\",\"status\":\"accepted\",\"resource\":{\"id\":\"r1\",\"name\":\"Shop\"}}],\"total_count\":1}");
		var result = await Create(handler).Memberships.ListAsync(limit: 5, resourceType: "merchant", resourceSandbox: false, roles: new[] { "a", "b" });

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/memberships"));
		var query = Uri.UnescapeDataString(handler.Request.RequestUri.Query);
		Assert.That(query, Does.Contain("limit=5"));
		Assert.That(query, Does.Contain("resource.type=merchant"));
		Assert.That(query, Does.Contain("resource.attributes.sandbox=false"));
		Assert.That(query, Does.Contain("roles=a"));
		Assert.That(query, Does.Contain("roles=b"));
		Assert.That(result.Content!.Items![0].Resource!.Name, Is.EqualTo("Shop"));
		Assert.That(result.Content.TotalCount, Is.EqualTo(1));
	}

	[Test]
	public async Task Roles_CreateUpdateDelete()
	{
		var create = new StubHandler("{\"id\":\"role_1\",\"is_predefined\":false}", HttpStatusCode.Created);
		var created = await Create(create).Roles.CreateAsync("MC1", new RoleToCreate { Name = "Cashier", Permissions = new() { "a.read" } });
		Assert.That(create.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/roles"));
		Assert.That(create.Body, Is.EqualTo("{\"name\":\"Cashier\",\"permissions\":[\"a.read\"]}"));
		Assert.That(created.Content!.Id, Is.EqualTo("role_1"));

		var update = new StubHandler("{\"id\":\"role_1\"}");
		await Create(update).Roles.UpdateAsync("MC1", "role_1", new RoleToUpdate { Description = "d" });
		Assert.That(update.Request!.Method, Is.EqualTo(new HttpMethod("PATCH")));
		Assert.That(update.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/roles/role_1"));
		Assert.That(update.Body, Is.EqualTo("{\"description\":\"d\"}"));

		var delete = new StubHandler("{}", HttpStatusCode.NoContent);
		await Create(delete).Roles.DeleteAsync("MC1", "role_1");
		Assert.That(delete.Request!.Method, Is.EqualTo(HttpMethod.Delete));
	}

	[Test]
	public async Task CreateMerchantToken_SendsActions()
	{
		var handler = new StubHandler("{\"access_token\":\"t\",\"token_type\":\"Bearer\",\"expires_in\":600}");
		var result = await Create(handler).Authorization.CreateMerchantTokenAsync("MC1", new MerchantTokenRequest { Actions = new() { "checkout" } });

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/tokens"));
		Assert.That(handler.Body, Is.EqualTo("{\"actions\":[\"checkout\"]}"));
		Assert.That(result.Content!.AccessToken, Is.EqualTo("t"));
		Assert.That(result.Content.ExpiresIn, Is.EqualTo(600));
	}

	[Test]
	public async Task ListSales_UsesPaginationQuery()
	{
		var handler = new StubHandler("{\"items\":[],\"pagination_token\":\"next\"}");
		var result = await Create(handler).Sales.ListAsync("MC1", paginationLimit: 20);

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/sales"));
		Assert.That(handler.Request.RequestUri.Query, Is.EqualTo("?pagination_limit=20"));
		Assert.That(result.Content!.PaginationToken, Is.EqualTo("next"));
	}

	[Test]
	public async Task GetSale_ReadsItemsTaxesAndPayments()
	{
		var handler = new StubHandler("{\"id\":\"s1\",\"currency\":{\"code\":\"EUR\",\"scale\":2},\"price\":{\"gross_amount\":1190,\"taxes\":[{\"percentage\":19,\"tax_amount\":190}]},\"items\":[{\"name\":\"Tea\",\"quantity\":1.5,\"references\":{\"catalog_source\":\"SUMUP\"}}],\"payments\":[{\"amount\":1190,\"status\":\"SUCCESSFUL\",\"card\":{\"last_4_digits\":\"4242\"}}],\"state\":\"CLOSED\"}");
		var result = await Create(handler).Sales.GetAsync("MC1", "s1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/sales/s1"));
		var sale = result.Content!;
		Assert.That(sale.Currency!.Scale, Is.EqualTo(2));
		Assert.That(sale.Price!.Taxes![0].TaxAmount, Is.EqualTo(190));
		Assert.That(sale.Items![0].Quantity, Is.EqualTo(1.5));
		Assert.That(sale.Payments![0].Card!.Last4Digits, Is.EqualTo("4242"));
	}

	[Test]
	public async Task SearchSales_SendsOnlySuppliedFilters()
	{
		var handler = new StubHandler("{\"items\":[{\"id\":\"s1\",\"total_amount\":500}],\"pagination_token\":null}");
		var result = await Create(handler).Sales.SearchAsync("MC1", new SaleSearchRequest
		{
			PaymentStatuses = new() { "PAID" },
			SalesChannels = new() { "POS" },
			PaginationLimit = 10
		});

		Assert.That(handler.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(handler.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/sales/search"));
		Assert.That(handler.Body, Is.EqualTo("{\"payment_statuses\":[\"PAID\"],\"sales_channels\":[\"POS\"],\"pagination_limit\":10}"));
		Assert.That(result.Content!.Items![0].TotalAmount, Is.EqualTo(500));
	}
}