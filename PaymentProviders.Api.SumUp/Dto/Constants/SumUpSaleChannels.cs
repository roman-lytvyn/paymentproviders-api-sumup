namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Channels a sale can come from.</summary>
public static class SumUpSaleChannels
{
	/// <summary><c>POS</c>.</summary>
	public const string Pos = "POS";
	/// <summary><c>ONLINE_PAYMENTS</c>.</summary>
	public const string OnlinePayments = "ONLINE_PAYMENTS";
	/// <summary><c>KIOSK</c>.</summary>
	public const string Kiosk = "KIOSK";
	/// <summary><c>ONLINE_STORE</c>.</summary>
	public const string OnlineStore = "ONLINE_STORE";
	/// <summary><c>SOLO</c>.</summary>
	public const string Solo = "SOLO";
	/// <summary><c>ORDER_AND_PAY</c>.</summary>
	public const string OrderAndPay = "ORDER_AND_PAY";
	/// <summary><c>INVOICE</c>.</summary>
	public const string Invoice = "INVOICE";
	/// <summary><c>BOOKINGS</c>.</summary>
	public const string Bookings = "BOOKINGS";
	/// <summary><c>ORDER_AGGREGATOR</c>.</summary>
	public const string OrderAggregator = "ORDER_AGGREGATOR";
	/// <summary><c>SUBSCRIPTIONS</c>.</summary>
	public const string Subscriptions = "SUBSCRIPTIONS";
	/// <summary><c>UNKNOWN</c>.</summary>
	public const string Unknown = "UNKNOWN";
}
