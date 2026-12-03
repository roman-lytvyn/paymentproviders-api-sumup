namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>A closed sale (v1.0).</summary>
public class Sale
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("user_id")]
	public string? UserId { get; set; }

	[JsonProperty("currency")]
	public SaleCurrency? Currency { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("note")]
	public string? Note { get; set; }

	[JsonProperty("items")]
	public List<SaleItem>? Items { get; set; }

	[JsonProperty("price")]
	public SaleTotals? Price { get; set; }

	/// <summary>One of NO_TAX, GROSS, NET.</summary>
	[JsonProperty("tax_mode")]
	public string? TaxMode { get; set; }

	[JsonProperty("source")]
	public SaleSource? Source { get; set; }

	[JsonProperty("payments")]
	public List<SalePayment>? Payments { get; set; }

	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	[JsonProperty("closed_at")]
	public DateTime? ClosedAt { get; set; }

	/// <summary>Currently always CLOSED.</summary>
	[JsonProperty("state")]
	public string? State { get; set; }
}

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
	[JsonProperty("net_amount")]
	public long NetAmount { get; set; }

	[JsonProperty("gross_amount")]
	public long GrossAmount { get; set; }

	[JsonProperty("cart_discounts")]
	public List<SaleDiscountLine>? CartDiscounts { get; set; }

	[JsonProperty("taxes")]
	public List<SaleTaxLine>? Taxes { get; set; }
}

public class SaleSource
{
	/// <summary>POS, ONLINE_PAYMENTS, KIOSK, ONLINE_STORE, SOLO, ...</summary>
	[JsonProperty("channel")]
	public string? Channel { get; set; }

	[JsonProperty("sub_channel")]
	public string? SubChannel { get; set; }

	[JsonProperty("external_id")]
	public string? ExternalId { get; set; }

	[JsonProperty("external_sub_channel_id")]
	public string? ExternalSubChannelId { get; set; }
}

public class SaleItem
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("quantity")]
	public double Quantity { get; set; }

	[JsonProperty("unit_of_measure")]
	public SaleUnitOfMeasure? UnitOfMeasure { get; set; }

	/// <summary>IN_HOUSE or TAKE_AWAY.</summary>
	[JsonProperty("service_type")]
	public string? ServiceType { get; set; }

	[JsonProperty("note")]
	public string? Note { get; set; }

	[JsonProperty("price")]
	public SaleItemPrice? Price { get; set; }

	[JsonProperty("categories")]
	public List<SaleCategory>? Categories { get; set; }

	[JsonProperty("modifiers")]
	public List<SaleModifier>? Modifiers { get; set; }

	[JsonProperty("references")]
	public SaleItemReferences? References { get; set; }

	[JsonProperty("features")]
	public List<SaleItemFeature>? Features { get; set; }
}

public class SaleUnitOfMeasure
{
	[JsonProperty("group_id")]
	public string? GroupId { get; set; }

	[JsonProperty("unit_id")]
	public string? UnitId { get; set; }

	[JsonProperty("unit_ratio")]
	public double? UnitRatio { get; set; }
}

/// <summary>Item pricing in minor units.</summary>
public class SaleItemPrice
{
	[JsonProperty("unit_amount")]
	public long UnitAmount { get; set; }

	[JsonProperty("total_net_amount")]
	public long TotalNetAmount { get; set; }

	[JsonProperty("total_gross_amount")]
	public long TotalGrossAmount { get; set; }

	[JsonProperty("taxes")]
	public List<SaleTaxLine>? Taxes { get; set; }

	[JsonProperty("discounts")]
	public List<SaleDiscountLine>? Discounts { get; set; }

	[JsonProperty("total_net_amount_final")]
	public long TotalNetAmountFinal { get; set; }

	[JsonProperty("total_gross_amount_final")]
	public long TotalGrossAmountFinal { get; set; }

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
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("set")]
	public SaleCategory? Set { get; set; }

	[JsonProperty("quantity")]
	public double Quantity { get; set; }

	[JsonProperty("price")]
	public SaleItemPrice? Price { get; set; }
}

public class SaleItemReferences
{
	/// <summary>SUMUP or EXTERNAL.</summary>
	[JsonProperty("catalog_source")]
	public string? CatalogSource { get; set; }

	[JsonProperty("catalog_reference")]
	public string? CatalogReference { get; set; }

	[JsonProperty("external_id")]
	public string? ExternalId { get; set; }

	[JsonProperty("sku")]
	public string? Sku { get; set; }
}

public class SaleItemFeature
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	/// <summary>TEXT, INTEGER, DECIMAL, DATE or BOOLEAN.</summary>
	[JsonProperty("value_type")]
	public string? ValueType { get; set; }

	[JsonProperty("value")]
	public string? Value { get; set; }
}

public class SaleTaxLine
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("percentage")]
	public long Percentage { get; set; }

	[JsonProperty("net_amount")]
	public long NetAmount { get; set; }

	[JsonProperty("gross_amount")]
	public long GrossAmount { get; set; }

	[JsonProperty("tax_amount")]
	public long TaxAmount { get; set; }
}

public class SaleDiscountLine
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("level")]
	public string? Level { get; set; }

	[JsonProperty("source")]
	public Dictionary<string, dynamic>? Source { get; set; }

	[JsonProperty("value")]
	public SaleDiscountValue? Value { get; set; }

	[JsonProperty("net_amount")]
	public long NetAmount { get; set; }

	[JsonProperty("gross_amount")]
	public long GrossAmount { get; set; }

	[JsonProperty("tax_amount")]
	public long TaxAmount { get; set; }
}

public class SaleDiscountValue
{
	[JsonProperty("absolute")]
	public long? Absolute { get; set; }

	[JsonProperty("percentage")]
	public double? Percentage { get; set; }
}

public class SalePayment
{
	[JsonProperty("method")]
	public string? Method { get; set; }

	[JsonProperty("reference")]
	public string? Reference { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("amount")]
	public long Amount { get; set; }

	/// <summary>FAILED, SUCCESSFUL or CANCELED.</summary>
	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("apm_type")]
	public string? ApmType { get; set; }

	[JsonProperty("card")]
	public SalePaymentCard? Card { get; set; }

	[JsonProperty("gift_card")]
	public SalePaymentGiftCard? GiftCard { get; set; }

	[JsonProperty("processed_at")]
	public DateTime? ProcessedAt { get; set; }
}

public class SalePaymentCard
{
	[JsonProperty("brand")]
	public string? Brand { get; set; }

	/// <summary>credit, debit or unknown.</summary>
	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("last_4_digits")]
	public string? Last4Digits { get; set; }
}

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
	[JsonProperty("start_date", NullValueHandling = NullValueHandling.Ignore)]
	public DateTime? StartDate { get; set; }

	[JsonProperty("end_date", NullValueHandling = NullValueHandling.Ignore)]
	public DateTime? EndDate { get; set; }

	/// <summary>Currently only CLOSED.</summary>
	[JsonProperty("sale_statuses", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? SaleStatuses { get; set; }

	/// <summary>PAID or CHARGED_BACK.</summary>
	[JsonProperty("payment_statuses", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? PaymentStatuses { get; set; }

	/// <summary>POS, ONLINE_PAYMENTS, KIOSK, ONLINE_STORE, SOLO, ORDER_AND_PAY, INVOICE, BOOKINGS, ORDER_AGGREGATOR, SUBSCRIPTIONS, UNKNOWN.</summary>
	[JsonProperty("sales_channels", NullValueHandling = NullValueHandling.Ignore)]
	public List<string>? SalesChannels { get; set; }

	[JsonProperty("pagination_token", NullValueHandling = NullValueHandling.Ignore)]
	public string? PaginationToken { get; set; }

	[JsonProperty("pagination_limit", NullValueHandling = NullValueHandling.Ignore)]
	public int? PaginationLimit { get; set; }
}

public class SaleSearchResponse
{
	[JsonProperty("items")]
	public List<SaleSearchItem>? Items { get; set; }

	[JsonProperty("pagination_token")]
	public string? PaginationToken { get; set; }
}

public class SaleSearchItem
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("user_id")]
	public string? UserId { get; set; }

	[JsonProperty("state")]
	public string? State { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("tax_mode")]
	public string? TaxMode { get; set; }

	[JsonProperty("currency")]
	public string? Currency { get; set; }

	/// <summary>Total in minor units.</summary>
	[JsonProperty("total_amount")]
	public long TotalAmount { get; set; }

	[JsonProperty("created_at")]
	public DateTime? CreatedAt { get; set; }

	[JsonProperty("closed_at")]
	public DateTime? ClosedAt { get; set; }
}