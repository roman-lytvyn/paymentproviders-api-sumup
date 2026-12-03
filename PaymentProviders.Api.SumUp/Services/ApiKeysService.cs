namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class ApiKeysService : IApiKeysService
	{
		private readonly SumUpTransport _transport;

		internal ApiKeysService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse<ApiKeys>> ListAsync(string merchantCode, int offset, int limit, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListApiKeysAsync(merchantCode, offset, limit, cancellationToken));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse<ApiKey>> CreateAsync(string merchantCode, ApiKeyToCreate apiKey, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateApiKeysAsync(merchantCode, apiKey, cancellationToken));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse<ApiKey>> GetAsync(string merchantCode,  string keyId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrieveApiKeysAsync(merchantCode, keyId, cancellationToken));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse> UpdateAsync(string merchantCode, string keyId, ApiKey apiKey, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.UpdateApiKeysAsync(merchantCode, keyId, apiKey, cancellationToken));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse> RevokeAsync(string merchantCode, string keyId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RevokeApiKeysAsync(merchantCode, keyId, cancellationToken));
	}
}
