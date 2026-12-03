namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class ApiKeysService : IApiKeysService
	{
		private readonly SumUpTransport _transport;

		internal ApiKeysService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse<ApiKeys>> ListAsync(string merchantCode, int offset, int limit)
			=> _transport.SendAsync(_transport.Api.ListApiKeysAsync(merchantCode, offset, limit));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse<ApiKey>> CreateAsync(string merchantCode, ApiKeyToCreate apiKey)
			=> _transport.SendAsync(_transport.Api.CreateApiKeysAsync(merchantCode, apiKey));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse<ApiKey>> GetAsync(string merchantCode,  string keyId)
			=> _transport.SendAsync(_transport.Api.RetrieveApiKeysAsync(merchantCode, keyId));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse> UpdateAsync(string merchantCode, string keyId, ApiKey apiKey)
			=> _transport.SendAsync(_transport.Api.UpdateApiKeysAsync(merchantCode, keyId, apiKey));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse> RevokeAsync(string merchantCode, string keyId)
			=> _transport.SendAsync(_transport.Api.RevokeApiKeysAsync(merchantCode, keyId));
	}
}
