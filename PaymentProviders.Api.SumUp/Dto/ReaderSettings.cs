namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>
/// Menu lock configuration of a Solo reader.
/// </summary>
public class ReaderMenuLock
{
	/// <summary>
	/// Whether menu lock is enabled.
	/// </summary>
	[JsonProperty("enabled", NullValueHandling = NullValueHandling.Ignore)]
	public bool? Enabled { get; set; }

	/// <summary>
	/// Four-digit PIN used to unlock the reader's menu.
	/// </summary>
	[JsonProperty("passcode", NullValueHandling = NullValueHandling.Ignore)]
	public string? Passcode { get; set; }
}

public class ReaderSettingsResponse
{
	[JsonProperty("data")]
	public ReaderSettings? Data { get; set; }
}

/// <summary>
/// Menu lock settings to update for a Solo reader.
/// </summary>
public class ReaderSettings
{
	[JsonProperty("menu_lock")]
	public ReaderMenuLock? MenuLock { get; set; }
}

/// <summary>
/// Settings to update on a Solo reader. Provide at least one of <c>Enabled</c> or <c>Passcode</c> in the menu lock.
/// </summary>
public class ReaderSettingsToUpdate
{
	[JsonProperty("menu_lock")]
	public ReaderMenuLock MenuLock { get; set; } = null!;
}

public class ReaderSettingsUpdateResponse
{
	[JsonProperty("data")]
	public ReaderSettingsUpdateResult? Data { get; set; }
}

public class ReaderSettingsUpdateResult
{
	/// <summary>
	/// Settings included in the update.
	/// </summary>
	[JsonProperty("menu_lock")]
	public ReaderMenuLock? MenuLock { get; set; }

	/// <summary>
	/// "applied" when the reader applied the settings update.
	/// </summary>
	[JsonProperty("status")]
	public string? Status { get; set; }
}
