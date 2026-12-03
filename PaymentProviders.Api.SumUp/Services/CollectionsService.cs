namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class CollectionsService : ICollectionsService
	{
		private readonly SumUpTransport _transport;

		internal CollectionsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse<dynamic>> ListAsync(string merchantCode)
			=> _transport.SendAsync(_transport.Api.ListCollectionsAsync(merchantCode));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse> UpdateAsync(string merchantCode, string id, Collection collection)
			=> _transport.SendAsync(_transport.Api.UpdateCollectionAsync(merchantCode, id, collection));
	}
}
