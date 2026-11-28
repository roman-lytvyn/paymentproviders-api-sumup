namespace PaymentProviders.Api.SumUp.Tests;

using System.Net;
using System.Text;
using PaymentProviders.Api.SumUp.Dto;

/// <summary>
/// Offline tests: they check the HTTP requests the client sends and how it reads responses, without calling SumUp.
/// </summary>
[Category("Offline")]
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
		var result = await Create(handler).UpdateCheckoutAsync("c1", new CheckoutUpdate { Amount = 12.5, Description = "x" });

		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(handler.Request!.Method, Is.EqualTo(new HttpMethod("PATCH")));
		Assert.That(handler.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/checkouts/c1"));
		Assert.That(handler.Body, Is.EqualTo("{\"amount\":12.5,\"description\":\"x\"}"));
		Assert.That(handler.Request.Headers.Authorization!.Scheme, Is.EqualTo("Bearer"));
	}

	[Test]
	public async Task CreateApplePaySession_SendsPutAndReturnsRawObject()
	{
		var handler = new StubHandler("{\"epochTimestamp\":1}");
		var result = await Create(handler).CreateApplePaySessionAsync("c1",
			new ApplePaySessionRequest { Context = "example.com", Target = "https://apple.example/start" });

		Assert.That(handler.Request!.Method, Is.EqualTo(HttpMethod.Put));
		Assert.That(handler.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v0.2/checkouts/c1/apple-pay-session"));
		Assert.That(handler.Body, Is.EqualTo("{\"context\":\"example.com\",\"target\":\"https://apple.example/start\"}"));
		Assert.That((long?)result.Content!["epochTimestamp"], Is.EqualTo(1));
	}

	[Test]
	public async Task RefundPayment_PartialRefundSendsAmountInMinorUnits()
	{
		var handler = new StubHandler("{}", HttpStatusCode.Created);
		var result = await Create(handler).RefundPaymentAsync("MC1", "tx-1", new RefundRequest { Amount = 500 });

		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(handler.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(handler.Request.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/payments/tx-1/refunds"));
		Assert.That(handler.Body, Is.EqualTo("{\"amount\":500}"));
	}

	[Test]
	public async Task RefundPayment_FullRefundSendsNoBody()
	{
		var handler = new StubHandler("{}", HttpStatusCode.Created);
		await Create(handler).RefundPaymentAsync("MC1", "tx-1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/payments/tx-1/refunds"));
		Assert.That(string.IsNullOrEmpty(handler.Body) || handler.Body == "null", Is.True);
	}

	[Test]
	public async Task GetTransaction_UsesMerchantScopedPathAndQuery()
	{
		var handler = new StubHandler("{\"id\":\"t1\",\"fee_amount\":0.5,\"client_transaction_id\":\"cti\"}");
		var result = await Create(handler).GetTransactionAsync("MC1", transactionCode: "TEENSK4W2K");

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
		var result = await Create(handler).ListTransactionsHistoryAsync("MC1",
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
		await Create(handler).ListMerchantPayoutsAsync("MC1", new DateTime(2024, 1, 1), new DateTime(2024, 1, 31));

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1.0/merchants/MC1/payouts"));
		Assert.That(handler.Request.RequestUri.Query, Is.EqualTo("?start_date=2024-01-01&end_date=2024-01-31"));
	}

	[Test]
	public async Task GetReceipt_SendsMerchantCodeAsMid()
	{
		var handler = new StubHandler("{}");
		await Create(handler).GetReceiptAsync("TS7HDYLSKD", "MC1", 42);

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v1.1/receipts/TS7HDYLSKD"));
		Assert.That(handler.Request.RequestUri.Query, Is.EqualTo("?mid=MC1&tx_event_id=42"));
	}

	[Test]
	public async Task CreateReaderGoCheckout_SendsAmountAndIdempotencyKey()
	{
		var handler = new StubHandler("{\"data\":{\"client_transaction_id\":\"cti\",\"transaction_code\":\"TC\"}}");
		var result = await Create(handler).CreateReaderGoCheckoutAsync("MC1", "rdr_1", new ReaderGoCheckoutRequest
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
		var result = await Create(handler).GetReaderStatusAsync("MC1", "rdr_1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/status"));
		Assert.That(result.Content!.Data!.State, Is.EqualTo("IDLE"));
		Assert.That(result.Content.Data.Status, Is.EqualTo("ONLINE"));
		Assert.That(result.Content.Data.BatteryLevel, Is.EqualTo(10.5));
	}

	[Test]
	public async Task ReaderSettings_GetAndUpdate()
	{
		var getHandler = new StubHandler("{\"data\":{\"menu_lock\":{\"enabled\":true,\"passcode\":\"1234\"}}}");
		var settings = await Create(getHandler).GetReaderSettingsAsync("MC1", "rdr_1");
		Assert.That(getHandler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/settings"));
		Assert.That(settings.Content!.Data!.MenuLock!.Enabled, Is.True);

		var patchHandler = new StubHandler("{\"data\":{\"status\":\"applied\",\"menu_lock\":{\"enabled\":false}}}");
		var updated = await Create(patchHandler).UpdateReaderSettingsAsync("MC1", "rdr_1",
			new ReaderSettingsToUpdate { MenuLock = new ReaderMenuLock { Enabled = false } });
		Assert.That(patchHandler.Request!.Method, Is.EqualTo(new HttpMethod("PATCH")));
		Assert.That(patchHandler.Body, Is.EqualTo("{\"menu_lock\":{\"enabled\":false}}"));
		Assert.That(updated.Content!.Data!.Status, Is.EqualTo("applied"));
	}

	[Test]
	public async Task GetReaderCheckout_ReadsCheckoutState()
	{
		var handler = new StubHandler("{\"data\":{\"checkout_id\":\"co1\",\"client_transaction_id\":\"cti\",\"status\":\"pending\",\"payment_status\":null,\"total_amount\":{\"currency\":\"EUR\",\"value\":10000},\"valid_until\":null}}");
		var result = await Create(handler).GetReaderCheckoutAsync("MC1", "rdr_1", "co1");

		Assert.That(handler.Request!.RequestUri!.AbsolutePath, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/checkout/co1"));
		Assert.That(result.Content!.Data!.Status, Is.EqualTo("pending"));
		Assert.That(result.Content.Data.TotalAmount!.Value, Is.EqualTo(10000));
		Assert.That(result.Content.Data.ValidUntil, Is.Null);
	}
}
