namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Transaction types in the transaction history.</summary>
public static class SumUpTransactionHistoryTypes
{
	/// <summary><c>PAYMENT</c>.</summary>
	public const string Payment = "PAYMENT";
	/// <summary><c>REFUND</c>.</summary>
	public const string Refund = "REFUND";
	/// <summary><c>CHARGE_BACK</c>.</summary>
	public const string ChargeBack = "CHARGE_BACK";
}
