namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Pairing statuses of a reader.</summary>
public static class SumUpReaderStatuses
{
	/// <summary><c>unknown</c>: The reader status is unknown.</summary>
	public const string Unknown = "unknown";
	/// <summary><c>processing</c>: The reader is created and waits for the physical device to confirm the pairing.</summary>
	public const string Processing = "processing";
	/// <summary><c>paired</c>: The reader is paired with a merchant account and can be used with SumUp APIs.</summary>
	public const string Paired = "paired";
	/// <summary><c>expired</c>: The pairing is expired; the reader has to be created again.</summary>
	public const string Expired = "expired";
}
