using System.Net;
using System.Net.Sockets;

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

	[Test]
	public async Task Proxy_FromTheSettingsReceivesTheRequests()
	{
		var proxy = new TcpListener(IPAddress.Loopback, 0);
		proxy.Start();
		try
		{
			var client = new SumUpApiClient(new SumUpApiSettings
			{
				ApiToken = "token",
				Proxy = new WebProxy($"http://127.0.0.1:{((IPEndPoint)proxy.LocalEndpoint).Port}")
			});
			using var source = new CancellationTokenSource(TimeSpan.FromSeconds(10));
			var call = client.Account.GetAsync(source.Token);

			using (var connection = await proxy.AcceptTcpClientAsync(source.Token))
			using (var reader = new StreamReader(connection.GetStream()))
				Assert.That(await reader.ReadLineAsync(source.Token), Does.StartWith("CONNECT api.sumup.com:443"));

			// The stand-in proxy hangs up, so the request itself cannot succeed.
			source.Cancel();
			try { await call; }
			catch (Exception e) when (e is HttpRequestException or OperationCanceledException) { }
		}
		finally
		{
			proxy.Stop();
		}
	}

	[Test]
	public void Proxy_TogetherWithAnOwnHandler_IsRejected()
		=> Assert.Throws<ArgumentException>(() => new SumUpApiClient(
			new SumUpApiSettings { ApiToken = "token", Proxy = new WebProxy("http://127.0.0.1:1") }, null, new SilentHandler()));
}
