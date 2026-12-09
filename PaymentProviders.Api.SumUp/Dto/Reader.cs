namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// A physical card reader device that can accept in-person payments.
/// </summary>
public class Reader
{
	/// <summary>
	/// Reader creation timestamp.
	/// Example: "2023-01-18T15:16:17Z"
	/// </summary>
	[JsonProperty("created_at")]
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// Information about the underlying physical device.
	/// </summary>
	[JsonProperty("device")]
	public ReaderDevice? Device { get; set; }
	
	/// <summary>
	/// Unique identifier of the object.
	/// Note that this identifies the instance of the physical devices pairing with your SumUp account.
	/// If you DELETE a reader, and pair the device again, the ID will be different. Do not use this ID to refer to a physical device.
	/// Example: "rdr_3MSAFM23CK82VSTT4BN6RWSQ65"
	/// </summary>
	[JsonProperty("id")]
	public string Id { get; set; } = null!;

	/// <summary>
	/// Set of user-defined key-value pairs attached to the object.
	/// Example: {}
	/// </summary>
	[JsonProperty("metadata")]
	public Dictionary<string, dynamic>? Metadata { get; set; }

	/// <summary>
	/// Custom human-readable, user-defined name for easier identification of the reader.
	/// Example: "Frontdesk"
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// The status of the reader object gives information about the current state of the reader.
	/// Possible values:
	/// unknown - The reader status is unknown.
	/// processing - The reader is created and waits for the physical device to confirm the pairing.
	/// paired - The reader is paired with a merchant account and can be used with SumUp APIs.
	/// expired - The pairing is expired and no longer usable with the account. The resource needs to be recreated.
	/// Example: "paired"
	/// </summary>
	/// <seealso cref="SumUpReaderStatuses"/>
	[JsonProperty("status")]
	public string? Status { get; set; }

	/// <summary>
	/// Reader last-modification timestamp.
	/// Example: "2023-01-20T15:16:17Z"
	/// </summary>
	[JsonProperty("updated_at")]
	public DateTime UpdatedAt { get; set; }

	/// <summary>
	/// Service account SumUp manages for a paired reader.
	/// </summary>
	[JsonProperty("service_account_id")]
	public string? ServiceAccountId { get; set; }
}