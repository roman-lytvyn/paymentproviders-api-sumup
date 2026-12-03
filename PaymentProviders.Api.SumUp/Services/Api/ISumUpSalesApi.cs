namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpSalesApi
	{
		/// <summary>
		/// Lists sales of a merchant, one page at a time.
		/// </summary>
		[Get("/v1.0/merchants/{merchantCode}/sales")]
		Task<IApiResponse<SalePage>> ListSalesAsync(string merchantCode, [AliasAs("pagination_token")] string? paginationToken = null, [AliasAs("pagination_limit")] int? paginationLimit = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves a sale.
		/// </summary>
		[Get("/v1.0/merchants/{merchantCode}/sales/{saleId}")]
		Task<IApiResponse<Sale>> GetSaleAsync(string merchantCode, string saleId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Searches sales by date, status and channel.
		/// </summary>
		[Post("/v1.0/merchants/{merchantCode}/sales/search")]
		Task<IApiResponse<SaleSearchResponse>> SearchSalesAsync(string merchantCode, SaleSearchRequest request, CancellationToken cancellationToken = default);
	}
}
