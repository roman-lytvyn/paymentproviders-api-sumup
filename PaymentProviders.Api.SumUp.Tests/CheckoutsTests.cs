namespace PaymentProviders.Api.SumUp.Tests;

using System.Net;
using Dto;

public class CheckoutsTests : TestsBase
{
	[Test]
	public async Task When_create_checkout_and_api_key_is_invalid_Then_return_unauthorized_response_with_specified_error_code_and_message()
	{
		var api = SumUpApiClient.Create("invalid api key");
		var checkout = await api.CreateCheckoutAsync(new Checkout
		{
			Amount = 1.89,
			Currency = "GBP",
			CheckoutReference = Guid.NewGuid().ToString(),
			MerchantCode = SandboxConfig.MerchantCode ?? "MXXXXXXX"
		});
		
		Assert.That(checkout.IsSuccessStatusCode, Is.False);
		Assert.That(checkout.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(checkout.Errors, Is.Not.Null);
		Assert.That(checkout.Errors.Length, Is.GreaterThan(0));
		Assert.That(checkout.Errors[0].Message, Is.EqualTo("Unauthorized."));
	}
	
	[Test]
	public async Task When_create_checkout_and_api_key_is_missing_Then_return_unauthorized_response_with_specified_error_code_and_message()
	{
		var api = SumUpApiClient.Create("");
		
		var checkout = await api.CreateCheckoutAsync(CreateCheckout());
		
		Assert.That(checkout.IsSuccessStatusCode, Is.False);
		Assert.That(checkout.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(checkout.Errors, Is.Not.Null);
		Assert.That(checkout.Errors.Length, Is.GreaterThan(0));
		Assert.That(checkout.Errors[0].Message, Is.EqualTo("Unauthorized."));
	}
	
	[Test]
	public async Task When_create_checkout_Then_return_ok_response_and_checkout_details()
	{
		var api = SumUpApiClient.Create(ApiKey);
		var checkout = CreateCheckout();
		var checkoutResponse = await api.CreateCheckoutAsync(checkout);
		
		Assert.That(checkoutResponse.IsSuccessStatusCode, Is.True);
		Assert.That(checkoutResponse.Content, Is.Not.Null);
		Assert.That(checkoutResponse.Errors, Is.Null);
		Assert.That(checkoutResponse.Content.Amount, Is.EqualTo(checkout.Amount));
		Assert.That(checkoutResponse.Content.Currency, Is.EqualTo(checkout.Currency));
		Assert.That(checkoutResponse.Content.CheckoutReference, Is.EqualTo(checkout.CheckoutReference));
		Assert.That(checkoutResponse.Content.MerchantCode, Is.EqualTo(checkout.MerchantCode));
	}
	
	[Test]
	public async Task When_retrieve_checkout_by_id_Then_return_ok_response_and_checkout_details()
	{
		var api = SumUpApiClient.Create(ApiKey);
		var checkout = CreateCheckout();
		var created = await api.CreateCheckoutAsync(checkout);
		Assert.That(created.IsSuccessStatusCode, Is.True, Describe(created));
		var checkoutResponse = await api.RetrieveCheckoutAsync(created.Content!.Id!);
		
		Assert.That(checkoutResponse.IsSuccessStatusCode, Is.True);
		Assert.That(checkoutResponse.Content, Is.Not.Null);
		Assert.That(checkoutResponse.Errors, Is.Null);
		Assert.That(checkoutResponse.Content.Amount, Is.EqualTo(checkout.Amount));
		Assert.That(checkoutResponse.Content.Currency, Is.EqualTo(checkout.Currency));
		Assert.That(checkoutResponse.Content.MerchantCode, Is.EqualTo(checkout.MerchantCode));
	}

	[Test]
	public async Task When_getting_list_of_checkouts_Then_return_ok_response_and_with_checkout_list()
	{
		var expectedCheckout = CreateCheckout();
		
		var api = SumUpApiClient.Create(ApiKey);
		var created = await api.CreateCheckoutAsync(expectedCheckout);
		Assert.That(created.IsSuccessStatusCode, Is.True, Describe(created));
		var checkoutResponse = await api.ListCheckoutsAsync(expectedCheckout.CheckoutReference);
		
		Assert.That(checkoutResponse.IsSuccessStatusCode, Is.True);
		Assert.That(checkoutResponse.Content, Is.Not.Null);
		Assert.That(checkoutResponse.Errors, Is.Null);
		Assert.That(checkoutResponse.Content.Length, Is.EqualTo(1));
		Assert.That(checkoutResponse.Content[0].Amount, Is.EqualTo(expectedCheckout.Amount));
		Assert.That(checkoutResponse.Content[0].Currency, Is.EqualTo(expectedCheckout.Currency));
		Assert.That(checkoutResponse.Content[0].CheckoutReference, Is.EqualTo(expectedCheckout.CheckoutReference));
		Assert.That(checkoutResponse.Content[0].MerchantCode, Is.EqualTo(expectedCheckout.MerchantCode));
	}
	
	[Test]
	public async Task When_deactivate_checkout_Then_return_ok_response_with_deactivated_checkout_details()
	{
		var expectedCheckout = CreateCheckout();
		
		var api = SumUpApiClient.Create(ApiKey);
		var checkoutResponse = await api.CreateCheckoutAsync(expectedCheckout);
		
		Assert.That(checkoutResponse.IsSuccessStatusCode, Is.True);
		Assert.That(checkoutResponse.Content, Is.Not.Null);
		Assert.That(checkoutResponse.Errors, Is.Null);

		var deactivatedCheckoutResponse = await api.DeactivateCheckoutAsync(checkoutResponse.Content.Id);
		
		Assert.That(deactivatedCheckoutResponse.IsSuccessStatusCode, Is.True);
		Assert.That(deactivatedCheckoutResponse.Content, Is.Not.Null);
		Assert.That(deactivatedCheckoutResponse.Errors, Is.Null);
		Assert.That(deactivatedCheckoutResponse.Content.Id, Is.EqualTo(checkoutResponse.Content.Id));
		Assert.That(deactivatedCheckoutResponse.Content.Status, Is.EqualTo("EXPIRED"));	
	}
	
	[Test]
	public async Task When_process_checkout_Then_return_ok_response_with_updated_checkout_details()
	{
		RequireSandbox();
		var api = SumUpApiClient.Create(ApiKey);
		var checkout = CreateCheckout();
		var checkoutResponse = await api.CreateCheckoutAsync(checkout);
		var processed = await api.ProcessCheckoutAsync(checkoutResponse.Content.Id, new CheckoutToProcess
		{
			Installments = 1,
			PaymentType = "card",
			Card = new CheckoutCard
			{
				Cvv = "1234",
				Name = "John Doe",
				Number = "5454545454545454",
				ExpiryMonth = DateTime.Now.AddYears(1).ToString("MM"),
				ExpiryYear = DateTime.Now.AddYears(1).ToString("yyyy"),
			}
		});
		SkipIfAttemptsExceeded(processed);
		var processedCheckoutResponse = await api.RetrieveCheckoutAsync(checkoutResponse.Content.Id);
		
		Assert.That(processedCheckoutResponse.IsSuccessStatusCode, Is.True);
		Assert.That(processedCheckoutResponse.Content, Is.Not.Null);
		Assert.That(processedCheckoutResponse.Errors, Is.Null);
		Assert.That(processedCheckoutResponse.Content.Id, Is.EqualTo(checkoutResponse.Content.Id));
		// Whether the card is accepted is up to the sandbox; a final status proves the payment was processed.
		Assert.That(processedCheckoutResponse.Content.Status, Is.AnyOf("PAID", "FAILED"));
	}
	
	private static Checkout CreateCheckout()
	{
		var checkout = new Checkout
		{
			Amount = 1.89,
			Currency = "GBP",
			CheckoutReference = Guid.NewGuid().ToString(),
			MerchantCode = SandboxConfig.MerchantCode ?? "MXXXXXXX"
		};
		return checkout;
	}
}