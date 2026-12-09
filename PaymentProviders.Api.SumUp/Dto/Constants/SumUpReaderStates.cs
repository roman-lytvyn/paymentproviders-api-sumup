namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>What a reader is doing at the moment.</summary>
public static class SumUpReaderStates
{
	/// <summary><c>IDLE</c>.</summary>
	public const string Idle = "IDLE";
	/// <summary><c>SELECTING_TIP</c>.</summary>
	public const string SelectingTip = "SELECTING_TIP";
	/// <summary><c>WAITING_FOR_CARD</c>.</summary>
	public const string WaitingForCard = "WAITING_FOR_CARD";
	/// <summary><c>WAITING_FOR_PIN</c>.</summary>
	public const string WaitingForPin = "WAITING_FOR_PIN";
	/// <summary><c>WAITING_FOR_SIGNATURE</c>.</summary>
	public const string WaitingForSignature = "WAITING_FOR_SIGNATURE";
	/// <summary><c>UPDATING_FIRMWARE</c>.</summary>
	public const string UpdatingFirmware = "UPDATING_FIRMWARE";
}
