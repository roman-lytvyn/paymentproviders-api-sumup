namespace PaymentProviders.Api.SumUp.Dto;

using System;
using Newtonsoft.Json;

public class ReaderCheckoutDetailsResponse
{
	[JsonProperty("data")]
	public ReaderCheckoutDetails? Data { get; set; }
}

/// <summary>
/// State of a checkout started on a reader.
/// </summary>
public class ReaderCheckoutDetails
{
	/// <summary>
	/// Type of the card: credit or debit. Null when no card type was specified.
	/// </summary>
	[JsonProperty("card_type")]
	public string? CardType { get; set; }

	[JsonProperty("checkout_id")]
	public string CheckoutId { get; set; } = null!;

	[JsonProperty("client_transaction_id")]
	public string ClientTransactionId { get; set; } = null!;

	[JsonProperty("created_at")]
	public DateTime CreatedAt { get; set; }

	/// <summary>
	/// Number of installments for the transaction. Required for some countries.
	/// </summary>
	[JsonProperty("installments")]
	public int? Installments { get; set; }

	/// <summary>
	/// Reason for the payment failure, or null when no failure reason is available.
	/// </summary>
	[JsonProperty("payment_failure_reason")]
	public string? PaymentFailureReason { get; set; }

	/// <summary>
	/// Status of the payment, or null when no payment status is available.
	/// </summary>
	[JsonProperty("payment_status")]
	public string? PaymentStatus { get; set; }

	/// <summary>
	/// Type of the payment. Possible values: [card, pix]
	/// </summary>
	[JsonProperty("payment_type")]
	public string? PaymentType { get; set; }

	[JsonProperty("reader_firmware_version")]
	public string? ReaderFirmwareVersion { get; set; }

	[JsonProperty("reader_serial_number")]
	public string? ReaderSerialNumber { get; set; }

	/// <summary>
	/// Current status of the checkout. Possible values: [pending, successful, failed, cancelled]
	/// </summary>
	[JsonProperty("status")]
	public string? Status { get; set; }

	/// <summary>
	/// The checkout amount, always with two decimal places in minor units
	/// (EUR 10.00 is 1000, CLP 1000 is 100000).
	/// </summary>
	[JsonProperty("total_amount")]
	public ReaderAmount? TotalAmount { get; set; }

	[JsonProperty("updated_at")]
	public DateTime UpdatedAt { get; set; }

	/// <summary>
	/// Checkout expiration timestamp. After this time the checkout is automatically cancelled.
	/// </summary>
	[JsonProperty("valid_until")]
	public DateTime? ValidUntil { get; set; }
}
