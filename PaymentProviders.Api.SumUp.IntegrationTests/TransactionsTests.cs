#pragma warning disable CS0618 // The deprecated methods stay tested while the client offers them.
namespace PaymentProviders.Api.SumUp.IntegrationTests;

using System.Net;
using Dto;

public class TransactionsTests : TestsBase
{
	[Test]
	public async Task When_getting_financial_list_of_transactions_and_api_key_is_invalid_Then_return_unauthorized_response_with_specified_error_code_and_message()
	{
		var api = SumUpApiClient.Create("invalid api key");
		var transactions = await api.Transactions.ListFinancialAsync(new DateTime(2023, 6, 6), new DateTime(2023, 6, 8));
		
		Assert.That(transactions.IsSuccessStatusCode, Is.False);
		Assert.That(transactions.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(transactions.Errors, Is.Not.Null);
		Assert.That(transactions.Errors.Length, Is.GreaterThan(0));
		Assert.That(transactions.Errors[0].Message, Is.EqualTo("Unauthorized."));
	}
	
	[Test]
	public async Task When_getting_financial_list_of_transactions_and_api_key_is_missing_Then_return_unauthorized_response_with_specified_error_code_and_message()
	{
		var api = SumUpApiClient.Create("");
		
		var transactions = await api.Transactions.ListFinancialAsync(
			new DateTime(2023, 6, 6), new DateTime(2023, 6, 8));
		
		Assert.That(transactions.IsSuccessStatusCode, Is.False);
		Assert.That(transactions.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(transactions.Errors, Is.Not.Null);
		Assert.That(transactions.Errors.Length, Is.GreaterThan(0));
		Assert.That(transactions.Errors[0].Message, Is.EqualTo("Unauthorized."));
	}
	
	[Test]
	public async Task When_getting_financial_list_of_transactions_Then_return_ok_response_and_list_of_transactions()
	{
		var api = SumUpApiClient.Create(ApiKey);
		
		var transactions = await api.Transactions.ListFinancialAsync(
			new DateTime(2023, 6, 6), new DateTime(2023, 6, 8));
		
		Assert.That(transactions.IsSuccessStatusCode, Is.True);
		Assert.That(transactions.Content, Is.Not.Null);
		Assert.That(transactions.Content.Length, Is.GreaterThan(0));
	}
	
	[Test]
	public async Task When_getting_transaction_by_transaction_code_Then_return_ok_response_with_transaction_data()
	{
		var api = SumUpApiClient.Create(ApiKey);
		
		var transaction = await api.Transactions.GetLegacyAsync(transactionCode: "TDZQ9KGV96");
		
		Assert.That(transaction.IsSuccessStatusCode, Is.True);
		Assert.That(transaction.Content, Is.Not.Null);
	}
	
	[Test]
	public async Task When_getting_transaction_by_id_Then_return_ok_response_with_transaction_data()
	{
		var api = SumUpApiClient.Create(ApiKey);
		
		var transaction = await api.Transactions.GetLegacyAsync(id: "1ee046ec-2021-6e99-9d1b-7e02bfdaf839");
		
		Assert.That(transaction.IsSuccessStatusCode, Is.True);
		Assert.That(transaction.Content, Is.Not.Null);
	}
	
	[Test]
	public async Task When_getting_list_of_transactions_Then_return_ok_response_and_list_of_transactions()
	{
		var api = SumUpApiClient.Create(ApiKey);
		
		var transactions = await api.Transactions.ListLegacyAsync(
			changesSince: new DateTime(2023, 6, 6, 15, 59, 59), limit: 10);
		
		Assert.That(transactions.IsSuccessStatusCode, Is.True);
		Assert.That(transactions.Content, Is.Not.Null);
		Assert.That(transactions.Content.Items, Is.Not.Empty);
	}
}