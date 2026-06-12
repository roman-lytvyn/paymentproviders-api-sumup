namespace RL.PaymentProviders.Api.SumUp.Dto;

using Newtonsoft.Json;

public class ReaderCheckoutData
{
	/// <summary>
	/// The client transaction ID is a unique identifier for the transaction that is generated for the client.
	/// It can be used later to fetch the transaction details via the Transactions API.
	/// Example: "123e4567-e89b-12d3-a456-426614174000"
	/// </summary>
	[JsonProperty("client_transaction_id")]
	public string? ClientTransactionId { get; set; }
}