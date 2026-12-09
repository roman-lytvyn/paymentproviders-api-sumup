namespace PaymentProviders.Api.SumUp.Dto;

/// <summary>Known alternative payment methods of sale payments.</summary>
public static class SumUpSaleApmTypes
{
	/// <summary><c>qr_code_pix</c>.</summary>
	public const string QrCodePix = "qr_code_pix";
	/// <summary><c>sepa_dd</c>.</summary>
	public const string SepaDd = "sepa_dd";
	/// <summary><c>paypal</c>.</summary>
	public const string Paypal = "paypal";
	/// <summary><c>sumup_pay</c>.</summary>
	public const string SumupPay = "sumup_pay";
	/// <summary><c>twint</c>.</summary>
	public const string Twint = "twint";
	/// <summary><c>iris</c>.</summary>
	public const string Iris = "iris";
}
