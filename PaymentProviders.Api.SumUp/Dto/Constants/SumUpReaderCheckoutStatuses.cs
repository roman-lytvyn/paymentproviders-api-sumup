namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Statuses of a reader checkout.</summary>
public static class SumUpReaderCheckoutStatuses
{
	/// <summary><c>pending</c>.</summary>
	public const string Pending = "pending";
	/// <summary><c>successful</c>.</summary>
	public const string Successful = "successful";
	/// <summary><c>failed</c>.</summary>
	public const string Failed = "failed";
	/// <summary><c>cancelled</c>.</summary>
	public const string Cancelled = "cancelled";
}
