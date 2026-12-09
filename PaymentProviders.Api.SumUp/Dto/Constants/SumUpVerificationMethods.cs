namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Cardholder verification methods.</summary>
public static class SumUpVerificationMethods
{
	/// <summary><c>none</c>.</summary>
	public const string None = "none";
	/// <summary><c>signature</c>.</summary>
	public const string Signature = "signature";
	/// <summary><c>offline PIN</c>.</summary>
	public const string OfflinePin = "offline PIN";
	/// <summary><c>online PIN</c>.</summary>
	public const string OnlinePin = "online PIN";
	/// <summary><c>offline PIN + signature</c>.</summary>
	public const string OfflinePinAndSignature = "offline PIN + signature";
	/// <summary><c>na</c>.</summary>
	public const string NotApplicable = "na";
}
