namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Kinds of resource an event refers to.</summary>
public static class SumUpEventObjectTypes
{
	/// <summary><c>checkout</c>.</summary>
	public const string Checkout = "checkout";
	/// <summary><c>sale</c>.</summary>
	public const string Sale = "sale";
	/// <summary><c>member</c>.</summary>
	public const string Member = "member";
	/// <summary><c>reader</c>.</summary>
	public const string Reader = "reader";
	/// <summary><c>role</c>.</summary>
	public const string Role = "role";
}
