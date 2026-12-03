namespace PaymentProviders.Api.SumUp.Dto
{
	using System;
	using System.Collections.Generic;
	using System.Diagnostics;
	using Newtonsoft.Json;

	/// <summary>
	/// Full transaction resource with checkout, payout, and event details.
	/// </summary>
	[DebuggerDisplay("{ProductSummary} {Amount}{Currency} {Status}")]
	public class Transaction
	{
		/// <summary>
		/// Total amount of the transaction.
		/// </summary>
		[JsonProperty("amount")]
		public double Amount { get; set; }

		/// <summary>
		/// Three-letter ISO4217 code of the currency for the amount. Currently supported currency values are enumerated above.
		/// Possible values: [BGN, BRL, CHF, CLP, CZK, DKK, EUR, GBP, HRK, HUF, NOK, PLN, RON, SEK, USD]
		/// </summary>
		[JsonProperty("currency")]
		public string? Currency { get; set; }

		/// <summary>
		/// Unique ID of the transaction.
		/// </summary>
		[JsonProperty("id")]
		public string Id { get; set; } = null!;

		/// <summary>
		/// Current number of the installment for deferred payments.
		/// Possible values: >= 1
		/// </summary>
		[JsonProperty("installments_count")]
		public int InstallmentsCount { get; set; }

		/// <summary>
		/// Payment type used for the transaction.
		/// Possible values: [ECOM, RECURRING, BOLETO]
		/// </summary>
		[JsonProperty("payment_type")]
		public string? PaymentType { get; set; }

		/// <summary>
		/// Current status of the transaction.
		/// Possible values: [SUCCESSFUL, CANCELLED, FAILED, PENDING]
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		/// <summary>
		/// Date and time of the creation of the transaction. Response format expressed according to ISO8601 code.
		/// </summary>
		[JsonProperty("timestamp")]
		public DateTime Timestamp { get; set; }

		/// <summary>
		/// Transaction code returned by the acquirer/processing entity after processing the transaction.
		/// </summary>
		[JsonProperty("transaction_code")]
		public string? TransactionCode { get; set; }

		/// <summary>
		/// Authorization code for the transaction sent by the payment card issuer or bank. Applicable only to card payments.
		/// </summary>
		[JsonProperty("auth_code")]
		public string? AuthCode { get; set; }

		/// <summary>
		/// Entry mode of the payment details.
		/// Possible values: [CUSTOMER_ENTRY, BOLETO]
		/// </summary>
		[JsonProperty("entry_mode")]
		public string? EntryMode { get; set; }

		/// <summary>
		/// Internal unique ID of the transaction on the SumUp platform.
		/// </summary>
		[JsonProperty("internal_id")]
		public long InternalId { get; set; }

		/// <summary>
		/// Unique code of the registered merchant to whom the payment is made.
		/// </summary>
		[JsonProperty("merchant_code")]
		public string? MerchantCode { get; set; }

		/// <summary>
		/// Amount of the tip (out of the total transaction amount).
		/// </summary>
		[JsonProperty("tip_amount")]
		public double TipAmount { get; set; }

		/// <summary>
		/// Amount of the applicable VAT (out of the total transaction amount).
		/// </summary>
		[JsonProperty("vat_amount")]
		public double VatAmount { get; set; }

		/// <summary>
		/// Payout plan of the registered user at the time when the transaction was made.
		/// Possible values: [SINGLE_PAYMENT, TRUE_INSTALLMENT, ACCELERATED_INSTALLMENT]
		/// </summary>
		[JsonProperty("payout_plan")]
		public string? PayoutPlan { get; set; }

		/// <summary>
		/// Number of payouts that are made to the registered user specified in the user property.
		/// </summary>
		[JsonProperty("payouts_received")]
		public int PayoutsReceived { get; set; }

		/// <summary>
		/// Total number of payouts to the registered user specified in the user property.
		/// </summary>
		[JsonProperty("payouts_total")]
		public int PayoutsTotal { get; set; }

		/// <summary>
		/// Short description of the payment. The value is taken from the description property of the related checkout resource.
		/// </summary>
		[JsonProperty("product_summary")]
		public string? ProductSummary { get; set; }

		/// <summary>
		/// Details of the payment card.
		/// </summary>
		[JsonProperty("card")]
		public Card? Card { get; set; }

		/// <summary>
		/// List of events related to the transaction.
		/// </summary>
		[JsonProperty("events")]
		public List<Event>? Events { get; set; }

		/// <summary>
		/// Indication of the precision of the geographical position received from the payment terminal.
		/// </summary>
		[JsonProperty("horizontal_accuracy")]
		public double HorizontalAccuracy { get; set; }

		/// <summary>
		/// Latitude value from the coordinates of the payment location (as received from the payment terminal reader).
		/// Possible values: less or equal 90
		/// </summary>
		[JsonProperty("lat")]
		public double Lat { get; set; }

		/// <summary>
		/// List of hyperlinks for accessing related resources.
		/// </summary>
		[JsonProperty("links")]
		public List<Link>? Links { get; set; }

		/// <summary>
		/// Local date and time of the creation of the transaction.
		/// </summary>
		[JsonProperty("local_time")]
		public DateTime LocalTime { get; set; }

		/// <summary>
		/// Details of the payment location as received from the payment terminal.
		/// </summary>
		[JsonProperty("location")]
		public Location? Location { get; set; }

		/// <summary>
		/// Longitude value from the coordinates of the payment location (as received from the payment terminal reader).
		/// Possible values: less or equal 180
		/// </summary>
		[JsonProperty("lon")]
		public double Lon { get; set; }

		/// <summary>
		/// Payout type for the transaction.
		/// Possible values: [BANK_ACCOUNT, BALANCE, PREPAID_CARD] 
		/// </summary>
		[JsonProperty("payout_type")]
		public string? PayoutType { get; set; }

		/// <summary>
		/// List of products from the merchant's catalog for which the transaction serves as a payment.
		/// </summary>
		[JsonProperty("products")]
		public List<Product>? Products { get; set; }

		/// <summary>
		/// Simple name of the payment type.
		/// Possible values: [MOTO, CASH, CC_SIGNATURE, ELV, CC_CUSTOMER_ENTERED, MANUAL_ENTRY, EMV]
		/// </summary>
		[JsonProperty("simple_payment_type")]
		public string? SimplePaymentType { get; set; }

		/// <summary>
		/// Status generated from the processing status and the latest transaction state.
		/// Possible values: [SUCCESSFUL, PAID_OUT, CANCEL_FAILED, CANCELLED, CHARGEBACK, FAILED, REFUND_FAILED, REFUNDED, NON_COLLECTION]
		/// </summary>
		[JsonProperty("simple_status")]
		public string? SimpleStatus { get; set; }

		/// <summary>
		/// Indicates whether tax deduction is enabled for the transaction.
		/// </summary>
		[JsonProperty("tax_enabled")]
		public bool TaxEnabled { get; set; }

		/// <summary>
		/// List of transaction events related to the transaction.
		/// </summary>
		[JsonProperty("transaction_events")]
		public List<TransactionEvent>? TransactionEvents { get; set; }

		/// <summary>
		/// Email address of the registered user (merchant) to whom the payment is made.
		/// </summary>
		[JsonProperty("username")]
		public string? Username { get; set; }

		/// <summary>
		/// List of VAT rates applicable to the transaction.
		/// </summary>
		[JsonProperty("vat_rates")]
		public List<TransactionVatRate>? VatRates { get; set; }

		/// <summary>
		/// Verification method used for the transaction.
		/// Possible values: [none, signature, offline pin, online pin, offline pin + signature, confirmation code verified]
		/// </summary>
		[JsonProperty("verification_method")]
		public string? VerificationMethod { get; set; }

		/// <summary>
		/// External transaction identifier supplied by the client.
		/// </summary>
		[JsonProperty("foreign_transaction_id")]
		public string? ForeignTransactionId { get; set; }

		/// <summary>
		/// Client-supplied identifier of the transaction.
		/// </summary>
		[JsonProperty("client_transaction_id")]
		public string? ClientTransactionId { get; set; }

		/// <summary>
		/// Total SumUp transaction fee in major units of the transaction's currency.
		/// </summary>
		[JsonProperty("fee_amount")]
		public double? FeeAmount { get; set; }

		/// <summary>
		/// Internal SumUp identifier of the merchant.
		/// </summary>
		[JsonProperty("merchant_id")]
		public long? MerchantId { get; set; }

		/// <summary>
		/// Whether the transaction was processed as credit or debit.
		/// Possible values: [CREDIT, DEBIT]
		/// </summary>
		[JsonProperty("process_as")]
		public string? ProcessAs { get; set; }

		/// <summary>
		/// The date of the payout.
		/// </summary>
		[JsonProperty("payout_date")]
		public DateTime? PayoutDate { get; set; }

		/// <summary>
		/// Device the transaction was made on.
		/// </summary>
		[JsonProperty("device_info")]
		public TransactionDevice? DeviceInfo { get; set; }

		/// <summary>
		/// Card account of an ELV transaction.
		/// </summary>
		[JsonProperty("elv_account")]
		public ElvAccount? ElvAccount { get; set; }
	}
}