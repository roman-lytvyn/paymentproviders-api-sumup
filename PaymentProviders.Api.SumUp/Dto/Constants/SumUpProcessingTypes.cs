namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Whether a transaction was processed as credit or debit.</summary>
public static class SumUpProcessingTypes
{
	/// <summary><c>CREDIT</c>.</summary>
	public const string Credit = "CREDIT";
	/// <summary><c>DEBIT</c>.</summary>
	public const string Debit = "DEBIT";
}
