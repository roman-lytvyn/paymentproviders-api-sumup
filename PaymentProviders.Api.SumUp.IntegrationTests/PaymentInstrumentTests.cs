#pragma warning disable CS0618 // The deprecated methods stay tested while the client offers them.
namespace PaymentProviders.Api.SumUp.IntegrationTests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Integration test of the whole payment-instrument lifecycle; it calls the SumUp sandbox.</summary>
public class PaymentInstrumentTests : TestsBase
{
	[Test]
	public async Task PaymentInstrument_CanBeCreatedListedAndDeactivated()
	{
		var customerId = $"sandbox-{Guid.NewGuid():N}";
		var created = await Api.Customers.CreateAsync(new Customer { CustomerId = customerId });
		Assert.That(created.IsSuccessStatusCode, Is.True, string.Join(";", created.Errors?.Select(e => e.Message) ?? []));

		var instrument = await Api.Customers.CreatePaymentInstrumentAsync(customerId, new PaymentInstrumentToCreate
		{
			Type = "card",
			Card = new CheckoutCard
			{
				Name = "Jane Doe",
				Number = "4000000000000002",
				ExpiryMonth = DateTime.Now.AddYears(1).ToString("MM"),
				ExpiryYear = DateTime.Now.AddYears(1).ToString("yyyy"),
				Cvv = "123"
			}
		});
		SkipIfAccountDoesNotAllow(instrument, System.Net.HttpStatusCode.BadRequest, "SumUp does not let this account save a card directly.");
		Assert.That(instrument.IsSuccessStatusCode, Is.True, Describe(instrument));
		var token = instrument.Content?.Token;
		Assert.That(token, Is.Not.Null);

		var listed = await Api.Customers.ListPaymentInstrumentsAsync(customerId);
		Assert.That(listed.IsSuccessStatusCode, Is.True);
		Assert.That(listed.Content!.Select(i => i.Token), Does.Contain(token));

		var deactivated = await Api.Customers.DeactivatePaymentInstrumentAsync(customerId, token!);
		Assert.That(deactivated.IsSuccessStatusCode, Is.True);
	}
}
