namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp sales.</summary>
	public interface ISalesService
	{
		/// <summary>
		/// Lists sales of a merchant, one page at a time.
		/// </summary>
		Task<SumUpApiResponse<SalePage>> ListAsync([Required] string merchantCode, string? paginationToken = null, int? paginationLimit = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves a sale.
		/// </summary>
		Task<SumUpApiResponse<Sale>> GetAsync([Required] string merchantCode, string saleId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Searches sales by date, status and channel.
		/// </summary>
		Task<SumUpApiResponse<SaleSearchResponse>> SearchAsync([Required] string merchantCode, SaleSearchRequest request, CancellationToken cancellationToken = default);
	}
}
