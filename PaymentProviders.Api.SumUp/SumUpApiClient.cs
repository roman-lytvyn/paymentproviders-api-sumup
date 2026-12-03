namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Net.Http;
	using System.Net.Http.Headers;
	using Core;
	using Newtonsoft.Json;
	using Refit;

	/// <inheritdoc />
	public partial class SumUpApiClient : ISumUpApiClient
	{
		public SumUpApiClient(SumUpApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
		{
			if (settings.Proxy != null)
			{
				if (innerHandler != null)
					throw new ArgumentException("Set the proxy on your own handler instead of the settings.", nameof(innerHandler));
				innerHandler = new HttpClientHandler { Proxy = settings.Proxy };
			}

			var logHandler = logger != null ? new HttpLoggingHandler(logger, innerHandler) : innerHandler;
			var authHandler = new BearerAuthHeaderHandler(settings.ApiToken, logHandler);
			
			var httpClient = new HttpClient(authHandler)
			{
				BaseAddress = new Uri("https://api.sumup.com")
			};
			if (settings.Timeout != null)
				httpClient.Timeout = settings.Timeout.Value;
			// SumUp rejects requests without a User-Agent (the sales operations answer 412).
			httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(
				"PaymentProviders.Api.SumUp", typeof(SumUpApiClient).Assembly.GetName().Version?.ToString(3) ?? "1.0.0"));

			// Unset properties are left out of the body: SumUp rejects an explicit null where it expects an object.
			var jsonSettings = JsonConvert.DefaultSettings?.Invoke() ?? new JsonSerializerSettings();
			jsonSettings.NullValueHandling = NullValueHandling.Ignore;

			var refitSettings = new RefitSettings
			{
				ContentSerializer = new NewtonsoftJsonContentSerializer(jsonSettings)
			};

			InitializeServices(new SumUpTransport(RestService.For<ISumUpApi>(httpClient, refitSettings), httpClient.BaseAddress));
		}

		public static SumUpApiClient Create(string apiToken) => new(new SumUpApiSettings { ApiToken = apiToken });
	}
}
