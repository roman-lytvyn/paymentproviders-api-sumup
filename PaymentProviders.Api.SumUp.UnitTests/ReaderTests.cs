namespace PaymentProviders.Api.SumUp.UnitTests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Offline tests: the requests the client sends for card reader operations and how it reads a reader.</summary>
public class ReaderTests
{
	private static readonly HttpMethod Patch = new("PATCH");

	[Test]
	public async Task ListReaders_ReadsTheReaders()
	{
		var h = new RecordingHandler("{\"items\":[{\"id\":\"rdr_1\",\"name\":\"Counter\",\"status\":\"paired\",\"device\":{\"identifier\":\"abc\",\"model\":\"solo\"}}]}");
		var result = await h.Client().Readers.ListAsync("MC1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers"));
		Assert.That(result.Content!.Items[0].Id, Is.EqualTo("rdr_1"));
		Assert.That(result.Content.Items[0].Device!.Model, Is.EqualTo("solo"));
	}

	[Test]
	public async Task Readers_UseTheReaderPaths()
	{
		var h = new RecordingHandler("{\"id\":\"rdr_1\"}");
		var client = h.Client();

		var created = await client.Readers.CreateAsync("MC1", new ReaderToCreate { Name = "Counter", PairingCode = "ABC123" });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers"));
		Assert.That(h.Body, Does.Contain("\"pairing_code\":\"ABC123\""));
		Assert.That(created.Content!.Id, Is.EqualTo("rdr_1"));

		await client.Readers.GetAsync("MC1", "rdr_1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1"));

		await client.Readers.UpdateAsync("MC1", "rdr_1", new ReaderToUpdate { Name = "Bar" });
		Assert.That(h.Request!.Method, Is.EqualTo(Patch));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1"));
		Assert.That(h.Body, Does.Contain("\"name\":\"Bar\""));

		await client.Readers.DeleteAsync("MC1", "rdr_1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1"));
	}

	[Test]
	public async Task CreateReaderCheckout_PostsTheAmount()
	{
		var h = new RecordingHandler("{\"data\":{\"client_transaction_id\":\"ct1\"}}");
		var result = await h.Client().Readers.CreateCheckoutAsync("MC1", "rdr_1",
			new ReaderCheckoutToCreate { TotalAmount = new TotalAmount { Currency = "EUR", MinorUnit = 2, Value = 150 } });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/checkout"));
		Assert.That(h.Body, Does.Contain("\"currency\":\"EUR\""));
		Assert.That(result.Content!.Data!.ClientTransactionId, Is.EqualTo("ct1"));
	}

	[Test]
	public async Task CreateReaderTerminateAction_PostsToTerminate()
	{
		var h = new RecordingHandler();
		await h.Client().Readers.TerminateCheckoutAsync("MC1", "rdr_1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/terminate"));
	}

	[Test]
	public async Task CreateReaderGoCheckout_PostsTheAmount()
	{
		var h = new RecordingHandler();
		await h.Client().Readers.CreateGoCheckoutAsync("MC1", "rdr_1", new ReaderGoCheckoutRequest
		{
			ClientTransactionId = "ct1",
			TotalAmount = new ReaderAmount { Currency = "EUR", Value = 150 }
		});
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0/merchants/MC1/readers/rdr_1/go-checkout"));
		Assert.That(h.Body, Does.Contain("\"client_transaction_id\":\"ct1\""));
	}

	[Test]
	public async Task GetReaderStatus_GetsTheStatus()
	{
		var h = new RecordingHandler("{\"data\":{\"status\":\"online\",\"state\":\"IDLE\"}}");
		var result = await h.Client().Readers.GetStatusAsync("MC1", "rdr_1");
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/status"));
		Assert.That(result.Content!.Data!.Status, Is.EqualTo("online"));
	}

	[Test]
	public async Task ReaderSettings_UseTheSettingsPath()
	{
		var h = new RecordingHandler("{\"data\":{\"menu_lock\":{\"enabled\":true}}}");
		var client = h.Client();

		var settings = await client.Readers.GetSettingsAsync("MC1", "rdr_1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/settings"));
		Assert.That(settings.Content!.Data!.MenuLock!.Enabled, Is.True);

		await client.Readers.UpdateSettingsAsync("MC1", "rdr_1", new ReaderSettingsToUpdate { MenuLock = new ReaderMenuLock { Enabled = false } });
		Assert.That(h.Request!.Method, Is.EqualTo(Patch));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/settings"));
		Assert.That(h.Body, Does.Contain("\"menu_lock\""));
	}

	[Test]
	public async Task GetReaderCheckout_GetsTheCheckout()
	{
		var h = new RecordingHandler("{\"data\":{\"checkout_id\":\"co1\",\"client_transaction_id\":\"ct1\"}}");
		var result = await h.Client().Readers.GetCheckoutAsync("MC1", "rdr_1", "co1");
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/readers/rdr_1/checkout/co1"));
		Assert.That(result.Content!.Data!.CheckoutId, Is.EqualTo("co1"));
	}
}
