namespace PaymentProviders.Api.SumUp
{
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class SalesService : ISalesService
	{
		private readonly SumUpTransport _transport;

		internal SalesService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<SalePage>> ListAsync(string merchantCode, string? paginationToken = null, int? paginationLimit = null)
			=> _transport.SendAsync(_transport.Api.ListSalesAsync(merchantCode, paginationToken, paginationLimit));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Sale>> GetAsync(string merchantCode, string saleId)
			=> _transport.SendAsync(_transport.Api.GetSaleAsync(merchantCode, saleId));

		/// <inheritdoc />
		public Task<SumUpApiResponse<SaleSearchResponse>> SearchAsync(string merchantCode, SaleSearchRequest request)
			=> _transport.SendAsync(_transport.Api.SearchSalesAsync(merchantCode, request));
	}
}
