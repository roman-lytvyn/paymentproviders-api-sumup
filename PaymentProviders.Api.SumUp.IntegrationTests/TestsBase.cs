namespace PaymentProviders.Api.SumUp.IntegrationTests;

using System.Net;
using Dto;

/// <summary>
/// Base of the integration tests, which call the SumUp sandbox. They move money and create and delete data, so each
/// one is skipped unless sandbox credentials are configured and <c>SUMUP_SANDBOX=true</c> confirms them.
/// </summary>
public abstract class TestsBase
{
	[SetUp]
	public void RequireSandboxAccount()
	{
		if (SandboxConfig.ApiKey == null || SandboxConfig.MerchantCode == null || !SandboxConfig.IsSandboxConfirmed)
			Assert.Ignore("Set SUMUP_API_KEY, SUMUP_MERCHANT_CODE and SUMUP_SANDBOX=true to run the SumUp integration tests.");
	}

	/// <summary>The API key of the sandbox merchant.</summary>
	protected static string ApiKey => SandboxConfig.ApiKey!;

	/// <summary>The merchant code of the sandbox merchant.</summary>
	protected static string MerchantCode => SandboxConfig.MerchantCode!;

	/// <summary>A client authenticated with the sandbox API key.</summary>
	protected ISumUpApiClient Api => CreateClient(ApiKey);

	/// <summary>A client with the given token whose requests are counted in the endpoint report.</summary>
	protected static ISumUpApiClient CreateClient(string apiToken)
		=> new SumUpApiClient(new SumUpApiSettings { ApiToken = apiToken }, innerHandler: new EndpointRecorder());

	/// <summary>The currency of the sandbox merchant; SumUp rejects checkouts in any other one.</summary>
	protected async Task<string> MerchantCurrencyAsync()
	{
		var merchant = await Api.Merchants.GetAsync(MerchantCode);
		Assert.That(merchant.IsSuccessStatusCode, Is.True, Describe(merchant));
		return merchant.Content!.DefaultCurrency!;
	}

	/// <summary>The status and error messages of a response, for assertion messages.</summary>
	protected static string Describe(SumUpApiResponse response)
		=> $"{(int)response.StatusCode!}: {string.Join(";", response.Errors?.Select(e => e.Message) ?? [])}";

	/// <summary>Skips the test when SumUp refuses the operation because of what the account is allowed to do.</summary>
	protected static void SkipIfAccountDoesNotAllow(SumUpApiResponse response, HttpStatusCode refusal, string reason)
	{
		if (response.StatusCode == refusal)
			Assert.Ignore($"{reason} SumUp answered {Describe(response)}");
	}

	/// <summary>Skips the test when SumUp no longer accepts further payment attempts from this account for now.</summary>
	protected static void SkipIfAttemptsExceeded(SumUpApiResponse response)
	{
		if (response.Errors?.Any(e => e.ErrorCode == "CHECKOUT_ATTEMPTS_EXCEEDED" || e.Message == "Checkout attempts exceeded") != true)
			return;

		EndpointReport.PaymentsThrottled = true;
		Assert.Ignore("The sandbox account has used up its payment attempts for now; run the test again later.");
	}
}
