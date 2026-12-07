namespace PaymentProviders.Api.SumUp.IntegrationTests;

/// <summary>Endpoints no test can call successfully in the sandbox as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		["POST /v0.1/me/refund/{transactionId}"] = "The sandbox declines the test cards, so there is no payment to refund.",
		["POST /v1.0/merchants/{merchantCode}/payments/{transactionId}/refunds"] = "The sandbox declines the test cards, so there is no payment to refund.",
		["POST /token"] = "Takes the client credentials of a registered OAuth application.",
		["POST /v0.1/customers/{customerId}/payment-instruments"] = "SumUp does not let this account save a card directly; cards are saved by a checkout.",
		["POST /v0.1/me/accounts"] = "The merchant has to verify a phone number before members can be added.",
		["PUT /v0.1/me/accounts/{operatorCode}"] = "The merchant has to verify a phone number before members can be added.",
		["DELETE /v0.1/me/accounts/{operatorCode}"] = "The merchant has to verify a phone number before members can be added.",
		["POST /v0.1/merchants/{merchantCode}/members"] = "The merchant has to verify a phone number before members can be added.",
		["PUT /v0.1/merchants/{merchantCode}/members/{id}"] = "The merchant has to verify a phone number before members can be added.",
		["DELETE /v0.1/merchants/{merchantCode}/members/{id}"] = "The merchant has to verify a phone number before members can be added.",
		["GET /v0.1/me/merchant-profile/settings"] = "The account has no such legacy data.",
		["GET /v0.1/me/personal-profile"] = "The account has no such legacy data.",
		["GET /v0.1/merchants/{merchantCode}/api-keys"] = "The API key lacks the api_keys scope.",
		["POST /v0.1/merchants/{merchantCode}/api-keys"] = "The API key lacks the api_keys scope.",
		["GET /v0.1/merchants/{merchantCode}/api-keys/{keyId}"] = "The API key lacks the api_keys scope.",
		["PUT /v0.1/merchants/{merchantCode}/api-keys/{keyId}"] = "The API key lacks the api_keys scope.",
		["DELETE /v0.1/merchants/{merchantCode}/api-keys/{keyId}"] = "The API key lacks the api_keys scope.",
		["GET /v0.1/merchants/{merchantCode}/collections"] = "The API key lacks the classic scope.",
		["PATCH /v0.1/merchants/{merchantCode}/collections/{id}"] = "The API key lacks the classic scope.",
		["POST /v0.1/merchants/{merchantCode}/files"] = "The API key lacks the classic scope.",
		["POST /v0.1/merchants/{merchantCode}/readers"] = "Takes a card reader paired with the merchant.",
		["GET /v0.1/merchants/{merchantCode}/readers/{id}"] = "Takes a card reader paired with the merchant.",
		["PATCH /v0.1/merchants/{merchantCode}/readers/{id}"] = "Takes a card reader paired with the merchant.",
		["DELETE /v0.1/merchants/{merchantCode}/readers/{id}"] = "Takes a card reader paired with the merchant.",
		["POST /v0.1/merchants/{merchantCode}/readers/{id}/checkout"] = "Takes a card reader paired with the merchant.",
		["GET /v0.1/merchants/{merchantCode}/readers/{id}/checkout/{checkoutId}"] = "Takes a card reader paired with the merchant.",
		["GET /v0.1/merchants/{merchantCode}/readers/{id}/settings"] = "Takes a card reader paired with the merchant.",
		["PATCH /v0.1/merchants/{merchantCode}/readers/{id}/settings"] = "Takes a card reader paired with the merchant.",
		["GET /v0.1/merchants/{merchantCode}/readers/{id}/status"] = "Takes a card reader paired with the merchant.",
		["POST /v0.1/merchants/{merchantCode}/readers/{id}/terminate"] = "Takes a card reader paired with the merchant.",
		["POST /v0/merchants/{merchantCode}/readers/{id}/go-checkout"] = "Takes a card reader paired with the merchant.",
		["PUT /v0.2/checkouts/{id}/apple-pay-session"] = "Takes a domain registered for Apple Pay.",
	};
}
