namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Known operation types of sale payments.</summary>
public static class SumUpSalePaymentTypes
{
	/// <summary><c>purchase</c>: A normal purchase.</summary>
	public const string Purchase = "purchase";
	/// <summary><c>unreferenced_refund</c>: A negative sale, for example a deposit return.</summary>
	public const string UnreferencedRefund = "unreferenced_refund";
}
