namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>A closed sale (v1.0).</summary>
public class Sale
{
	/// <summary>
	/// The ID of the sale.
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// Identity UUID of the cashier who processed the sale. Omitted when the cashier
	/// identity is unknown.
	/// </summary>
	[JsonProperty("user_id")]
	public string? UserId { get; set; }

	/// <summary>
	/// The currency of the sale.
	/// </summary>
	[JsonProperty("currency")]
	public SaleCurrency? Currency { get; set; }

	/// <summary>
	/// Human-readable name of the sale (not unique, not the sale id).
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// Optional note attached to the sale, visible on receipts and the UI.
	/// </summary>
	[JsonProperty("note")]
	public string? Note { get; set; }

	/// <summary>
	/// The lines sold in this sale, in the order they were added to the cart.
	/// Includes merchant fees (`type: "FEE"`) when present; fee details are in `features`.
	/// </summary>
	[JsonProperty("items")]
	public List<SaleItem>? Items { get; set; }

	/// <summary>
	/// Sale-level pricing aggregate, parallel to `SaleItemPrice` on each `SaleItem`.
	/// 
	/// Line-level breakdown (unit price, line discounts, per-line taxes) lives on
	/// `items[].price`. This object holds the rolled-up totals and cart-level
	/// adjustments that consumers use for receipts and payment reconciliation.
	/// </summary>
	[JsonProperty("price")]
	public SaleTotals? Price { get; set; }

	/// <summary>One of NO_TAX, GROSS, NET.</summary>
	/// <seealso cref="SumUpTaxModes"/>
	[JsonProperty("tax_mode")]
	public string? TaxMode { get; set; }

	/// <summary>
	/// Information about the source of the sale.
	/// </summary>
	[JsonProperty("source")]
	public SaleSource? Source { get; set; }

	/// <summary>
	/// Payments on this sale, in the order they were recorded.
	/// </summary>
	[JsonProperty("payments")]
	public List<SalePayment>? Payments { get; set; }

	/// <summary>
	/// Instant when the sale was created.
	/// </summary>
	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	/// <summary>
	/// Instant when the sale was closed. Always present: non-finalised sales are never returned.
	/// </summary>
	[JsonProperty("closed_at")]
	public DateTime? ClosedAt { get; set; }

	/// <summary>Currently always CLOSED.</summary>
	[JsonProperty("state")]
	public string? State { get; set; }
}

/// <summary>
/// The currency of the sale.
/// </summary>
public class SaleCurrency
{
	/// <summary>ISO 4217 code.</summary>
	[JsonProperty("code")]
	public string? Code { get; set; }

	/// <summary>Number of decimal places of the minor unit.</summary>
	[JsonProperty("scale")]
	public int Scale { get; set; }
}

/// <summary>Sale totals in minor units.</summary>
public class SaleTotals
{
	/// <summary>
	/// Final net total for the sale: sum of `items[].price.total_net_amount_final`
	/// after cart-level discounts (tips excluded).
	/// In minor units according to `Sale.currency.scale`.
	/// </summary>
	[JsonProperty("net_amount")]
	public long NetAmount { get; set; }

	/// <summary>
	/// Final gross total for the sale: sum of `items[].price.total_gross_amount_final`
	/// after cart-level discounts (tips excluded).
	/// Same value as search `total_amount`, in minor units according to `Sale.currency.scale`.
	/// Payment amounts include tips and can therefore differ from this gross total.
	/// </summary>
	[JsonProperty("gross_amount")]
	public long GrossAmount { get; set; }

	/// <summary>
	/// Discounts applied at cart level. Item-level discounts remain on
	/// `items[].price.discounts`.
	/// </summary>
	[JsonProperty("cart_discounts")]
	public List<SaleDiscountLine>? CartDiscounts { get; set; }

	/// <summary>
	/// Tax lines aggregated across the sale (after cart-level discounts).
	/// Per-line tax detail remains on `items[].price.taxes` / `taxes_final`.
	/// </summary>
	[JsonProperty("taxes")]
	public List<SaleTaxLine>? Taxes { get; set; }
}

/// <summary>
/// Information about the source of the sale.
/// </summary>
public class SaleSource
{
	/// <summary>POS, ONLINE_PAYMENTS, KIOSK, ONLINE_STORE, SOLO, ...</summary>
	/// <seealso cref="SumUpSaleChannels"/>
	[JsonProperty("channel")]
	public string? Channel { get; set; }

	/// <summary>
	/// The sub_channel is an optional field that can be used to provide more
	/// information about the sale_channel. For example, if the sale_channel is
	/// ONLINE_PAYMENTS, the sub_channel could be "WIX" or "QR_CODE" or "WOOCOMMERCE".
	/// </summary>
	[JsonProperty("sub_channel")]
	public string? SubChannel { get; set; }

	/// <summary>
	/// An external reference ID for connecting orders/sales between products
	/// </summary>
	[JsonProperty("external_id")]
	public string? ExternalId { get; set; }

	/// <summary>
	/// An external reference ID for the sub-channel.
	/// For example, when channel is BOOKINGS and sub_channel is POS,
	/// this can hold the OMS order ID while external_id holds the appointment ID.
	/// </summary>
	[JsonProperty("external_sub_channel_id")]
	public string? ExternalSubChannelId { get; set; }
}

/// <summary>
/// A single line of a sale.
/// 
/// The envelope (id, type, name, quantity, unit_of_measure, price) is stable and
/// type-agnostic: any consumer can render and total a line from these fields alone.
/// Type-specific data is in `features`. There is no per-type object and no discriminator,
/// so a new item type does not change this schema.
/// </summary>
public class SaleItem
{
	/// <summary>
	/// Stable identifier of the line within the sale. Used for linking (e.g. deposits).
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// Classifies a sale line. Not a schema subclass.
	/// 
	/// Known values: `CATALOG`, `DEPOSIT`, `GIFT_CARD`, `CUSTOM`, `FEE`.
	/// 
	/// `FEE` lines represent merchant-charged fees on the sale (e.g. shipping, service
	/// charge, surcharge, cancellation). They participate in sale totals like any other
	/// line; type-specific data is carried in `features` (see `SaleItemFeature` for the
	/// conventional feature keys).
	/// 
	/// This is intentionally an open string, NOT a closed enum: new values are added
	/// over time as pure data and consumers MUST tolerate unknown values, rendering the
	/// line from the generic envelope (name, quantity, price, taxes) and reading any
	/// extra information from `features`.
	/// </summary>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>
	/// Display name of the line.
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// The numerical value representing the quantity in the specified unit.
	/// </summary>
	[JsonProperty("quantity")]
	public double Quantity { get; set; }

	/// <summary>
	/// The unit of measure of the item.
	/// </summary>
	[JsonProperty("unit_of_measure")]
	public SaleUnitOfMeasure? UnitOfMeasure { get; set; }

	/// <summary>IN_HOUSE or TAKE_AWAY.</summary>
	/// <seealso cref="SumUpSaleServiceTypes"/>
	[JsonProperty("service_type")]
	public string? ServiceType { get; set; }

	/// <summary>
	/// Optional free-text note attached to the line, visible on receipts.
	/// </summary>
	[JsonProperty("note")]
	public string? Note { get; set; }

	/// <summary>
	/// Pricing for a single line, valid for every item type.
	/// 
	/// Merges the standard amounts (with tax breakdown) and the final amounts (after
	/// discounts/modifiers).
	/// 
	/// Totals and tax amounts can be negative for return-like operations (for example
	/// a deposit with `operation_type` = `RETURN`).
	/// </summary>
	[JsonProperty("price")]
	public SaleItemPrice? Price { get; set; }

	/// <summary>
	/// Categories the line belongs to. A shared optional structure available to any
	/// line; not a per-type field.
	/// </summary>
	[JsonProperty("categories")]
	public List<SaleCategory>? Categories { get; set; }

	/// <summary>
	/// Modifiers customise a line (e.g. "oat milk" on a cappuccino). A shared
	/// optional structure available to any line; not a per-type field.
	/// </summary>
	[JsonProperty("modifiers")]
	public List<SaleModifier>? Modifiers { get; set; }

	/// <summary>
	/// Outward identifiers and links for a line, kept in one place rather than scattered
	/// per item type.
	/// </summary>
	[JsonProperty("references")]
	public SaleItemReferences? References { get; set; }

	/// <summary>
	/// Named, typed, type-specific data. New item types add their data here as
	/// features instead of new schema variants. See `SaleItemFeature` for per-type examples.
	/// </summary>
	[JsonProperty("features")]
	public List<SaleItemFeature>? Features { get; set; }
}

/// <summary>
/// The unit of measure of the item.
/// </summary>
public class SaleUnitOfMeasure
{
	/// <summary>
	/// The group of the unit of measure.
	/// </summary>
	[JsonProperty("group_id")]
	public string? GroupId { get; set; }

	/// <summary>
	/// The specific unit of measure within the group.
	/// </summary>
	[JsonProperty("unit_id")]
	public string? UnitId { get; set; }

	/// <summary>
	/// The ratio of the specified unit to the base unit of the group.
	/// </summary>
	[JsonProperty("unit_ratio")]
	public double? UnitRatio { get; set; }
}

/// <summary>Item pricing in minor units.</summary>
public class SaleItemPrice
{
	/// <summary>
	/// The price of a single unit. If the tax_mode is GROSS it includes taxes,
	/// otherwise no tax is included. It does NOT include discounts.
	/// </summary>
	[JsonProperty("unit_amount")]
	public long UnitAmount { get; set; }

	/// <summary>
	/// The net amount (including modifiers if applied). It does NOT include discounts.
	/// </summary>
	[JsonProperty("total_net_amount")]
	public long TotalNetAmount { get; set; }

	/// <summary>
	/// The gross amount (including modifiers if applied). It does NOT include discounts.
	/// </summary>
	[JsonProperty("total_gross_amount")]
	public long TotalGrossAmount { get; set; }

	/// <summary>
	/// Taxes applied on top of the net amount resulting in the gross amount.
	/// </summary>
	[JsonProperty("taxes")]
	public List<SaleTaxLine>? Taxes { get; set; }

	/// <summary>
	/// Discounts applied. Discount amounts do not affect `total_net_amount` /
	/// `total_gross_amount`; they are reflected in the `*_final` amounts.
	/// </summary>
	[JsonProperty("discounts")]
	public List<SaleDiscountLine>? Discounts { get; set; }

	/// <summary>
	/// The final net amount including discounts and modifiers. Equals `total_net_amount` if no discounts apply.
	/// </summary>
	[JsonProperty("total_net_amount_final")]
	public long TotalNetAmountFinal { get; set; }

	/// <summary>
	/// The final gross amount including discounts, modifiers and taxes. Equals `total_gross_amount` if no discounts apply.
	/// </summary>
	[JsonProperty("total_gross_amount_final")]
	public long TotalGrossAmountFinal { get; set; }

	/// <summary>
	/// Taxes applied on top of `total_net_amount_final` resulting in `total_gross_amount_final`. Equals `taxes` if no discounts apply.
	/// </summary>
	[JsonProperty("taxes_final")]
	public List<SaleTaxLine>? TaxesFinal { get; set; }
}

public class SaleCategory
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }
}

public class SaleModifier
{
	/// <summary>
	/// Modifier id, coming from the Item Catalog
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// Modifier name, coming from the Item Catalog
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// Modifier set attached to an item.
	/// </summary>
	[JsonProperty("set")]
	public SaleCategory? Set { get; set; }

	/// <summary>
	/// The numerical value representing the quantity in the specified unit.
	/// </summary>
	[JsonProperty("quantity")]
	public double Quantity { get; set; }

	[JsonProperty("price")]
	public SaleItemPrice? Price { get; set; }
}

/// <summary>
/// Outward identifiers and links for a line, kept in one place rather than scattered
/// per item type.
/// </summary>
public class SaleItemReferences
{
	/// <summary>SUMUP or EXTERNAL.</summary>
	[JsonProperty("catalog_source")]
	public string? CatalogSource { get; set; }

	/// <summary>
	/// Reference to the backing catalog entity (item variant, deposit, ...),
	/// typically a URN such as
	/// `urn:sumup:pos:variant:${MERCHANT_CODE}:${ITEM_ID}:${VARIANT_ID}` or
	/// `urn:sumup:pos:deposit:${MERCHANT_CODE}:${DEPOSIT_ID}`.
	/// Empty for ad-hoc / manual lines. Type-agnostic on purpose: a new item type
	/// backed by a catalog entity reuses this field instead of adding its own.
	/// </summary>
	[JsonProperty("catalog_reference")]
	public string? CatalogReference { get; set; }

	/// <summary>
	/// An external reference id connecting this line to another system.
	/// </summary>
	[JsonProperty("external_id")]
	public string? ExternalId { get; set; }

	/// <summary>
	/// Stock keeping unit, enriched from the Catalog when available.
	/// </summary>
	[JsonProperty("sku")]
	public string? Sku { get; set; }
}

/// <summary>
/// A named, typed characteristic of a line. New item types add data here instead of
/// a typed sub-object per type.
/// 
/// Examples by item type (illustrative, not exhaustive):
///   - DEPOSIT:   `operation_type` = "SALE", `linked_line_id` = "line-1"
///   - GIFT_CARD: `gift_card_reference` = "GCMINGXPC5"
///   - CATALOG:   `variant_name` = "Large", `item_id` / `variant_id` (TEXT),
///                `reporting_category_id` = "cat-..."
///   - FEE:       `fee_type` = "SHIPPING" (required); optional `fee_id`,
///                `value_absolute` or `value_percentage`, and per-type metadata
///                features such as `delivery_name` / `tracking_reference` (shipping),
///                `card_type` / `scheme` (surcharge), or `policy_id` (cancellation)
///   - (future) SUBSCRIPTION: `billing_period` = "P1M", `renews_at` = "2026-07-02"
/// 
/// Conventional `FEE` feature keys:
///   - `fee_type` (TEXT, required): `SHIPPING`, `SURCHARGE`, `SERVICE_CHARGE`, or
///     `CANCELLATION`
///   - `fee_id` (TEXT, optional): identifier of the fee definition
///   - `value_absolute` (INTEGER, optional): configured absolute value in minor units
///     of the sale currency (the charged amount is on `price`)
///   - `value_percentage` (INTEGER, optional): configured percentage in minor units
///     (1/100000; e.g. 10000 = 10%)
///   - Per-type metadata (optional, TEXT unless noted): `delivery_name`,
///     `tracking_reference` (shipping); `card_type`, `scheme` (surcharge);
///     `policy_id` (cancellation)
/// </summary>
public class SaleItemFeature
{
	/// <summary>
	/// The feature name/key.
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>TEXT, INTEGER, DECIMAL, DATE or BOOLEAN.</summary>
	[JsonProperty("value_type")]
	public string? ValueType { get; set; }

	/// <summary>
	/// The feature value in canonical string form, to be parsed per `value_type`
	/// (e.g. INTEGER -&gt; "3", DECIMAL -&gt; "1.50", DATE -&gt; "2026-07-02",
	/// BOOLEAN -&gt; "true"). Carrying it as a string keeps the wire format stable as
	/// new feature names and value types are introduced.
	/// </summary>
	[JsonProperty("value")]
	public string? Value { get; set; }
}

public class SaleTaxLine
{
	/// <summary>
	/// Tax ID from the Tax Service (External Id)
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// Tax name, e.g. "MwSt."
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// The tax rate percentage in minor units (1/100000). For example 19000 = 19%.
	/// </summary>
	[JsonProperty("percentage")]
	public long Percentage { get; set; }

	/// <summary>
	/// Net amount before applying the tax.
	/// The value of the amount in minor units of the currency according to the Sale.currency.scale.
	/// </summary>
	[JsonProperty("net_amount")]
	public long NetAmount { get; set; }

	/// <summary>
	/// Gross amount after applying the tax.
	/// The value of the amount in minor units of the currency according to the Sale.currency.scale.
	/// </summary>
	[JsonProperty("gross_amount")]
	public long GrossAmount { get; set; }

	/// <summary>
	/// Amount of tax.
	/// The value of the amount in minor units of the currency according to the Sale.currency.scale.
	/// </summary>
	[JsonProperty("tax_amount")]
	public long TaxAmount { get; set; }
}

/// <summary>
/// Object representing information about single discount line.
/// </summary>
public class SaleDiscountLine
{
	/// <summary>
	/// An id used to associate a discount line with a specific discount.
	/// Since we can apply multiple discounts (e.g. 2x 10% whole cart off)
	/// we need to be able to identify which discount line belongs to which cart discount.
	/// Recommended to use UUID identifiers.
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// A description or reason of the discount.
	/// </summary>
	[JsonProperty("description")]
	public string? Description { get; set; }

	/// <summary>
	/// Specifies where discount was applied by user (either merchant or consumer):
	/// - CART: Applied to the whole cart (calculated and distributed per sale item)
	/// - ITEM: Applied to specific sale item
	/// 
	/// *Accepted values:* ["ITEM", "CART"].
	/// </summary>
	[JsonProperty("level")]
	public string? Level { get; set; }

	/// <summary>
	/// The source of discount. Exactly one property must be set.
	/// </summary>
	[JsonProperty("source")]
	public Dictionary<string, dynamic>? Source { get; set; }

	/// <summary>
	/// The value type of the discount, either a percentage based or absolute monetary value.
	/// 
	/// It is required that only one of the following is set:
	/// - absolute
	/// - percentage.
	/// </summary>
	[JsonProperty("value")]
	public SaleDiscountValue? Value { get; set; }

	/// <summary>
	/// The net amount of the discount.
	/// The value of the amount in minor units of the currency according to the Sale.currency.scale.
	/// </summary>
	[JsonProperty("net_amount")]
	public long NetAmount { get; set; }

	/// <summary>
	/// The gross amount of the discount.
	/// The value of the amount in minor units of the currency according to the Sale.currency.scale.
	/// </summary>
	[JsonProperty("gross_amount")]
	public long GrossAmount { get; set; }

	/// <summary>
	/// The tax amount of the discount.
	/// The value of the amount in minor units of the currency according to the Sale.currency.scale.
	/// </summary>
	[JsonProperty("tax_amount")]
	public long TaxAmount { get; set; }
}

/// <summary>
/// The value type of the discount, either a percentage based or absolute monetary value.
/// 
/// It is required that only one of the following is set:
/// - absolute
/// - percentage.
/// </summary>
public class SaleDiscountValue
{
	/// <summary>
	/// The absolute value in minor units of the currency according to the Sale.currency.scale.
	/// Example: 10000 = 10.00
	/// </summary>
	[JsonProperty("absolute")]
	public long? Absolute { get; set; }

	/// <summary>
	/// The percentage in minor units (1/100000).
	/// 
	/// Examples:
	/// - 10% -&gt; 0.10 (decimal) = 10000 (minor units)
	/// - 15.5% -&gt; 0.155 (decimal) = 15500 (minor units)
	/// - 0.001% -&gt; 0.00001 (decimal) = 1 (minor units)
	/// </summary>
	[JsonProperty("percentage")]
	public double? Percentage { get; set; }
}

/// <summary>
/// Payment on a closed sale, for bookkeeping and reconciliation.
/// 
/// Acquirer/processing cost is not on this object. Merchant-charged fees (shipping, service
/// charge, etc.) appear as `type: "FEE"` item lines in `Sale.items`.
/// </summary>
public class SalePayment
{
	/// <summary>
	/// Payment method on public sales read API v1.0.
	/// Digital wallets are first-class methods. Gift card payments use `gift_card`, not `apm`.
	/// Values use lowercase snake_case. Known values are `card`, `cash`, `apm`, `external`,
	/// `apple_pay`, `google_pay`, `whatsapp_pay`, and `gift_card`.
	/// Additional values may be returned as new payment methods become available.
	/// </summary>
	/// <seealso cref="SumUpSalePaymentMethods"/>
	[JsonProperty("method")]
	public string? Method { get; set; }

	/// <summary>
	/// The reference to the actual payment used for this sale, e.g. the sumup transaction code.
	/// </summary>
	[JsonProperty("reference")]
	public string? Reference { get; set; }

	/// <summary>
	/// Payment operation type.
	/// This is distinct from the payment instrument in `method`.
	/// Values use lowercase snake_case. Known values are `purchase` for a normal purchase
	/// and `unreferenced_refund` for negative sales such as deposit returns.
	/// </summary>
	/// <seealso cref="SumUpSalePaymentTypes"/>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>
	/// The amount of the payment including tips.
	/// The value of the amount in minor units of `Sale.currency`.
	/// </summary>
	[JsonProperty("amount")]
	public long Amount { get; set; }

	/// <summary>FAILED, SUCCESSFUL or CANCELED.</summary>
	/// <seealso cref="SumUpSalePaymentStatuses"/>
	[JsonProperty("status")]
	public string? Status { get; set; }

	/// <summary>
	/// Alternative payment method type when `method` is `apm`.
	/// Gift card is not an APM on this API.
	/// Values use lowercase snake_case. Known values are `qr_code_pix`, `sepa_dd`, `paypal`,
	/// `sumup_pay`, `twint`, and `iris`.
	/// Additional values may be returned as new alternative payment methods become available.
	/// </summary>
	/// <seealso cref="SumUpSaleApmTypes"/>
	[JsonProperty("apm_type")]
	public string? ApmType { get; set; }

	/// <summary>
	/// Card brand, credit/debit processing type, and last four digits.
	/// </summary>
	[JsonProperty("card")]
	public SalePaymentCard? Card { get; set; }

	/// <summary>
	/// Gift card used for this payment. Present when `method` is `gift_card` and the gift card
	/// id is known.
	/// Gift card IDs use the format "GC" followed by 9 alphanumeric characters
	/// (e.g. GCZ3NTMB1V).
	/// </summary>
	[JsonProperty("gift_card")]
	public SalePaymentGiftCard? GiftCard { get; set; }

	/// <summary>
	/// UTC date-time when SumUp recorded this payment’s exposed `status` (successful, failed,
	/// or canceled). Server processed time when available; otherwise the payment provider’s
	/// transaction time. Not the device clock.
	/// </summary>
	[JsonProperty("processed_at")]
	public DateTime? ProcessedAt { get; set; }
}

/// <summary>
/// Card brand, credit/debit processing type, and last four digits.
/// </summary>
public class SalePaymentCard
{
	/// <summary>
	/// The brand of the card.
	/// Input is case-insensitive; the canonical form is lowercase snake_case.
	/// **VALUES**: [amex, cup, diners, discover, elo, elv, hipercard, jcb, maestro, mastercard, visa, visa_electron,
	/// visa_vpay, vr, eftpos, conecs, swile, girocard, interac, sumup, bancomat].
	/// </summary>
	/// <seealso cref="SumUpSaleCardBrands"/>
	[JsonProperty("brand")]
	public string? Brand { get; set; }

	/// <summary>credit, debit or unknown.</summary>
	/// <seealso cref="SumUpCardFundingTypes"/>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>
	/// The last 4 digits of the card used for the payment.
	/// </summary>
	[JsonProperty("last_4_digits")]
	public string? Last4Digits { get; set; }
}

/// <summary>
/// Gift card used for this payment. Present when `method` is `gift_card` and the gift card
/// id is known.
/// Gift card IDs use the format "GC" followed by 9 alphanumeric characters
/// (e.g. GCZ3NTMB1V).
/// </summary>
public class SalePaymentGiftCard
{
	[JsonProperty("id")]
	public string? Id { get; set; }
}

/// <summary>A page of sales; pass <see cref="PaginationToken"/> to fetch the next one.</summary>
public class SalePage
{
	[JsonProperty("items")]
	public List<Sale>? Items { get; set; }

	[JsonProperty("pagination_token")]
	public string? PaginationToken { get; set; }
}

/// <summary>Filters for searching sales. Only supplied fields are sent.</summary>
public class SaleSearchRequest
{
	/// <summary>
	/// Sale created **on or after** this instant (inclusive).
	/// </summary>
	[JsonProperty("start_date", NullValueHandling = NullValueHandling.Ignore)]
	public DateTime? StartDate { get; set; }

	/// <summary>
	/// Sale created **on or before** this instant (inclusive).
	/// </summary>
	[JsonProperty("end_date", NullValueHandling = NullValueHandling.Ignore)]
	public DateTime? EndDate { get; set; }

	/// <summary>Currently only CLOSED.</summary>
	[JsonProperty("sale_statuses", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? SaleStatuses { get; set; }

	/// <summary>PAID or CHARGED_BACK.</summary>
	/// <seealso cref="SumUpSalePaymentFilterStatuses"/>
	[JsonProperty("payment_statuses", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? PaymentStatuses { get; set; }

	/// <summary>POS, ONLINE_PAYMENTS, KIOSK, ONLINE_STORE, SOLO, ORDER_AND_PAY, INVOICE, BOOKINGS, ORDER_AGGREGATOR, SUBSCRIPTIONS, UNKNOWN.</summary>
	/// <seealso cref="SumUpSaleChannels"/>
	[JsonProperty("sales_channels", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? SalesChannels { get; set; }

	/// <summary>
	/// Opaque token from the previous search response. To load the next page, send it with
	/// the same filters. Not interchangeable with tokens from `GET /sales`.
	/// </summary>
	[JsonProperty("pagination_token", NullValueHandling = NullValueHandling.Ignore)]
	public string? PaginationToken { get; set; }

	/// <summary>
	/// Maximum number of results per page.
	/// </summary>
	[JsonProperty("pagination_limit", NullValueHandling = NullValueHandling.Ignore)]
	public int? PaginationLimit { get; set; }
}

/// <summary>
/// Search hits and an optional pagination token. Results are ordered **newest first** by sale close date.
/// </summary>
public class SaleSearchResponse
{
	[JsonProperty("items")]
	public List<SaleSearchItem>? Items { get; set; }

	[JsonProperty("pagination_token")]
	public string? PaginationToken { get; set; }
}

/// <summary>
/// Summary row for a sale in search results. Use `GET /sales/{sale_id}` for the full `Sale`.
/// </summary>
public class SaleSearchItem
{
	/// <summary>
	/// Sale identifier.
	/// </summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>
	/// Identity UUID of the cashier who processed the sale. Omitted when the cashier
	/// identity is unknown.
	/// </summary>
	[JsonProperty("user_id")]
	public string? UserId { get; set; }

	/// <summary>
	/// Lifecycle state of the sale.
	/// Non-finalised sales are never returned; only fully-paid sales.
	/// </summary>
	[JsonProperty("state")]
	public string? State { get; set; }

	/// <summary>
	/// Display name of the sale when set; otherwise a concatenation of item names with
	/// quantities. Omitted when neither is available.
	/// </summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>
	/// Checkout tax mode for the sale. Same values as `Sale.tax_mode`.
	/// </summary>
	/// <seealso cref="SumUpTaxModes"/>
	[JsonProperty("tax_mode")]
	public string? TaxMode { get; set; }

	/// <summary>
	/// The currency of the sale.
	/// </summary>
	[JsonProperty("currency")]
	public string? Currency { get; set; }

	/// <summary>Total in minor units.</summary>
	[JsonProperty("total_amount")]
	public long TotalAmount { get; set; }

	/// <summary>
	/// Instant when the sale was created.
	/// </summary>
	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	/// <summary>
	/// Instant when the sale was closed. Always present: non-finalised sales are never returned.
	/// </summary>
	[JsonProperty("closed_at")]
	public DateTime? ClosedAt { get; set; }
}