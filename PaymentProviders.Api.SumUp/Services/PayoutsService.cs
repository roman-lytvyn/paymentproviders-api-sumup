namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class PayoutsService : IPayoutsService
	{
		private readonly SumUpTransport _transport;

		internal PayoutsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Payout[]>> ListAsync(string merchantCode, DateTime startDate,
			DateTime endDate, ExportFormat? format = null, int? limit = null, SortOrder? order = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListMerchantPayoutsAsync(merchantCode, startDate, endDate, format, limit, order, cancellationToken));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/financials/payouts endpoint is replaced by a merchant-scoped one. Use client.Payouts.ListAsync instead.")]
		public Task<SumUpApiResponse<Payout[]>> ListLegacyAsync(DateTime startDate, DateTime endDate, ExportFormat? format = null, int? limit = null, SortOrder? order = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListPayoutsAsync(startDate, endDate, format, limit, order, cancellationToken));
	}
}
