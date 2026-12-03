# .Net Client for SumUp payment provider

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fsumup?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/sumup/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fsumup?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/sumup/-/pipelines)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.SumUp)](https://www.nuget.org/packages/PaymentProviders.Api.SumUp)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.SumUp)](https://www.nuget.org/packages/PaymentProviders.Api.SumUp)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/sumup/-/blob/main/LICENSE)

## How to use it

 - [ ] First of all we need a token to work with SumUp Web Api. This token we can get on [SumUp API keys](https://developer.sumup.com/protected/api-keys) page
 - [ ] And that's all. If you have a token, you just need insert code as follows and use SumUp client for all your needs:


```csharp

    using PaymentProviders.Api.SumUp;
	
    [Test]
    public async Task When_getting_transaction_by_transaction_code_Then_return_ok_response_with_transaction_data()
    {
	var api = SumUpApiClient.Create(ApiKey);
	
	var transaction = await api.Transactions.GetAsync("MERCHANT_CODE", transactionCode: "TDZQ9KGV96");
	
	Assert.That(transaction.IsSuccessStatusCode, Is.True);
	Assert.That(transaction.Content, Is.Not.Null);
    }

```

## Resources

Every group of operations is a property of the client, with its own interface and service
(`client.Checkouts` is an `ICheckoutsService`), so you can depend on or mock only the part you use.

| Property | Operations |
|---|---|
| `Authorization` | authorization code, access and merchant tokens |
| `Account`, `SubAccounts` | the current user (`/me`) and its sub-accounts |
| `Merchants`, `Memberships` | merchant, merchant persons, memberships of the user |
| `Members`, `Roles` | who works with a merchant and what they may do |
| `Checkouts` | online payments, payment methods, Apple Pay session |
| `Customers` | customers and their saved payment instruments |
| `Transactions` | transactions, history and refunds |
| `Payouts`, `Receipts`, `Sales` | payouts, receipts and sales |
| `Readers` | card readers and payments on them |
| `ApiKeys`, `Collections`, `Files` | no longer part of the SumUp API description |

Operations that SumUp has replaced are marked obsolete and name their successor.

## How to handle api response

Each client's method return folowing structure:
 ```csharp
public class SumUpApiResponse
{
    /// <summary>
    /// If IsSuccessStatusCode = true return deserialized object by SumUp request, otherwise return null 
    /// </summary>
    public TContent? Content { get; internal set; }
    /// <summary>
    /// Sometimes SumUp api server return an array of errors instead of 1 error 
    /// </summary>
    public SumUpApiError[]? Errors { get; internal set; }
    /// <summary>
    /// Http status code 
    /// </summary>
    public HttpStatusCode? StatusCode { get; internal set; }
    /// <summary>
    /// True if StatusCode = HttpStatusCode.OK
    /// </summary>
    public bool IsSuccessStatusCode  { get; internal set; }
}
 ```
 So you just need to look into Content, and if it's null than it was an error and you can get it from *Errors*.

## How to receive SumUp events

SumUp notifies your server with a POST request. The event carries only the id and URL of the resource, so fetch the current state through the client.
Check the signature on the raw request body first (the secret is the signing secret of your event endpoint):

```csharp
using PaymentProviders.Api.SumUp;
using PaymentProviders.Api.SumUp.Dto;

var result = SumUpEventSignature.Verify(rawBody, request.Headers[SumUpEventSignature.HeaderName], signingSecret);
if (result != SumUpSignatureResult.Valid)
    return Results.BadRequest();

var sumUpEvent = JsonConvert.DeserializeObject<SumUpEvent>(Encoding.UTF8.GetString(rawBody));
if (sumUpEvent?.Type == SumUpEventTypes.CheckoutPaid)
{
    // sumUpEvent.Object.Id is the checkout id; retrieve the checkout to read its status.
}
```

The classic notification sent to a checkout's `return_url` has no signature and is modelled by `ClassicCheckoutNotification`; always retrieve the checkout to verify its status.
## How to log api calls

 - [ ] Implement your own logger based on [IApiLogger](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
 - [ ] Create SumUp api client using your api token and logger created previously

```csharp
using PaymentProviders.Api.Core;

class MyCustomLogger : IApiLogger
{

}

var apiSettings = new SumUpApiSettings{ApiToken = "your api token"};
var myCustomLogger = new MyCustomLogger();
 
var sumUpApi = new SumUpApiClient(apiSettings, myCustomLogger);
```
 

## Running the tests

The unit tests need no SumUp account and run in the pipeline on every push:

```
dotnet test PaymentProviders.Api.SumUp.UnitTests
```

The integration tests call the SumUp sandbox. The pipeline runs them on every merge into `main`, and the coverage
badge counts both kinds of tests. They move money and create and delete data, so they are skipped unless all three
sandbox settings are present:

| Variable | Meaning |
|---|---|
| `SUMUP_API_KEY` | API key of a SumUp sandbox merchant (or put it into `key.txt` next to the test binaries) |
| `SUMUP_MERCHANT_CODE` | merchant code of that sandbox merchant |
| `SUMUP_SANDBOX` | set to `true` to confirm the key is a sandbox key |
| `SUMUP_READER_PAIRING_CODE` | optional pairing code of a sandbox card reader, for the reader pairing test |

```
dotnet test PaymentProviders.Api.SumUp.IntegrationTests
```
