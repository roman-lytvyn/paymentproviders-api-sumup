namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Statuses of transactions.</summary>
public static class SumUpTransactionStatuses
{
	/// <summary><c>SUCCESSFUL</c>.</summary>
	public const string Successful = "SUCCESSFUL";
	/// <summary><c>CANCELLED</c>.</summary>
	public const string Cancelled = "CANCELLED";
	/// <summary><c>FAILED</c>.</summary>
	public const string Failed = "FAILED";
	/// <summary><c>PENDING</c>.</summary>
	public const string Pending = "PENDING";
	/// <summary><c>REFUNDED</c>.</summary>
	public const string Refunded = "REFUNDED";
	/// <summary><c>CHARGE_BACK</c>: Used only to filter the transaction history.</summary>
	public const string ChargeBack = "CHARGE_BACK";
}
