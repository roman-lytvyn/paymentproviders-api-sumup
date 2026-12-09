namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Types of payout entries.</summary>
public static class SumUpPayoutTypes
{
	/// <summary><c>PAYOUT</c>.</summary>
	public const string Payout = "PAYOUT";
	/// <summary><c>CHARGE_BACK_DEDUCTION</c>.</summary>
	public const string ChargeBackDeduction = "CHARGE_BACK_DEDUCTION";
	/// <summary><c>REFUND_DEDUCTION</c>.</summary>
	public const string RefundDeduction = "REFUND_DEDUCTION";
	/// <summary><c>DD_RETURN_DEDUCTION</c>.</summary>
	public const string DdReturnDeduction = "DD_RETURN_DEDUCTION";
	/// <summary><c>BALANCE_DEDUCTION</c>.</summary>
	public const string BalanceDeduction = "BALANCE_DEDUCTION";
}
