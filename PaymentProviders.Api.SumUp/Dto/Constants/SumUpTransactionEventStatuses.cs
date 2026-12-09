namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Statuses of transaction events.</summary>
public static class SumUpTransactionEventStatuses
{
	/// <summary><c>FAILED</c>.</summary>
	public const string Failed = "FAILED";
	/// <summary><c>PAID_OUT</c>.</summary>
	public const string PaidOut = "PAID_OUT";
	/// <summary><c>PENDING</c>.</summary>
	public const string Pending = "PENDING";
	/// <summary><c>RECONCILED</c>.</summary>
	public const string Reconciled = "RECONCILED";
	/// <summary><c>REFUNDED</c>.</summary>
	public const string Refunded = "REFUNDED";
	/// <summary><c>SCHEDULED</c>.</summary>
	public const string Scheduled = "SCHEDULED";
	/// <summary><c>SUCCESSFUL</c>.</summary>
	public const string Successful = "SUCCESSFUL";
}
