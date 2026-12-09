using System.Reflection;
using PaymentProviders.Api.SumUp.Dto;

namespace PaymentProviders.Api.SumUp.IntegrationTests;

/// <summary>
/// The event types of <see cref="SumUpEventTypes"/> no test can have delivered by the sandbox, each with the reason.
/// The classic checkout notification is delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	private const string NeedsSubscription = "SumUp sends events only to an endpoint registered in the Dashboard, which the API does not offer.";

	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		[SumUpEventTypes.CheckoutCreated] = NeedsSubscription,
		[SumUpEventTypes.CheckoutFailed] = NeedsSubscription,
		[SumUpEventTypes.CheckoutExpired] = NeedsSubscription,
		[SumUpEventTypes.CheckoutUpdated] = NeedsSubscription,
		[SumUpEventTypes.CheckoutPaid] = NeedsSubscription,
		[SumUpEventTypes.SaleCompleted] = NeedsSubscription,
		[SumUpEventTypes.SaleUpdated] = NeedsSubscription,
		[SumUpEventTypes.MemberCreated] = NeedsSubscription,
		[SumUpEventTypes.MemberUpdated] = NeedsSubscription,
		[SumUpEventTypes.MemberDeleted] = NeedsSubscription,
		[SumUpEventTypes.ReaderCreated] = NeedsSubscription,
		[SumUpEventTypes.ReaderDeleted] = NeedsSubscription,
		[SumUpEventTypes.RoleCreated] = NeedsSubscription,
		[SumUpEventTypes.RoleUpdated] = NeedsSubscription,
		[SumUpEventTypes.RoleDeleted] = NeedsSubscription,
	};

	/// <summary>Every event type constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryEventTypes() =>
		typeof(SumUpEventTypes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
