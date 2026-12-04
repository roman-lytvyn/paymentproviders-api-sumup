#pragma warning disable CS0618 // The deprecated methods stay tested while the client offers them.
namespace PaymentProviders.Api.SumUp.IntegrationTests;

using System.Net;

public class PayoutsTests : TestsBase
{
	[Test]
	public async Task When_getting_payout_list_and_api_key_is_invalid_Then_return_unauthorized_response_with_specified_error_code_and_message()
	{
		var api = SumUpApiClient.Create("invalid api key");
		var payouts = await api.Payouts.ListLegacyAsync(new DateTime(2023, 6, 6), new DateTime(2023, 6, 8));
		
		Assert.That(payouts.IsSuccessStatusCode, Is.False);
		Assert.That(payouts.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(payouts.Errors, Is.Not.Null);
		Assert.That(payouts.Errors.Length, Is.GreaterThan(0));
		Assert.That(payouts.Errors[0].Message, Is.EqualTo("Unauthorized."));
	}
	
	[Test]
	public async Task When_getting_payout_list_and_api_key_is_missing_Then_return_unauthorized_response_with_specified_error_code_and_message()
	{
		var api = SumUpApiClient.Create("");
		
		var payouts = await api.Payouts.ListLegacyAsync(
			new DateTime(2023, 6, 6), new DateTime(2023, 6, 8));
		
		Assert.That(payouts.IsSuccessStatusCode, Is.False);
		Assert.That(payouts.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(payouts.Errors, Is.Not.Null);
		Assert.That(payouts.Errors.Length, Is.GreaterThan(0));
		Assert.That(payouts.Errors[0].Message, Is.EqualTo("Unauthorized."));
	}
	
	[Test]
	public async Task When_getting_payout_list_Then_return_ok_response_and_list_of_payouts()
	{
		var api = SumUpApiClient.Create(ApiKey);
		
		var payouts = await api.Payouts.ListLegacyAsync(
			new DateTime(2023, 6, 6), new DateTime(2023, 6, 8));
		
		Assert.That(payouts.IsSuccessStatusCode, Is.True);
		Assert.That(payouts.Content, Is.Not.Null);
		Assert.That(payouts.Errors, Is.Null);
		Assert.That(payouts.Content.Length, Is.GreaterThan(0));
	}
}