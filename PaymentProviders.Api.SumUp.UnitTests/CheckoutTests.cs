#pragma warning disable CS0618 // The deprecated methods stay tested while the client offers them.
namespace PaymentProviders.Api.SumUp.UnitTests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Offline tests: the requests the client sends for checkout and payment-method operations.</summary>
public class CheckoutTests
{
	[Test]
	public async Task ListCheckouts_SendsTheReference()
	{
		var h = new RecordingHandler("[]");
		await h.Client().Checkouts.ListAsync("ref-1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/checkouts"));
		Assert.That(h.Query, Does.Contain("checkout_reference=ref-1"));
	}

	[Test]
	public async Task CreateCheckout_PostsTheCheckout()
	{
		var h = new RecordingHandler("{}");
		await h.Client().Checkouts.CreateAsync(new Checkout { Amount = 1.89, Currency = "EUR", CheckoutReference = "ref-1", MerchantCode = "MC1" });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/checkouts"));
		Assert.That(h.Body, Does.Contain("\"checkout_reference\":\"ref-1\""));
		Assert.That(h.Body, Does.Contain("\"merchant_code\":\"MC1\""));
	}

	[Test]
	public async Task RetrieveCheckout_GetsTheCheckout()
	{
		var h = new RecordingHandler("{\"id\":\"c1\"}");
		var result = await h.Client().Checkouts.GetAsync("c1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/checkouts/c1"));
		Assert.That(result.Content!.Id, Is.EqualTo("c1"));
	}

	[Test]
	public async Task DeactivateCheckout_DeletesTheCheckout()
	{
		var h = new RecordingHandler();
		await h.Client().Checkouts.DeactivateAsync("c1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/checkouts/c1"));
	}

	[Test]
	public async Task ProcessCheckout_PutsThePayment()
	{
		var h = new RecordingHandler();
		await h.Client().Checkouts.ProcessAsync("c1", new CheckoutToProcess { PaymentType = "card", Installments = 1 });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Put));
		Assert.That(h.Path, Is.EqualTo("/v0.1/checkouts/c1"));
		Assert.That(h.Body, Does.Contain("\"payment_type\":\"card\""));
	}

	[Test]
	public async Task GetCheckoutPaymentMethods_GetsThePaymentMethods()
	{
		var h = new RecordingHandler();
		await h.Client().Checkouts.GetPaymentMethodsAsync("c1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/checkouts/c1/payment-methods"));
	}

	[Test]
	public async Task GetAvailablePaymentMethods_SendsAmountAndCurrency()
	{
		var h = new RecordingHandler();
		await h.Client().Checkouts.ListAvailablePaymentMethodsAsync("MC1", 12.5, "EUR");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/payment-methods"));
		Assert.That(h.Query, Does.Contain("amount=12.5"));
		Assert.That(h.Query, Does.Contain("currency=EUR"));
	}
}
