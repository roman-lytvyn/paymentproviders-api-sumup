namespace PaymentProviders.Api.SumUp.Tests;

using System.Net;
using Dto;

/// <summary>How the client builds requests and reads error answers, checked without calling SumUp.</summary>
[Category("Offline")]
public class ClientBehaviourOfflineTests
{
	[Test]
	public async Task EveryRequest_CarriesAUserAgent()
	{
		var handler = new RecordingHandler();

		await handler.Client().ListSalesAsync("M1");

		Assert.That(handler.Request!.Headers.UserAgent.ToString(), Does.StartWith("PaymentProviders.Api.SumUp/"));
	}

	[Test]
	public async Task UnsetProperties_AreLeftOutOfTheBody()
	{
		var handler = new RecordingHandler();

		await handler.Client().AddMemberToMerchantAsync("M1", new MemberToCreate { Email = "jane.doe@example.com", Roles = ["role_employee"] });

		Assert.That(handler.Body, Does.Not.Contain("null"));
	}

	[Test]
	public async Task AnErrorPageThatIsNotJson_IsReturnedAsAnError()
	{
		var handler = new RecordingHandler("<html>Sign in</html>", HttpStatusCode.BadRequest);

		var response = await handler.Client().RetrieveAccountAsync();

		Assert.That(response.IsSuccessStatusCode, Is.False);
		Assert.That(response.Errors!.Single().Message, Is.EqualTo("<html>Sign in</html>"));
	}
}
