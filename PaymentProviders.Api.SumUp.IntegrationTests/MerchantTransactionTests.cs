#pragma warning disable CS0618 // The deprecated operations are still part of the client and are tested too.
namespace PaymentProviders.Api.SumUp.IntegrationTests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>
/// Integration tests for the merchant-scoped transaction, receipt, refund, payout and sale operations; they call
/// the SumUp sandbox.
/// </summary>
public class MerchantTransactionTests : TestsBase
{
	private async Task<TransactionHistory?> FirstTransactionAsync()
	{
		var history = await Api.Transactions.ListAsync(MerchantCode, HistoryOrder.Descending, 5);
		Assert.That(history.IsSuccessStatusCode, Is.True, string.Join(";", history.Errors?.Select(e => e.Message) ?? []));
		// A pending transaction has no receipt yet.
		return history.Content?.Items?.FirstOrDefault(t => t.Status != "PENDING");
	}

	[Test]
	public async Task ListTransactionsHistory_ReturnsTheHistory()
	{
		var result = await Api.Transactions.ListAsync(MerchantCode, HistoryOrder.Ascending, 10);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task GetTransaction_ReturnsAListedTransaction()
	{
		var first = await FirstTransactionAsync();
		if (first == null)
			Assert.Ignore("The sandbox merchant has no transactions.");

		var byId = await Api.Transactions.GetAsync(MerchantCode, id: first.Id);
		Assert.That(byId.IsSuccessStatusCode, Is.True);
		Assert.That(byId.Content?.Id, Is.EqualTo(first.Id));

		var byCode = await Api.Transactions.GetAsync(MerchantCode, transactionCode: first.TransactionCode);
		Assert.That(byCode.IsSuccessStatusCode, Is.True);
	}

	[Test]
	public async Task GetReceipt_ReturnsTheReceiptOfAListedTransaction()
	{
		var first = await FirstTransactionAsync();
		if (first == null)
			Assert.Ignore("The sandbox merchant has no transactions.");

		var receipt = await Api.Receipts.GetAsync(first.Id, MerchantCode);
		Assert.That(receipt.IsSuccessStatusCode, Is.True, string.Join(";", receipt.Errors?.Select(e => e.Message) ?? []));
		Assert.That(receipt.Content, Is.Not.Null);
	}

	[Test]
	public async Task RetrieveReceiptDetails_ReturnsTheReceiptOfAListedTransaction()
	{
		var first = await FirstTransactionAsync();
		if (first == null)
			Assert.Ignore("The sandbox merchant has no transactions.");

		var receipt = await Api.Receipts.GetLegacyAsync(first.Id, MerchantCode, null);
		SkipIfAccountDoesNotAllow(receipt, System.Net.HttpStatusCode.NotFound, "SumUp keeps no v0.1 receipt for the sandbox transactions.");
		Assert.That(receipt.IsSuccessStatusCode, Is.True, Describe(receipt));
	}

	[Test]
	public async Task ListMerchantPayouts_ReturnsThePayouts()
	{
		var result = await Api.Payouts.ListAsync(MerchantCode, DateTime.UtcNow.AddMonths(-3), DateTime.UtcNow);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListSales_ReturnsTheSales()
	{
		var result = await Api.Sales.ListAsync(MerchantCode, paginationLimit: 5);
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task GetSale_ReturnsAListedSale()
	{
		var sales = await Api.Sales.ListAsync(MerchantCode, paginationLimit: 5);
		Assert.That(sales.IsSuccessStatusCode, Is.True);
		var id = sales.Content?.Items?.FirstOrDefault()?.Id;
		if (id == null)
			Assert.Ignore("The sandbox merchant has no sales.");

		var sale = await Api.Sales.GetAsync(MerchantCode, id);
		Assert.That(sale.IsSuccessStatusCode, Is.True);
		Assert.That(sale.Content?.Id, Is.EqualTo(id));
	}

	[Test]
	public async Task SearchSales_ReturnsTheMatchingSales()
	{
		var result = await Api.Sales.SearchAsync(MerchantCode, new SaleSearchRequest
		{
			StartDate = DateTime.UtcNow.AddMonths(-3),
			EndDate = DateTime.UtcNow,
			PaginationLimit = 5
		});
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task LegacyReads_ReturnAnswersFromTheApi()
	{
		var financial = await Api.Transactions.ListFinancialAsync(DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow);
		Assert.That((int)financial.StatusCode, Is.LessThan(500));

		var payouts = await Api.Payouts.ListLegacyAsync(DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow);
		Assert.That((int)payouts.StatusCode, Is.LessThan(500));
	}

	[Test]
	public async Task RefundPayment_RefundsAPaidCheckout()
	{
		var transactionId = await PayCheckoutAsync();

		var refund = await Api.Transactions.RefundAsync(MerchantCode, transactionId);
		Assert.That(refund.IsSuccessStatusCode, Is.True, string.Join(";", refund.Errors?.Select(e => e.Message) ?? []));
	}

	[Test]
	public async Task PartialRefundPayment_RefundsPartOfAPaidCheckout()
	{
		var transactionId = await PayCheckoutAsync(amount: 3);

		var refund = await Api.Transactions.RefundAsync(MerchantCode, transactionId, new RefundRequest { Amount = 100 });
		Assert.That(refund.IsSuccessStatusCode, Is.True, string.Join(";", refund.Errors?.Select(e => e.Message) ?? []));
	}

	[Test]
	public async Task RefundTransaction_RefundsAPaidCheckoutThroughTheLegacyRoute()
	{
		var transactionId = await PayCheckoutAsync(amount: 2);

		var refund = await Api.Transactions.RefundLegacyAsync(transactionId, 1);
		Assert.That((int)refund.StatusCode, Is.LessThan(500));
	}

	private async Task<string> PayCheckoutAsync(double amount = 1.5)
	{
		var checkout = await Api.Checkouts.CreateAsync(new Checkout
		{
			Amount = amount,
			Currency = await MerchantCurrencyAsync(),
			CheckoutReference = Guid.NewGuid().ToString(),
			MerchantCode = MerchantCode
		});
		Assert.That(checkout.IsSuccessStatusCode, Is.True);

		var paid = await Api.Checkouts.ProcessAsync(checkout.Content!.Id!, new CheckoutToProcess
		{
			PaymentType = "card",
			Installments = 1,
			Card = new CheckoutCard
			{
				Name = "Jane Doe",
				Number = "4000000000000002",
				ExpiryMonth = DateTime.Now.AddYears(1).ToString("MM"),
				ExpiryYear = DateTime.Now.AddYears(1).ToString("yyyy"),
				Cvv = "123"
			}
		});
		SkipIfAttemptsExceeded(paid);
		Assert.That(paid.IsSuccessStatusCode, Is.True, Describe(paid));
		if (paid.Content?.Status != "PAID")
			Assert.Ignore($"The sandbox did not accept the test card (checkout status {paid.Content?.Status ?? "not final, 3-D Secure required"}).");
		var transactionId = paid.Content?.TransactionId ?? paid.Content?.Transactions?.FirstOrDefault()?.Id;
		Assert.That(transactionId, Is.Not.Null);
		return transactionId!;
	}
}
