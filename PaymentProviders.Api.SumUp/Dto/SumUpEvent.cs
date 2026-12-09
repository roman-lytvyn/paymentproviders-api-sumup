namespace PaymentProviders.Api.SumUp.Dto;

using System;
using Newtonsoft.Json;

/// <summary>
/// A notification SumUp sends to an event endpoint. It identifies the affected resource but does not
/// carry its data: fetch <see cref="SumUpEventObject.Url"/> (or use the matching client method) for the current state.
/// SumUp can deliver the same event more than once and in any order, so deduplicate by <see cref="Id"/>.
/// </summary>
public class SumUpEvent
{
	/// <summary>Unique id of the event (up to 64 characters).</summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>Event type, for example <c>checkouts.paid</c>. See <see cref="SumUpEventTypes"/>. Unknown values can appear.</summary>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>UTC time the event was created.</summary>
	[JsonProperty("created_at")]
	public DateTime CreatedAt { get; set; }

	/// <summary>The resource the event is about.</summary>
	[JsonProperty("object")]
	public SumUpEventObject? Object { get; set; }
}

/// <summary>The resource an event refers to.</summary>
public class SumUpEventObject
{
	/// <summary>Id of the resource.</summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	/// <summary>Kind of the resource, for example <c>checkout</c>, <c>sale</c>, <c>member</c>, <c>reader</c> or <c>role</c>.</summary>
	/// <seealso cref="SumUpEventObjectTypes"/>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>API URL of the resource.</summary>
	[JsonProperty("url")]
	public string? Url { get; set; }
}

/// <summary>Event types of <see cref="SumUpEvent.Type"/>.</summary>
public static class SumUpEventTypes
{
	public const string CheckoutCreated = "checkouts.created";
	public const string CheckoutFailed = "checkouts.failed";
	public const string CheckoutExpired = "checkouts.expired";
	public const string CheckoutUpdated = "checkouts.updated";
	public const string CheckoutPaid = "checkouts.paid";
	public const string SaleCompleted = "sales.completed";
	public const string SaleUpdated = "sales.updated";
	public const string MemberCreated = "members.created";
	public const string MemberUpdated = "members.updated";
	public const string MemberDeleted = "members.deleted";
	public const string ReaderCreated = "readers.created";
	public const string ReaderDeleted = "readers.deleted";
	public const string RoleCreated = "roles.created";
	public const string RoleUpdated = "roles.updated";
	public const string RoleDeleted = "roles.deleted";
}

/// <summary>
/// The classic notification SumUp posts to the <c>return_url</c> of a checkout. It carries only the checkout id:
/// retrieve the checkout to learn its status.
/// </summary>
public class ClassicCheckoutNotification
{
	/// <summary>Currently always <c>CHECKOUT_STATUS_CHANGED</c>. SumUp may add types; ignore unknown ones.</summary>
	/// <seealso cref="SumUpEventTypes"/>
	[JsonProperty("event_type")]
	public string? EventType { get; set; }

	/// <summary>Id of the checkout that changed.</summary>
	[JsonProperty("id")]
	public string? Id { get; set; }
}