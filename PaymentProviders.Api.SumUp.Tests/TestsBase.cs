namespace PaymentProviders.Api.SumUp.Tests;

using System.Net;
using Dto;

/// <summary>
/// Base of the integration tests, which call the SumUp sandbox. They are skipped (not failed) when no sandbox
/// credentials are configured, and the pipeline does not run them (<c>Category=Integration</c>).
/// </summary>
[Category("Integration")]
public abstract class TestsBase
{
	/// <summary>The sandbox API key; the test is skipped when none is configured.</summary>
	protected string ApiKey => SandboxConfig.ApiKey ?? SkipTest<string>("Set SUMUP_API_KEY (or put the key into key.txt) to run the SumUp integration tests.");

	/// <summary>The sandbox merchant code; the test is skipped when none is configured.</summary>
	protected string MerchantCode => SandboxConfig.MerchantCode ?? SkipTest<string>("Set SUMUP_MERCHANT_CODE to run the SumUp integration tests.");

	/// <summary>A client authenticated with the sandbox API key.</summary>
	protected ISumUpApiClient Api => SumUpApiClient.Create(ApiKey);

	/// <summary>The currency of the sandbox merchant; SumUp rejects checkouts in any other one.</summary>
	protected async Task<string> MerchantCurrencyAsync()
	{
		var merchant = await Api.GetMerchantAsync(MerchantCode);
		Assert.That(merchant.IsSuccessStatusCode, Is.True, Describe(merchant));
		return merchant.Content!.DefaultCurrency!;
	}

	/// <summary>The status and error messages of a response, for assertion messages.</summary>
	protected static string Describe(SumUpApiResponse response)
		=> $"{(int)response.StatusCode}: {string.Join(";", response.Errors?.Select(e => e.Message) ?? [])}";

	/// <summary>Skips the test when SumUp refuses the operation because of what the account is allowed to do.</summary>
	protected static void SkipIfAccountDoesNotAllow(SumUpApiResponse response, HttpStatusCode refusal, string reason)
	{
		if (response.StatusCode == refusal)
			Assert.Ignore($"{reason} SumUp answered {Describe(response)}");
	}

	/// <summary>Skips the test when SumUp no longer accepts further payment attempts from this account for now.</summary>
	protected static void SkipIfAttemptsExceeded(SumUpApiResponse response)
	{
		if (response.Errors?.Any(e => e.ErrorCode == "CHECKOUT_ATTEMPTS_EXCEEDED" || e.Message == "Checkout attempts exceeded") == true)
			Assert.Ignore("The sandbox account has used up its payment attempts for now; run the test again later.");
	}

	/// <summary>
	/// Call at the start of a test that moves money or deletes data: it is skipped unless <c>SUMUP_SANDBOX=true</c>
	/// confirms the key belongs to a sandbox account.
	/// </summary>
	protected void RequireSandbox()
	{
		_ = ApiKey;
		if (!SandboxConfig.IsSandboxConfirmed)
			Assert.Ignore("Set SUMUP_SANDBOX=true to confirm the key is a sandbox key; this test moves money or deletes data.");
	}

	private static T SkipTest<T>(string reason)
	{
		Assert.Ignore(reason);
		return default!;
	}
}
