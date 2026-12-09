namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Whether a card is processed as credit or debit (lowercase form).</summary>
public static class SumUpCardFundingTypes
{
	/// <summary><c>credit</c>.</summary>
	public const string Credit = "credit";
	/// <summary><c>debit</c>.</summary>
	public const string Debit = "debit";
	/// <summary><c>unknown</c>: Returned for sales only.</summary>
	public const string Unknown = "unknown";
}
