namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Payout plans of transactions.</summary>
public static class SumUpPayoutPlans
{
	/// <summary><c>SINGLE_PAYMENT</c>.</summary>
	public const string SinglePayment = "SINGLE_PAYMENT";
	/// <summary><c>TRUE_INSTALLMENT</c>.</summary>
	public const string TrueInstallment = "TRUE_INSTALLMENT";
	/// <summary><c>ACCELERATED_INSTALLMENT</c>.</summary>
	public const string AcceleratedInstallment = "ACCELERATED_INSTALLMENT";
}
