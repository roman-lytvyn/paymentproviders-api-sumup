namespace PaymentProviders.Api.SumUp.IntegrationTests;

using Dto;
using Newtonsoft.Json;

/// <summary>
/// Real notifications SumUp sends to the <c>return_url</c> of a checkout. Skipped when no inbox is configured, see
/// <see cref="WebhookInbox"/>.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	[Test]
	public async Task PaidCheckout_NotifiesItsReturnUrl()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");

		await using var inbox = await WebhookInbox.ConnectAsync("sumup");
		var created = await Api.Checkouts.CreateAsync(new Checkout
		{
			Amount = 1.89,
			Currency = await MerchantCurrencyAsync(),
			CheckoutReference = Guid.NewGuid().ToString(),
			MerchantCode = MerchantCode,
			ReturnUrl = inbox.Url
		});
		Assert.That(created.IsSuccessStatusCode, Is.True, Describe(created));
		var id = created.Content!.Id!;

		var processed = await Api.Checkouts.ProcessAsync(id, new CheckoutToProcess
		{
			Installments = 1,
			PaymentType = "card",
			Card = new CheckoutCard
			{
				Cvv = "123",
				Name = "Jane Doe",
				Number = "4111111111111111",
				ExpiryMonth = DateTime.Now.AddYears(1).ToString("MM"),
				ExpiryYear = DateTime.Now.AddYears(1).ToString("yyyy"),
			}
		});
		SkipIfAttemptsExceeded(processed);
		Assert.That(processed.IsSuccessStatusCode, Is.True, Describe(processed));

		var delivery = await inbox.WaitForAsync(
			candidate => JsonConvert.DeserializeObject<ClassicCheckoutNotification>(candidate.Text)?.Id == id, Delivery, $"checkout {id}");
		var notification = JsonConvert.DeserializeObject<ClassicCheckoutNotification>(delivery.Text)!;

		Assert.That(notification.EventType, Is.EqualTo("CHECKOUT_STATUS_CHANGED"));
		// The notification is not signed, so the checkout itself is the source of its status.
		var checkout = await Api.Checkouts.GetAsync(notification.Id!);
		Assert.That(checkout.IsSuccessStatusCode, Is.True, Describe(checkout));
		Assert.That(checkout.Content!.Status, Is.AnyOf("PAID", "FAILED"));
	}
}
