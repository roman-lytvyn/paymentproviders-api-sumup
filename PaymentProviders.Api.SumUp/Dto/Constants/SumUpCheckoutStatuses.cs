namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Statuses of a checkout.</summary>
public static class SumUpCheckoutStatuses
{
	/// <summary><c>PENDING</c>.</summary>
	public const string Pending = "PENDING";
	/// <summary><c>FAILED</c>.</summary>
	public const string Failed = "FAILED";
	/// <summary><c>PAID</c>.</summary>
	public const string Paid = "PAID";
	/// <summary><c>EXPIRED</c>.</summary>
	public const string Expired = "EXPIRED";
}
