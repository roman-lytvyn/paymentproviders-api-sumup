namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class SalesService : ISalesService
	{
		private readonly SumUpTransport _transport;

		internal SalesService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<SalePage>> ListAsync(string merchantCode, string? paginationToken = null, int? paginationLimit = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListSalesAsync(merchantCode, paginationToken, paginationLimit, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Sale>> GetAsync(string merchantCode, string saleId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetSaleAsync(merchantCode, saleId, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<SaleSearchResponse>> SearchAsync(string merchantCode, SaleSearchRequest request, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.SearchSalesAsync(merchantCode, request, cancellationToken));
	}
}
