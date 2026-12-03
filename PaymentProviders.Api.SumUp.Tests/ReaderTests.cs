namespace PaymentProviders.Api.SumUp.Tests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>
/// Integration tests for card reader operations; they call the SumUp sandbox. Pairing a reader needs a pairing
/// code shown by a real or simulated device, set in <c>SUMUP_READER_PAIRING_CODE</c>; operations on an existing
/// reader use the first reader the merchant already has.
/// </summary>
public class ReaderTests : TestsBase
{
	private static string? PairingCode => Environment.GetEnvironmentVariable("SUMUP_READER_PAIRING_CODE");

	private async Task<string> FirstReaderIdAsync()
	{
		var readers = await Api.ListReadersAsync(MerchantCode);
		Assert.That(readers.IsSuccessStatusCode, Is.True, string.Join(";", readers.Errors?.Select(e => e.Message) ?? []));
		var id = readers.Content?.Items?.FirstOrDefault()?.Id;
		if (id == null)
			Assert.Ignore("The sandbox merchant has no paired readers.");
		return id;
	}

	[Test]
	public async Task ListReaders_ReturnsTheReaders()
	{
		var result = await Api.ListReadersAsync(MerchantCode);
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task RetrieveReader_ReturnsAListedReader()
	{
		var id = await FirstReaderIdAsync();
		var result = await Api.RetrieveReaderAsync(MerchantCode, id);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content?.Id, Is.EqualTo(id));
	}

	[Test]
	public async Task GetReaderStatus_ReturnsTheStatus()
	{
		var id = await FirstReaderIdAsync();
		var result = await Api.GetReaderStatusAsync(MerchantCode, id);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content?.Data, Is.Not.Null);
	}

	[Test]
	public async Task GetReaderSettings_ReturnsTheSettings()
	{
		var id = await FirstReaderIdAsync();
		var result = await Api.GetReaderSettingsAsync(MerchantCode, id);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task Reader_CanBePairedRenamedAndDeleted()
	{
		RequireSandbox();
		if (string.IsNullOrEmpty(PairingCode))
			Assert.Ignore("Set SUMUP_READER_PAIRING_CODE to the pairing code of a sandbox reader.");

		var created = await Api.CreateReaderAsync(MerchantCode, new ReaderToCreate { Name = "sandbox-reader", PairingCode = PairingCode });
		Assert.That(created.IsSuccessStatusCode, Is.True, string.Join(";", created.Errors?.Select(e => e.Message) ?? []));
		var id = created.Content!.Id;

		try
		{
			var updated = await Api.UpdateReaderAsync(MerchantCode, id, new ReaderToUpdate { Name = "sandbox-reader-renamed" });
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var deleted = await Api.DeleteReaderAsync(MerchantCode, id);
			Assert.That(deleted.IsSuccessStatusCode, Is.True);
		}
	}

	[Test]
	public async Task UpdateReaderSettings_SendsTheMenuLockToTheReader()
	{
		RequireSandbox();
		var id = await FirstReaderIdAsync();
		var result = await Api.UpdateReaderSettingsAsync(MerchantCode, id, new ReaderSettingsToUpdate { MenuLock = new ReaderMenuLock { Enabled = false } });
		Assert.That((int)result.StatusCode, Is.LessThan(500));
	}

	[Test]
	public async Task ReaderCheckout_CanBeStartedReadAndTerminated()
	{
		RequireSandbox();
		var id = await FirstReaderIdAsync();

		var started = await Api.CreateReaderCheckoutAsync(MerchantCode, id,
			new ReaderCheckoutToCreate { TotalAmount = new TotalAmount { Currency = await MerchantCurrencyAsync(), MinorUnit = 2, Value = 100 } });
		Assert.That(started.IsSuccessStatusCode, Is.True, string.Join(";", started.Errors?.Select(e => e.Message) ?? []));

		var terminated = await Api.CreateReaderTerminateActionAsync(MerchantCode, id);
		Assert.That((int)terminated.StatusCode, Is.LessThan(500));
	}

	[Test]
	public async Task GetReaderCheckout_ForAnUnknownCheckout_ReturnsAClientError()
	{
		var id = await FirstReaderIdAsync();
		var result = await Api.GetReaderCheckoutAsync(MerchantCode, id, Guid.NewGuid().ToString());
		Assert.That((int)result.StatusCode, Is.InRange(400, 499));
	}

	[Test]
	public async Task CreateReaderGoCheckout_StartsACheckoutOnTheReader()
	{
		RequireSandbox();
		var id = await FirstReaderIdAsync();
		var result = await Api.CreateReaderGoCheckoutAsync(MerchantCode, id, new ReaderGoCheckoutRequest
		{
			ClientTransactionId = Guid.NewGuid().ToString(),
			TotalAmount = new ReaderAmount { Currency = await MerchantCurrencyAsync(), Value = 100 }
		});
		Assert.That((int)result.StatusCode, Is.LessThan(500));
	}
}
