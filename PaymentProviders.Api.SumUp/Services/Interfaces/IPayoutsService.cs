namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp payouts.</summary>
	public interface IPayoutsService
	{
		/// <summary>
		/// Lists payout and payout-deduction records of the merchant within a date range.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="startDate">Start date, inclusive.</param>
		/// <param name="endDate">End date, inclusive. Must be greater than or equal to the start date.</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit">Maximum number of payout records to return.</param>
		/// <param name="order">Possible values: [desc, asc]</param>
		Task<SumUpApiResponse<Payout[]>> ListAsync([Required] string merchantCode,
			DateTime startDate,
			DateTime endDate,
			ExportFormat? format = null, int? limit = null, SortOrder? order = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists ordered payouts for the merchant account.
		/// </summary>
		/// <param name="startDate">Start date (in ISO8601 format).</param>
		/// <param name="endDate">End date (in ISO8601 format).</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit"></param>
		/// <param name="order">Possible values: [desc, asc]</param>
		[Obsolete("The /v0.1/me/financials/payouts endpoint is replaced by a merchant-scoped one. Use client.Payouts.ListAsync instead.")]
		Task<SumUpApiResponse<Payout[]>> ListLegacyAsync([Required] DateTime startDate, [Required] DateTime endDate,
			ExportFormat? format = null, int? limit = null, SortOrder? order = null, CancellationToken cancellationToken = default);
	}
}
