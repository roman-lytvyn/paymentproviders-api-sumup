namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Payment types of transactions.</summary>
public static class SumUpPaymentTypes
{
	/// <summary><c>CASH</c>.</summary>
	public const string Cash = "CASH";
	/// <summary><c>POS</c>.</summary>
	public const string Pos = "POS";
	/// <summary><c>ECOM</c>.</summary>
	public const string Ecom = "ECOM";
	/// <summary><c>RECURRING</c>.</summary>
	public const string Recurring = "RECURRING";
	/// <summary><c>BITCOIN</c>.</summary>
	public const string Bitcoin = "BITCOIN";
	/// <summary><c>BALANCE</c>.</summary>
	public const string Balance = "BALANCE";
	/// <summary><c>MOTO</c>.</summary>
	public const string Moto = "MOTO";
	/// <summary><c>BOLETO</c>.</summary>
	public const string Boleto = "BOLETO";
	/// <summary><c>DIRECT_DEBIT</c>.</summary>
	public const string DirectDebit = "DIRECT_DEBIT";
	/// <summary><c>APM</c>.</summary>
	public const string Apm = "APM";
	/// <summary><c>UNKNOWN</c>.</summary>
	public const string Unknown = "UNKNOWN";
}
