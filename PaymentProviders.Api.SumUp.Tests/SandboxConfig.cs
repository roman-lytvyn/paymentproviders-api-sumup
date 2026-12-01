namespace PaymentProviders.Api.SumUp.Tests;

/// <summary>
/// Settings of the SumUp sandbox account the integration tests run against. The values come from environment
/// variables, with the API key falling back to a <c>key.txt</c> file next to the test assembly:
/// <list type="bullet">
/// <item><c>SUMUP_API_KEY</c> - API key (or access token) of the sandbox merchant.</item>
/// <item><c>SUMUP_MERCHANT_CODE</c> - merchant code of the sandbox merchant.</item>
/// <item><c>SUMUP_SANDBOX=true</c> - confirms that the key belongs to a sandbox account; operations that move money
/// or delete data run only with this confirmation.</item>
/// </list>
/// </summary>
public static class SandboxConfig
{
	public static string? ApiKey => Read("SUMUP_API_KEY") ?? ReadKeyFile();

	public static string? MerchantCode => Read("SUMUP_MERCHANT_CODE");

	public static bool IsSandboxConfirmed => string.Equals(Read("SUMUP_SANDBOX"), "true", StringComparison.OrdinalIgnoreCase);

	private static string? Read(string name)
	{
		var value = Environment.GetEnvironmentVariable(name);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? ReadKeyFile()
	{
		var path = Path.Combine(AppContext.BaseDirectory, "key.txt");
		if (!File.Exists(path))
			path = "key.txt";
		if (!File.Exists(path))
			return null;

		var value = File.ReadAllText(path).Trim();
		return value.Length == 0 ? null : value;
	}
}
