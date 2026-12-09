namespace PaymentProviders.Api.SumUp.IntegrationTests;

public class WebhookLimitsTests
{
	[Test]
	public void EveryEventTypeOfTheLibraryIsDeliveredOrHasAReason()
	{
		Assert.That(WebhookLimits.LibraryEventTypes().Where(type => !WebhookLimits.Reasons.ContainsKey(type)), Is.Empty);
	}
}
