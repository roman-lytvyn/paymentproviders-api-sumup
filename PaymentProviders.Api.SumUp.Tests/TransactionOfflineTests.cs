#pragma warning disable CS0618 // The deprecated operations are still part of the client and are tested too.
namespace PaymentProviders.Api.SumUp.Tests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Offline tests: the requests the client sends for transaction, receipt, refund, payout and sale operations.</summary>
[Category("Offline")]
public class TransactionOfflineTests
{
	private static readonly DateTime Start = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
	private static readonly DateTime End = new(2024, 1, 31, 0, 0, 0, DateTimeKind.Utc);

	[Test]
	public async Task RetrieveTransaction_SendsTheIdentifiers()
	{
		var h = new RecordingHandler();
		await h.Client().RetrieveTransactionAsync(id: "tx1", transactionCode: "TC1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/transactions"));
		Assert.That(h.Query, Does.Contain("id=tx1"));
		Assert.That(h.Query, Does.Contain("transaction_code=TC1"));
	}

	[Test]
	public async Task ListTransactions_SendsTheOrderAndLimit()
	{
		var h = new RecordingHandler();
		await h.Client().ListTransactionsAsync(SortOrder.Desc, 5);
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/transactions/history"));
		Assert.That(h.Query, Does.Contain("order=desc"));
		Assert.That(h.Query, Does.Contain("limit=5"));
	}

	[Test]
	public async Task ListFinancialTransactions_SendsTheDateRange()
	{
		var h = new RecordingHandler("[]");
		await h.Client().ListFinancialTransactionsAsync(Start, End, ExportFormat.Json, 10, SortOrder.Asc);
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/financials/transactions"));
		Assert.That(h.Query, Does.Contain("start_date=2024-01-01"));
		Assert.That(h.Query, Does.Contain("end_date=2024-01-31"));
		Assert.That(h.Query, Does.Contain("limit=10"));
	}

	[Test]
	public async Task ListPayouts_SendsTheDateRange()
	{
		var h = new RecordingHandler("[]");
		await h.Client().ListPayoutsAsync(Start, End);
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/financials/payouts"));
		Assert.That(h.Query, Does.Contain("start_date=2024-01-01"));
		Assert.That(h.Query, Does.Contain("end_date=2024-01-31"));
	}

	[Test]
	public async Task RefundTransaction_PostsTheAmountInTheBody()
	{
		var h = new RecordingHandler();
		await h.Client().RefundTransactionAsync("tx1", 2.5);
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/refund/tx1"));
		Assert.That(h.Body, Is.EqualTo("{\"amount\":2.5}"));
		Assert.That(h.Query, Is.Empty);
	}

	[Test]
	public async Task RetrieveReceiptDetails_SendsTheMerchantAndEvent()
	{
		var h = new RecordingHandler();
		await h.Client().RetrieveReceiptDetailsAsync("tx1", "MC1", 7);
		Assert.That(h.Path, Is.EqualTo("/v0.1/receipts/tx1"));
		Assert.That(h.Query, Does.Contain("mid=MC1"));
		Assert.That(h.Query, Does.Contain("tx_event_id=7"));
	}

	[Test]
	public async Task GetReceipt_SendsTheMerchantAndEvent()
	{
		var h = new RecordingHandler();
		await h.Client().GetReceiptAsync("tx1", "MC1", 7);
		Assert.That(h.Path, Is.EqualTo("/v1.1/receipts/tx1"));
		Assert.That(h.Query, Does.Contain("mid=MC1"));
		Assert.That(h.Query, Does.Contain("tx_event_id=7"));
	}

	[Test]
	public async Task GetTransaction_SendsTheIdentifiers()
	{
		var h = new RecordingHandler();
		await h.Client().GetTransactionAsync("MC1", id: "tx1", clientTransactionId: "ct1");
		Assert.That(h.Path, Is.EqualTo("/v2.1/merchants/MC1/transactions"));
		Assert.That(h.Query, Does.Contain("id=tx1"));
		Assert.That(h.Query, Does.Contain("client_transaction_id=ct1"));
	}

	[Test]
	public async Task ListTransactionsHistory_SendsTheFilters()
	{
		var h = new RecordingHandler();
		await h.Client().ListTransactionsHistoryAsync("MC1", HistoryOrder.Descending, 20, statuses: ["SUCCESSFUL"], types: ["PAYMENT"]);
		Assert.That(h.Path, Is.EqualTo("/v2.1/merchants/MC1/transactions/history"));
		Assert.That(h.Query, Does.Contain("order=descending"));
		Assert.That(h.Query, Does.Contain("limit=20"));
		Assert.That(h.Query, Does.Contain("statuses%5B%5D=SUCCESSFUL"));
		Assert.That(h.Query, Does.Contain("types%5B%5D=PAYMENT"));
	}

	[Test]
	public async Task ListMerchantPayouts_SendsTheDateRange()
	{
		var h = new RecordingHandler("[]");
		await h.Client().ListMerchantPayoutsAsync("MC1", Start, End, limit: 3);
		Assert.That(h.Path, Is.EqualTo("/v1.0/merchants/MC1/payouts"));
		Assert.That(h.Query, Does.Contain("start_date=2024-01-01"));
		Assert.That(h.Query, Does.Contain("limit=3"));
	}

	[Test]
	public async Task ListSales_SendsThePagination()
	{
		var h = new RecordingHandler();
		await h.Client().ListSalesAsync("MC1", "page-2", 25);
		Assert.That(h.Path, Is.EqualTo("/v1.0/merchants/MC1/sales"));
		Assert.That(h.Query, Does.Contain("pagination_token=page-2"));
		Assert.That(h.Query, Does.Contain("pagination_limit=25"));
	}

	[Test]
	public async Task GetSale_GetsTheSale()
	{
		var h = new RecordingHandler();
		await h.Client().GetSaleAsync("MC1", "sale1");
		Assert.That(h.Path, Is.EqualTo("/v1.0/merchants/MC1/sales/sale1"));
	}

	[Test]
	public async Task SearchSales_PostsTheFilters()
	{
		var h = new RecordingHandler();
		await h.Client().SearchSalesAsync("MC1", new SaleSearchRequest { SaleStatuses = ["COMPLETED"], PaginationLimit = 10 });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v1.0/merchants/MC1/sales/search"));
		Assert.That(h.Body, Does.Contain("COMPLETED"));
	}
}
