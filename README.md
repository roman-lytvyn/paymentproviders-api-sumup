# SumUp API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fsumup?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/sumup/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fsumup?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/sumup/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fsumup%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/sumup/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.SumUp)](https://www.nuget.org/packages/PaymentProviders.Api.SumUp)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.SumUp)](https://www.nuget.org/packages/PaymentProviders.Api.SumUp)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/sumup/-/blob/main/LICENSE)

A typed client for the [SumUp API](https://developer.sumup.com/api): online checkouts, customers and saved cards,
transactions and refunds, payouts, card readers, team members and webhooks.

- **Grouped by resource.** `client.Checkouts`, `client.Transactions`, `client.Readers`, each behind its own interface.
- **No exceptions for API errors.** Every call returns a response that holds either the result or SumUp's errors.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.SumUp
```

## Quick start

Create a key on the [SumUp API keys](https://developer.sumup.com/protected/api-keys) page, then create a checkout:

```csharp
using PaymentProviders.Api.SumUp;
using PaymentProviders.Api.SumUp.Dto;

var sumUp = SumUpApiClient.Create(apiKey);

var checkout = await sumUp.Checkouts.CreateAsync(new Checkout
{
    Amount = 12.50,
    Currency = SumUpCurrencies.Eur,
    MerchantCode = merchantCode,
    CheckoutReference = Guid.NewGuid().ToString(),
    Description = "Order #42"
});

if (checkout.IsSuccessStatusCode)
    Console.WriteLine($"Checkout {checkout.Content!.Id} is {checkout.Content.Status}");
```

Fixed values such as currencies, countries, statuses and payment types are available as constants
(`SumUpCurrencies`, `SumUpCountries`, `SumUpCheckoutStatuses`, `SumUpEventTypes`, ...), so you do not have to type them by hand.

## Common tasks

### Let SumUp host the payment page

```csharp
var checkout = await sumUp.Checkouts.CreateAsync(new Checkout
{
    Amount = 12.50,
    Currency = SumUpCurrencies.Eur,
    MerchantCode = merchantCode,
    CheckoutReference = Guid.NewGuid().ToString(),
    HostedCheckout = new HostedCheckout { Enabled = true }
});

if (checkout.IsSuccessStatusCode)
    Console.WriteLine($"Send the customer to {checkout.Content!.HostedCheckoutUrl}");
```

### Check whether a checkout is paid

```csharp
var checkout = await sumUp.Checkouts.GetAsync(checkoutId);

if (checkout.Content?.Status == SumUpCheckoutStatuses.Paid)
    Console.WriteLine($"Paid, transaction {checkout.Content.TransactionCode}");
```

### List the latest transactions

```csharp
var history = await sumUp.Transactions.ListAsync(merchantCode, HistoryOrder.Descending, limit: 10);

foreach (var transaction in history.Content?.Items ?? [])
    Console.WriteLine($"{transaction.TransactionCode}: {transaction.Amount} {transaction.Currency}, {transaction.Status}");
```

### Refund a payment

```csharp
// The full amount
await sumUp.Transactions.RefundAsync(merchantCode, transactionId);

// A part of it, in minor units: 500 is EUR 5.00
await sumUp.Transactions.RefundAsync(merchantCode, transactionId, new RefundRequest { Amount = 500 });
```

## Handling responses

Calls return `SumUpApiResponse<T>`, or `SumUpApiResponse` when SumUp sends no body back.

| Member | Meaning |
|---|---|
| `IsSuccessStatusCode` | `true` when SumUp accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Content` | the result, `null` when the call failed |
| `Errors` | what SumUp reported, `null` when the call succeeded |

```csharp
var response = await sumUp.Checkouts.GetAsync(checkoutId);

if (!response.IsSuccessStatusCode)
{
    foreach (var error in response.Errors ?? [])
        Console.WriteLine($"{response.StatusCode}: {error.ErrorCode} {error.Message}");
}
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var checkout = await sumUp.Checkouts.GetAsync(checkoutId, timeout.Token);
```

The request timeout is a setting. The third argument of the constructor takes your own
`HttpMessageHandler`, for example for a proxy:

```csharp
var sumUp = new SumUpApiClient(new SumUpApiSettings
{
    ApiToken = apiKey,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Resources

Depend on, or mock, only the part you use: `sumUp.Checkouts` is an `ICheckoutsService`, and so on.

| Property | What it covers |
|---|---|
| `Checkouts` | online payments, payment methods, Apple Pay session |
| `Customers` | customers and their saved payment instruments |
| `Transactions` | transactions, history and refunds |
| `Payouts`, `Receipts`, `Sales` | payouts, receipts and sales |
| `Readers` | card readers and payments on them |
| `Merchants`, `Memberships` | merchants, their persons, memberships of the user |
| `Members`, `Roles` | who works with a merchant and what they may do |
| `Account`, `SubAccounts` | the current user and its sub-accounts |
| `Authorization` | OAuth authorization code and access tokens |
| `ApiKeys`, `Collections`, `Files` | obsolete: no longer in the SumUp API description |

Operations that SumUp has replaced are marked `[Obsolete]` and name their successor.

## Sign in with SumUp

To act for other SumUp users, register an application and use OAuth. Send the user's browser to this address:

```csharp
var url = sumUp.Authorization.BuildAuthorizationUrl(clientId, redirectUri, "payments transactions.history", state);
```

SumUp redirects back with a `code`. Check that `state` is the one you sent, then exchange the code for a token and
create a client that acts for that user:

```csharp
var token = await sumUp.Authorization.CreateTokenAsync(clientId, clientSecret, "authorization_code",
    code: code, redirectUri: redirectUri);

if (token.IsSuccessStatusCode)
{
    var forUser = SumUpApiClient.Create(token.Content!.AccessToken!);
}
```

## Webhooks

An event carries only the id and URL of a resource. Verify the signature on the **raw** request body, then read the
current state through the client:

```csharp
app.MapPost("/sumup/events", async (HttpRequest request) =>
{
    using var buffer = new MemoryStream();
    await request.Body.CopyToAsync(buffer);
    var body = buffer.ToArray();

    var signature = request.Headers[SumUpEventSignature.HeaderName];
    if (SumUpEventSignature.Verify(body, signature, signingSecret) != SumUpSignatureResult.Valid)
        return Results.BadRequest();

    var sumUpEvent = JsonConvert.DeserializeObject<SumUpEvent>(Encoding.UTF8.GetString(body));
    if (sumUpEvent?.Type == SumUpEventTypes.CheckoutPaid)
    {
        var checkout = await sumUp.Checkouts.GetAsync(sumUpEvent.Object!.Id!);
        // fulfil the order when checkout.Content?.Status is SumUpCheckoutStatuses.Paid
    }

    return Results.Ok();
});
```

The classic notification sent to a checkout's `return_url` is not signed. It is modelled by
`ClassicCheckoutNotification`; always read the checkout to confirm its status.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var sumUp = new SumUpApiClient(new SumUpApiSettings { ApiToken = apiKey }, new ConsoleApiLogger());
```

> **Careful:** `item.Request.Headers` contains your API key and the bodies may contain card data. Do not write them to
> logs as they are.

## Running the tests

Unit tests need no SumUp account:

```shell
dotnet test PaymentProviders.Api.SumUp.UnitTests
```

Integration tests call a SumUp sandbox. They move money and create and delete data, so they are skipped unless the
sandbox is configured:

| Variable | Meaning |
|---|---|
| `SUMUP_API_KEY` | API key of a sandbox merchant (or put it into `key.txt` next to the test binaries) |
| `SUMUP_MERCHANT_CODE` | merchant code of that merchant |
| `SUMUP_SANDBOX` | `true`, to confirm the key belongs to a sandbox |
| `SUMUP_READER_PAIRING_CODE` | optional, pairing code of a sandbox card reader |

```shell
dotnet test PaymentProviders.Api.SumUp.IntegrationTests
```

## License

[MIT](https://git.lytvyn.org/payments/api/sumup/-/blob/main/LICENSE)
