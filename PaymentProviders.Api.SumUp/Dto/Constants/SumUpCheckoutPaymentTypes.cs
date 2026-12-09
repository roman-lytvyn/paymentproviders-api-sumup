namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Payment methods a checkout can be processed with.</summary>
public static class SumUpCheckoutPaymentTypes
{
	/// <summary><c>card</c>.</summary>
	public const string Card = "card";
	/// <summary><c>boleto</c>.</summary>
	public const string Boleto = "boleto";
	/// <summary><c>ideal</c>.</summary>
	public const string Ideal = "ideal";
	/// <summary><c>blik</c>.</summary>
	public const string Blik = "blik";
	/// <summary><c>bancontact</c>.</summary>
	public const string Bancontact = "bancontact";
	/// <summary><c>google_pay</c>.</summary>
	public const string GooglePay = "google_pay";
	/// <summary><c>apple_pay</c>.</summary>
	public const string ApplePay = "apple_pay";
}
