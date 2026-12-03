namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading.Tasks;
	using Dto;
	using Newtonsoft.Json;
	using Refit;

	/// <summary>Sends the calls of the services and turns the answers into <see cref="SumUpApiResponse"/>.</summary>
	internal sealed class SumUpTransport
	{
		public SumUpTransport(ISumUpApi api, Uri baseAddress)
		{
			Api = api;
			BaseAddress = baseAddress;
		}

		public ISumUpApi Api { get; }

		public Uri BaseAddress { get; }

		public async Task<SumUpApiResponse> SendAsync(Task<IApiResponse> call)
		{
			var response = await call;
			return new SumUpApiResponse
			{
				IsSuccessStatusCode = response.IsSuccessStatusCode,
				StatusCode = response.StatusCode,
				Errors = await ReadErrorsAsync(response.Error)
			};
		}

		public async Task<SumUpApiResponse<T>> SendAsync<T>(Task<IApiResponse<T>> call) where T : class
		{
			var response = await call;
			return new SumUpApiResponse<T>
			{
				Content = response.Content,
				IsSuccessStatusCode = response.IsSuccessStatusCode,
				StatusCode = response.StatusCode,
				Errors = await ReadErrorsAsync(response.Error)
			};
		}

		/// <summary>
		/// SumUp answers with one error object or an array of them. A body that is neither (e.g. an HTML page) is
		/// returned as one error whose message is the body.
		/// </summary>
		private static async Task<SumUpApiError[]?> ReadErrorsAsync(ApiException? exception)
		{
			if (exception == null || string.IsNullOrWhiteSpace(exception.Content))
				return null;

			try
			{
				try
				{
					var error = await exception.GetContentAsAsync<SumUpApiError>();
					return error == null ? null : [error];
				}
				catch (JsonException)
				{
					return await exception.GetContentAsAsync<SumUpApiError[]>();
				}
			}
			catch (JsonException)
			{
				return [new SumUpApiError { Message = exception.Content }];
			}
		}
	}
}
