namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Simplified statuses of transactions.</summary>
public static class SumUpSimpleTransactionStatuses
{
	/// <summary><c>SUCCESSFUL</c>.</summary>
	public const string Successful = "SUCCESSFUL";
	/// <summary><c>PAID_OUT</c>.</summary>
	public const string PaidOut = "PAID_OUT";
	/// <summary><c>CANCEL_FAILED</c>.</summary>
	public const string CancelFailed = "CANCEL_FAILED";
	/// <summary><c>CANCELLED</c>.</summary>
	public const string Cancelled = "CANCELLED";
	/// <summary><c>CHARGEBACK</c>.</summary>
	public const string Chargeback = "CHARGEBACK";
	/// <summary><c>FAILED</c>.</summary>
	public const string Failed = "FAILED";
	/// <summary><c>REFUND_FAILED</c>.</summary>
	public const string RefundFailed = "REFUND_FAILED";
	/// <summary><c>REFUNDED</c>.</summary>
	public const string Refunded = "REFUNDED";
	/// <summary><c>NON_COLLECTION</c>.</summary>
	public const string NonCollection = "NON_COLLECTION";
	/// <summary><c>PENDING</c>.</summary>
	public const string Pending = "PENDING";
}
