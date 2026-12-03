namespace PaymentProviders.Api.SumUp;

using System;

public class SumUpApiSettings
{
	/// <summary>API key or OAuth access token, sent with every request.</summary>
	public string ApiToken { get; set; } = null!;

	/// <summary>Address of the SumUp API. Change it to go through a proxy or to call a stand-in in tests.</summary>
	public Uri BaseAddress { get; set; } = new("https://api.sumup.com");

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default applies.</summary>
	public TimeSpan? Timeout { get; set; }
}