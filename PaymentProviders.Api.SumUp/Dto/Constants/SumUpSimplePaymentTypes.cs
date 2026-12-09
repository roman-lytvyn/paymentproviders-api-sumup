namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Simplified payment types of transactions.</summary>
public static class SumUpSimplePaymentTypes
{
	/// <summary><c>CASH</c>.</summary>
	public const string Cash = "CASH";
	/// <summary><c>CC_SIGNATURE</c>.</summary>
	public const string CcSignature = "CC_SIGNATURE";
	/// <summary><c>ELV</c>.</summary>
	public const string Elv = "ELV";
	/// <summary><c>ELV_WITHOUT_SIGNATURE</c>.</summary>
	public const string ElvWithoutSignature = "ELV_WITHOUT_SIGNATURE";
	/// <summary><c>CC_CUSTOMER_ENTERED</c>.</summary>
	public const string CcCustomerEntered = "CC_CUSTOMER_ENTERED";
	/// <summary><c>MANUAL_ENTRY</c>.</summary>
	public const string ManualEntry = "MANUAL_ENTRY";
	/// <summary><c>EMV</c>.</summary>
	public const string Emv = "EMV";
	/// <summary><c>RECURRING</c>.</summary>
	public const string Recurring = "RECURRING";
	/// <summary><c>BALANCE</c>.</summary>
	public const string Balance = "BALANCE";
	/// <summary><c>MOTO</c>.</summary>
	public const string Moto = "MOTO";
	/// <summary><c>BOLETO</c>.</summary>
	public const string Boleto = "BOLETO";
	/// <summary><c>APM</c>.</summary>
	public const string Apm = "APM";
	/// <summary><c>BITCOIN</c>.</summary>
	public const string Bitcoin = "BITCOIN";
	/// <summary><c>CARD</c>.</summary>
	public const string Card = "CARD";
}
