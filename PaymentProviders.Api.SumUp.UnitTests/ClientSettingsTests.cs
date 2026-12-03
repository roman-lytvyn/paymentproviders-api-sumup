namespace PaymentProviders.Api.SumUp.UnitTests;

/// <summary>Client settings and cancellation, checked without calling SumUp.</summary>
public class ClientSettingsTests
{
	/// <summary>Never answers; the request ends only when it is cancelled.</summary>
	private sealed class SilentHandler : HttpMessageHandler
	{
		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			await Task.Delay(System.Threading.Timeout.Infinite, cancellationToken);
			throw new InvalidOperationException();
		}
	}

	private static SumUpApiClient Client(HttpMessageHandler handler, TimeSpan? timeout = null)
		=> new(new SumUpApiSettings { ApiToken = "token", Timeout = timeout }, null, handler);

	[Test]
	public void ACancelledToken_StopsTheRequest()
	{
		using var source = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

		Assert.CatchAsync<OperationCanceledException>(() => Client(new SilentHandler()).Account.GetAsync(source.Token));
	}

	[Test]
	public void ATimeout_StopsTheRequest()
	{
		var client = Client(new SilentHandler(), TimeSpan.FromMilliseconds(100));

		Assert.CatchAsync<OperationCanceledException>(() => client.Merchants.GetAsync("MC1"));
	}

	[TestCase("https://proxy.example.com")]
	[TestCase("https://proxy.example.com/sumup/")]
	public async Task BaseAddress_IsUsedForRequestsAndTheSignInAddress(string address)
	{
		var handler = new RecordingHandler();
		var client = new SumUpApiClient(new SumUpApiSettings { ApiToken = "token", BaseAddress = new Uri(address) }, null, handler);
		var root = address.TrimEnd('/');

		await client.Merchants.GetAsync("MC1");

		Assert.That(handler.Request!.RequestUri!.AbsoluteUri, Is.EqualTo(root + "/v1/merchants/MC1"));
		Assert.That(client.Authorization.BuildAuthorizationUrl("c", "https://example.com/cb", "payments", "s"),
			Does.StartWith(root + "/authorize?response_type=code"));
	}
}
