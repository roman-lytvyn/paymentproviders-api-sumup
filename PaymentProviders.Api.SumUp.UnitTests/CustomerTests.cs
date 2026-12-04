#pragma warning disable CS0618 // The deprecated methods stay tested while the client offers them.
namespace PaymentProviders.Api.SumUp.UnitTests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Offline tests: the requests the client sends for customer and payment-instrument operations.</summary>
public class CustomerTests
{
	[Test]
	public async Task CreateCustomer_PostsTheCustomer()
	{
		var h = new RecordingHandler();
		await h.Client().Customers.CreateAsync(new Customer { CustomerId = "cust-1" });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/customers"));
		Assert.That(h.Body, Does.Contain("\"customer_id\":\"cust-1\""));
	}

	[Test]
	public async Task RetrieveCustomer_GetsTheCustomer()
	{
		var h = new RecordingHandler();
		await h.Client().Customers.GetAsync("cust-1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/customers/cust-1"));
	}

	[Test]
	public async Task UpdateCustomer_PutsToTheCustomerId()
	{
		var h = new RecordingHandler();
		await h.Client().Customers.UpdateAsync(new Customer { CustomerId = "cust-1" });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Put));
		Assert.That(h.Path, Is.EqualTo("/v0.1/customers/cust-1"));
	}

	[Test]
	public async Task ListPaymentInstruments_GetsTheInstruments()
	{
		var h = new RecordingHandler("[]");
		await h.Client().Customers.ListPaymentInstrumentsAsync("cust-1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/customers/cust-1/payment-instruments"));
	}

	[Test]
	public async Task CreatePaymentInstrument_PostsTheCard()
	{
		var h = new RecordingHandler();
		await h.Client().Customers.CreatePaymentInstrumentAsync("cust-1", new PaymentInstrumentToCreate { Type = "card" });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/customers/cust-1/payment-instruments"));
		Assert.That(h.Body, Does.Contain("\"type\":\"card\""));
	}

	[Test]
	public async Task DeactivatePaymentInstrument_DeletesTheToken()
	{
		var h = new RecordingHandler();
		await h.Client().Customers.DeactivatePaymentInstrumentAsync("cust-1", "tok-1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/customers/cust-1/payment-instruments/tok-1"));
	}
}
