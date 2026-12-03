namespace PaymentProviders.Api.SumUp.UnitTests;

using System.Net;
using System.Text;

/// <summary>Answers every request with a fixed JSON body and remembers the last request that was sent.</summary>
internal sealed class RecordingHandler : HttpMessageHandler
{
	private readonly string _responseJson;
	private readonly HttpStatusCode _status;

	public RecordingHandler(string responseJson = "{}", HttpStatusCode status = HttpStatusCode.OK)
	{
		_responseJson = responseJson;
		_status = status;
	}

	public HttpRequestMessage? Request { get; private set; }

	public string? Body { get; private set; }

	public string Path => Request!.RequestUri!.AbsolutePath;

	public string Query => Request!.RequestUri!.Query;

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		Request = request;
		Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
		return new HttpResponseMessage(_status)
		{
			Content = new StringContent(_responseJson, Encoding.UTF8, "application/json"),
			RequestMessage = request
		};
	}

	/// <summary>A client that sends its requests to this handler instead of SumUp.</summary>
	public SumUpApiClient Client() => new(new SumUpApiSettings { ApiToken = "token" }, null, this);
}
