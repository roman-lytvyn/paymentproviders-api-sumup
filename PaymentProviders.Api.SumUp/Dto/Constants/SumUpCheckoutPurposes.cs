namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Purposes of a checkout.</summary>
public static class SumUpCheckoutPurposes
{
	/// <summary><c>CHECKOUT</c>: A one-off payment.</summary>
	public const string Checkout = "CHECKOUT";
	/// <summary><c>SETUP_RECURRING_PAYMENT</c>: Saves the card for later recurring payments.</summary>
	public const string SetupRecurringPayment = "SETUP_RECURRING_PAYMENT";
}
