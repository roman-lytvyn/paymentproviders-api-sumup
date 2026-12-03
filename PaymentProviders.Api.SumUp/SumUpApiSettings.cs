namespace PaymentProviders.Api.SumUp;

using System;

public class SumUpApiSettings
{
	/// <summary>API key or OAuth access token, sent with every request.</summary>
	public string ApiToken { get; set; } = null!;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default applies.</summary>
	public TimeSpan? Timeout { get; set; }
}