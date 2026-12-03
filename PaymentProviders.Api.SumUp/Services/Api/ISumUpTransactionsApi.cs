namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Collections.Generic;
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpTransactionsApi
	{
		/// <summary>
		/// Retrieves the full details of an identified transaction.
		/// One of id, transactionCode, foreignTransactionId or clientTransactionId is required.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="id">The transaction ID.</param>
		/// <param name="transactionCode">The transaction code.</param>
		/// <param name="foreignTransactionId">External transaction identifier supplied by the client.</param>
		/// <param name="clientTransactionId">Client-supplied identifier of the transaction.</param>
		[Get("/v2.1/merchants/{merchantCode}/transactions")]
		Task<IApiResponse<Transaction>> GetTransactionAsync([Required] string merchantCode,
			string? id = null,
			[AliasAs("transaction_code")] string? transactionCode = null,
			[AliasAs("foreign_transaction_id")] string? foreignTransactionId = null,
			[AliasAs("client_transaction_id")] string? clientTransactionId = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists the transaction history of the merchant, with optional filters.
		/// Use the query string of a returned pagination link (the Links property) to request another page.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="order">Sort direction. Default: ascending.</param>
		/// <param name="limit">Maximum number of transactions per page. Default: 10.</param>
		/// <param name="users">Filters by user email.</param>
		/// <param name="statuses">Filters by final status, for example SUCCESSFUL or REFUNDED.</param>
		/// <param name="types">Filters by transaction type: PAYMENT, REFUND, CHARGE_BACK.</param>
		/// <param name="paymentTypes">Filters by payment type, for example ECOM or POS.</param>
		/// <param name="entryModes">Filters by entry mode.</param>
		/// <param name="transactionCode">Retrieves the transaction with the specified transaction code.</param>
		/// <param name="changesSince">Returns only transactions modified at or after the timestamp.</param>
		/// <param name="newestTime">Returns only transactions created before the timestamp.</param>
		/// <param name="newestRef">Pagination reference: returns results before it. Use the value from a pagination link.</param>
		/// <param name="oldestTime">Returns only transactions created at or after the timestamp.</param>
		/// <param name="oldestRef">Pagination reference: returns results after it. Use the value from a pagination link.</param>
		[Get("/v2.1/merchants/{merchantCode}/transactions/history")]
		Task<IApiResponse<TransactionsHistory>> ListTransactionsHistoryAsync([Required] string merchantCode,
			HistoryOrder? order = null,
			int? limit = null,
			[AliasAs("users[]")][Query(CollectionFormat.Multi)] string[]? users = null,
			[AliasAs("statuses[]")][Query(CollectionFormat.Multi)] string[]? statuses = null,
			[AliasAs("types[]")][Query(CollectionFormat.Multi)] string[]? types = null,
			[AliasAs("payment_types[]")][Query(CollectionFormat.Multi)] string[]? paymentTypes = null,
			[AliasAs("entry_modes[]")][Query(CollectionFormat.Multi)] string[]? entryModes = null,
			[AliasAs("transaction_code")] string? transactionCode = null,
			[AliasAs("changes_since")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? changesSince = null,
			[AliasAs("newest_time")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? newestTime = null,
			[AliasAs("newest_ref")] string? newestRef = null,
			[AliasAs("oldest_time")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? oldestTime = null,
			[AliasAs("oldest_ref")] string? oldestRef = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Refunds a transaction identified by its SumUp transaction ID, in full or partially.
		/// </summary>
		/// <param name="merchantCode">The SumUp merchant code.</param>
		/// <param name="transactionId">Unique identifier of the transaction.</param>
		/// <param name="request">Optional amount for a partial refund. Pass null for a full refund.</param>
		[Post("/v1.0/merchants/{merchantCode}/payments/{transactionId}/refunds")]
		Task<IApiResponse> RefundPaymentAsync([Required] string merchantCode, [Required] string transactionId, [Body] RefundRequest? request = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves the full details of an identified transaction.
		/// The transaction resource is identified by a query parameter and one of following parameters is required:
		/// id, internal_id, transaction_code, foreign_transaction_id, client_transaction_id
		/// </summary>
		/// <param name="id">Retrieves the transaction resource with the specified transaction ID (the id parameter in the transaction resource).</param>
		/// <param name="internalId">Retrieves the transaction resource with the specified internal transaction ID (the internal_id parameter in the transaction resource).</param>
		/// <param name="transactionCode">Retrieves the transaction resource with the specified transaction code.</param>
		/// <param name="foreignTransactionId"></param>
		/// <param name="clientTransactionId"></param>
		/// <returns></returns>
		[Get("/v0.1/me/transactions")]
		Task<IApiResponse<Transaction>> RetrieveTransactionAsync(string? id = null,
			[AliasAs("internal_id")] string? internalId = null,
			[AliasAs("transaction_code")] string? transactionCode = null,
			[AliasAs("foreign_transaction_id")] string? foreignTransactionId = null,
			[AliasAs("client_transaction_id")] string? clientTransactionId = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists detailed history of all transactions associated with the merchant account.
		/// </summary>
		/// <param name="order">
		/// Specifies the order in which the returned results are displayed.
		/// Possible values: [ascending, descending]
		/// Default value: ascending
		/// </param>
		/// <param name="limit">Specifies the maximum number of results per page. Value must be a positive integer and if not specified, will return 10 results.</param>
		/// <param name="users">Filters the returned results by user email.</param>
		/// <param name="statuses">
		/// Filters the returned results by the specified list of final statuses of the transactions.
		/// Possible values: [SUCCESSFUL, CANCELLED, FAILED, REFUNDED, CHARGE_BACK]
		/// </param>
		/// <param name="types">
		/// Filters the returned results by the specified list of transaction types.
		/// Possible values: [PAYMENT, REFUND, CHARGE_BACK]
		/// </param>
		/// <param name="transactionCode">Retrieves the transaction resource with the specified transaction code.</param>
		/// <param name="paymentTypes">
		/// Filters the returned results by the specified list of payment types used for the transactions.
		/// Possible values: [CASH, POS, ECOM, BALANCE, MOTO, BOLETO, UNKNOWN]
		/// </param>
		/// <param name="changesSince">Filters the results by the latest modification time of resources and returns only transactions that are modified at or after the specified timestamp (in ISO8601 format).</param>
		/// <param name="newestTime">Filters the results by the creation time of resources and returns only transactions that are created before the specified timestamp (in ISO8601 format).</param>
		/// <param name="newestRef">Filters the results by the reference ID of transaciton events and returns only transactions with events whose IDs are smaller than the specified value. This parameters supersedes the newest_time parameter (if both are provided in the request).</param>
		/// <param name="oldestTime">Filters the results by the creation time of resources and returns only transactions that are created at or after the specified timestamp (in ISO8601 format).</param>
		/// <param name="oldestRef">Filters the results by the reference ID of transaciton events and returns only transactions with events whose IDs are greater than the specified value. This parameters supersedes the oldest_time parameter (if both are provided in the request).</param>
		/// <returns></returns>
		[Get("/v0.1/me/transactions/history")]
		Task<IApiResponse<TransactionsHistory>> ListTransactionsAsync(
			SortOrder order = SortOrder.Asc,
			int? limit = null,
			string[]? users = null,
			string[]? statuses = null,
			string[]? types = null,
			[AliasAs("transaction_code")] string? transactionCode = null,
			[AliasAs("payment_types")] string[]? paymentTypes = null,
			[AliasAs("changes_since")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? changesSince = null,
			[AliasAs("newest_time")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? newestTime = null,
			[AliasAs("newest_ref")] string? newestRef = null,
			[AliasAs("oldest_time")][Query(Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? oldestTime = null,
			[AliasAs("oldest_ref")] string? oldestRef = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Lists a less detailed history of all transactions associated with the merchant account.
		/// </summary>
		/// <param name="startDate">Start date (in ISO8601 format).</param>
		/// <param name="endDate">End date (in ISO8601 format).</param>
		/// <param name="format">Possible values: [json, csv]</param>
		/// <param name="limit"></param>
		/// <param name="order">Possible values: [desc, asc]</param>
		/// <returns></returns>
		[Get("/v0.1/me/financials/transactions")]
		Task<IApiResponse<FinancialTransaction[]>> ListFinancialTransactionsAsync(
			[AliasAs("start_date")] [Query(Format = "yyyy-MM-dd")] [Required] DateTime startDate,
			[AliasAs("end_date")] [Query(Format = "yyyy-MM-dd")] [Required] DateTime endDate,
			ExportFormat? format = null, int? limit = null, SortOrder? order = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Refunds an identified transaction either in full or partially.
		/// </summary>
		/// <param name="transactionId">Transaction id</param>
		/// <param name="amount">
		///     Amount to be refunded. Eligible amount can't exceed the amount of the transaction and varies based on country and currency.
		///     If you do not specify a value, the system performs a full refund of the transaction.
		/// </param>
		[Post("/v0.1/me/refund/{transactionId}")]
		Task<IApiResponse> RefundTransactionAsync(string transactionId, [Body] Dictionary<string, double> body, CancellationToken cancellationToken = default);
	}
}
