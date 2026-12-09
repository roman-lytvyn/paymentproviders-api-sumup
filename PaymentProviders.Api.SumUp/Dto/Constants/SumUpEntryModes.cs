namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Entry modes of transactions as reported in transaction details.</summary>
public static class SumUpEntryModes
{
	/// <summary><c>none</c>.</summary>
	public const string None = "none";
	/// <summary><c>magstripe</c>.</summary>
	public const string Magstripe = "magstripe";
	/// <summary><c>chip</c>.</summary>
	public const string Chip = "chip";
	/// <summary><c>manual entry</c>.</summary>
	public const string ManualEntry = "manual entry";
	/// <summary><c>customer entry</c>.</summary>
	public const string CustomerEntry = "customer entry";
	/// <summary><c>magstripe fallback</c>.</summary>
	public const string MagstripeFallback = "magstripe fallback";
	/// <summary><c>contactless</c>.</summary>
	public const string Contactless = "contactless";
	/// <summary><c>moto</c>.</summary>
	public const string Moto = "moto";
	/// <summary><c>contactless magstripe</c>.</summary>
	public const string ContactlessMagstripe = "contactless magstripe";
	/// <summary><c>boleto</c>.</summary>
	public const string Boleto = "boleto";
	/// <summary><c>direct debit</c>.</summary>
	public const string DirectDebit = "direct debit";
	/// <summary><c>sofort</c>.</summary>
	public const string Sofort = "sofort";
	/// <summary><c>ideal</c>.</summary>
	public const string Ideal = "ideal";
	/// <summary><c>bancontact</c>.</summary>
	public const string Bancontact = "bancontact";
	/// <summary><c>eps</c>.</summary>
	public const string Eps = "eps";
	/// <summary><c>mybank</c>.</summary>
	public const string Mybank = "mybank";
	/// <summary><c>satispay</c>.</summary>
	public const string Satispay = "satispay";
	/// <summary><c>blik</c>.</summary>
	public const string Blik = "blik";
	/// <summary><c>p24</c>.</summary>
	public const string P24 = "p24";
	/// <summary><c>giropay</c>.</summary>
	public const string Giropay = "giropay";
	/// <summary><c>pix</c>.</summary>
	public const string Pix = "pix";
	/// <summary><c>qr code pix</c>.</summary>
	public const string QrCodePix = "qr code pix";
	/// <summary><c>apple pay</c>.</summary>
	public const string ApplePay = "apple pay";
	/// <summary><c>google pay</c>.</summary>
	public const string GooglePay = "google pay";
	/// <summary><c>sumup gift card</c>.</summary>
	public const string SumupGiftCard = "sumup gift card";
	/// <summary><c>paypal</c>.</summary>
	public const string Paypal = "paypal";
	/// <summary><c>twint</c>.</summary>
	public const string Twint = "twint";
	/// <summary><c>iris</c>.</summary>
	public const string Iris = "iris";
	/// <summary><c>sumup pay</c>.</summary>
	public const string SumupPay = "sumup pay";
	/// <summary><c>na</c>.</summary>
	public const string NotApplicable = "na";
}
