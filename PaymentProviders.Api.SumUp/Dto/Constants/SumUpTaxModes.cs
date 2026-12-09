namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>How prices of a sale include tax.</summary>
public static class SumUpTaxModes
{
	/// <summary><c>NO_TAX</c>.</summary>
	public const string NoTax = "NO_TAX";
	/// <summary><c>GROSS</c>.</summary>
	public const string Gross = "GROSS";
	/// <summary><c>NET</c>.</summary>
	public const string Net = "NET";
}
