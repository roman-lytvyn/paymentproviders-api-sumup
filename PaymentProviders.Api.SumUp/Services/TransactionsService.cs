namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Collections.Generic;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class TransactionsService : ITransactionsService
	{
		private readonly SumUpTransport _transport;

		internal TransactionsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Transaction>> GetAsync(string merchantCode, string? id = null,
			string? transactionCode = null, string? foreignTransactionId = null, string? clientTransactionId = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetTransactionAsync(merchantCode, id, transactionCode,
				foreignTransactionId, clientTransactionId, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<TransactionsHistory>> ListAsync(string merchantCode,
			HistoryOrder? order = null, int? limit = null, string[]? users = null, string[]? statuses = null,
			string[]? types = null, string[]? paymentTypes = null, string[]? entryModes = null,
			string? transactionCode = null, DateTime? changesSince = null, DateTime? newestTime = null,
			string? newestRef = null, DateTime? oldestTime = null, string? oldestRef = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListTransactionsHistoryAsync(merchantCode, order, limit, users,
				statuses, types, paymentTypes, entryModes, transactionCode, changesSince, newestTime, newestRef,
				oldestTime, oldestRef, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse> RefundAsync(string merchantCode, string transactionId, RefundRequest? request = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RefundPaymentAsync(merchantCode, transactionId, request ?? new RefundRequest(), cancellationToken));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/transactions endpoint is replaced by a merchant-scoped one. Use client.Transactions.GetAsync instead.")]
		public Task<SumUpApiResponse<Transaction>> GetLegacyAsync(string? id = null,
			string? internalId = null, string? transactionCode = null, string? foreignTransactionId = null,
			string? clientTransactionId = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RetrieveTransactionAsync(id, internalId, transactionCode,
				foreignTransactionId, clientTransactionId, cancellationToken));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/transactions/history endpoint is replaced by a merchant-scoped one. Use client.Transactions.ListAsync instead.")]
		public Task<SumUpApiResponse<TransactionsHistory>> ListLegacyAsync(SortOrder order = SortOrder.Asc,
			int? limit = null, string[]? users = null, string[]? statuses = null, string[]? types = null,
			string? transactionCode = null, string[]? paymentTypes = null, DateTime? changesSince = null,
			DateTime? newestTime = null, string? newestRef = null, DateTime? oldestTime = null,
			string? oldestRef = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListTransactionsAsync(order, limit, users, statuses, types,
				transactionCode, paymentTypes, changesSince, newestTime, newestRef, oldestTime, oldestRef, cancellationToken));

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description. Use client.Transactions.ListAsync instead.")]
		public Task<SumUpApiResponse<FinancialTransaction[]>> ListFinancialAsync(DateTime startDate,
			DateTime endDate, ExportFormat? format = null, int? limit = null, SortOrder? order = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListFinancialTransactionsAsync(startDate, endDate, format, limit, order, cancellationToken));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/refund endpoint is replaced by a merchant-scoped one. Use client.Transactions.RefundAsync instead.")]
		public Task<SumUpApiResponse> RefundLegacyAsync(string transactionId, double amount, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.RefundTransactionAsync(transactionId, new Dictionary<string, double> { ["amount"] = amount }, cancellationToken));
	}
}
