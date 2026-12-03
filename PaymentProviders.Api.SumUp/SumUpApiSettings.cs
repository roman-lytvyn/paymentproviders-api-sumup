namespace PaymentProviders.Api.SumUp;

using System;
using System.Net;

public class SumUpApiSettings
{
	/// <summary>API key or OAuth access token, sent with every request.</summary>
	public string ApiToken { get; set; } = null!;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default applies.</summary>
	public TimeSpan? Timeout { get; set; }

	/// <summary>
	/// Proxy for the requests. Cannot be combined with an own <c>innerHandler</c>: set the proxy on that handler instead.
	/// </summary>
	public IWebProxy? Proxy { get; set; }
}