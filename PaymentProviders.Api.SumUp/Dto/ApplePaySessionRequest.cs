namespace PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

/// <summary>
/// Request to create an Apple Pay merchant session for a checkout.
/// </summary>
public class ApplePaySessionRequest
{
	/// <summary>
	/// Hostname of the website displaying the Apple Pay payment sheet, without a URL scheme or path.
	/// Use the domain registered for Apple Pay. Example: "example.com"
	/// </summary>
	[JsonProperty("context")]
	public string Context { get; set; } = null!;

	/// <summary>
	/// Apple Pay validation URL received as <c>validationURL</c> in the browser's <c>onvalidatemerchant</c> event.
	/// </summary>
	[JsonProperty("target")]
	public string Target { get; set; } = null!;
}
