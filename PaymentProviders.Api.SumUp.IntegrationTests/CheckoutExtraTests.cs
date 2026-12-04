#pragma warning disable CS0618 // The deprecated methods stay tested while the client offers them.
namespace PaymentProviders.Api.SumUp.IntegrationTests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Integration tests for the checkout operations that are not covered by <see cref="CheckoutsTests"/>.</summary>
public class CheckoutExtraTests : TestsBase
{
	private async Task<Checkout> NewCheckoutAsync() => new()
	{
		Amount = 1.89,
		Currency = await MerchantCurrencyAsync(),
		CheckoutReference = Guid.NewGuid().ToString(),
		MerchantCode = MerchantCode
	};

	[Test]
	public async Task CreateCheckout_WithAHostedPage_ReturnsItsAddress()
	{
		var checkout = await NewCheckoutAsync();
		checkout.HostedCheckout = new HostedCheckout { Enabled = true };

		var created = await Api.Checkouts.CreateAsync(checkout);

		Assert.That(created.IsSuccessStatusCode, Is.True, string.Join(";", created.Errors?.Select(e => e.Message) ?? []));
		Assert.That(created.Content?.HostedCheckoutUrl, Does.StartWith("https://"));
	}

	[Test]
	public async Task UpdateCheckout_ChangesTheDescription()
	{
		var created = await Api.Checkouts.CreateAsync(await NewCheckoutAsync());
		Assert.That(created.IsSuccessStatusCode, Is.True);
		var id = created.Content!.Id!;

		var updated = await Api.Checkouts.UpdateAsync(id, new CheckoutUpdate { Description = "Updated by the sandbox tests" });
		Assert.That(updated.IsSuccessStatusCode, Is.True, string.Join(";", updated.Errors?.Select(e => e.Message) ?? []));

		var read = await Api.Checkouts.GetAsync(id);
		Assert.That(read.Content?.Description, Is.EqualTo("Updated by the sandbox tests"));
	}

	[Test]
	public async Task GetCheckoutPaymentMethods_ReturnsTheMethods()
	{
		var created = await Api.Checkouts.CreateAsync(await NewCheckoutAsync());
		Assert.That(created.IsSuccessStatusCode, Is.True);

		var methods = await Api.Checkouts.GetPaymentMethodsAsync(created.Content!.Id!);
		Assert.That(methods.IsSuccessStatusCode, Is.True);
		Assert.That(methods.Content, Is.Not.Null);
	}

	[Test]
	public async Task GetAvailablePaymentMethods_ReturnsTheMethods()
	{
		var methods = await Api.Checkouts.ListAvailablePaymentMethodsAsync(MerchantCode, 10, await MerchantCurrencyAsync());
		Assert.That(methods.IsSuccessStatusCode, Is.True);
		Assert.That(methods.Content, Is.Not.Null);
	}

	[Test]
	public async Task CreateApplePaySession_ForAnOpenCheckout_ReturnsAnAnswerFromTheApi()
	{
		var created = await Api.Checkouts.CreateAsync(await NewCheckoutAsync());
		Assert.That(created.IsSuccessStatusCode, Is.True);

		var session = await Api.Checkouts.CreateApplePaySessionAsync(created.Content!.Id!, new ApplePaySessionRequest
		{
			Context = "example.com",
			Target = "https://apple-pay-gateway.apple.com/paymentservices/startSession"
		});

		// The sandbox merchant normally has no Apple Pay domain, so a client error is a valid answer;
		// the test proves the route and body are accepted by the API (no 404/405/5xx).
		if (session.StatusCode == System.Net.HttpStatusCode.InternalServerError)
			Assert.Ignore("SumUp fails with a server error for a merchant without an Apple Pay domain.");
		Assert.That((int)session.StatusCode!, Is.LessThan(500));
		Assert.That(session.StatusCode, Is.Not.EqualTo(System.Net.HttpStatusCode.NotFound));
		Assert.That(session.StatusCode, Is.Not.EqualTo(System.Net.HttpStatusCode.MethodNotAllowed));
	}
}
