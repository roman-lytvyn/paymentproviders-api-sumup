namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Types of transaction events.</summary>
public static class SumUpTransactionEventTypes
{
	/// <summary><c>PAYOUT</c>.</summary>
	public const string Payout = "PAYOUT";
	/// <summary><c>CHARGE_BACK</c>.</summary>
	public const string ChargeBack = "CHARGE_BACK";
	/// <summary><c>REFUND</c>.</summary>
	public const string Refund = "REFUND";
	/// <summary><c>PAYOUT_DEDUCTION</c>.</summary>
	public const string PayoutDeduction = "PAYOUT_DEDUCTION";
}
