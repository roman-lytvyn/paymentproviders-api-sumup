namespace PaymentProviders.Api.SumUp.UnitTests;

using Dto;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>Offline tests of the request and response fields of checkouts, readers, transactions, members and customers.</summary>
public class GapTests
{
	[Test]
	public async Task HostedCheckout_IsRequestedAndItsAddressIsRead()
	{
		var h = new RecordingHandler("{\"hosted_checkout_url\":\"https://checkout.example.com/p1\"}");

		var result = await h.Client().Checkouts.CreateAsync(new Checkout
		{
			Amount = 1, Currency = "EUR", MerchantCode = "MC1", CheckoutReference = "r1",
			HostedCheckout = new HostedCheckout { Enabled = true }
		});

		Assert.That(JObject.Parse(h.Body!)["hosted_checkout"]!["enabled"]!.Value<bool>(), Is.True);
		Assert.That(result.Content!.HostedCheckoutUrl, Is.EqualTo("https://checkout.example.com/p1"));
	}

	[Test]
	public async Task ProcessCheckout_SendsWalletDataAndPayerDetails()
	{
		var h = new RecordingHandler();

		await h.Client().Checkouts.ProcessAsync("c1", new CheckoutToProcess
		{
			PaymentType = "google_pay",
			GooglePay = new GooglePayPaymentData { ApiVersion = 2 },
			ApplePay = new ApplePayPayment { Token = new ApplePayToken { TransactionIdentifier = "T1" } },
			PersonalDetails = new PersonalDetails { Birthdate = "1990-01-31", TaxId = "123" }
		});

		var body = JObject.Parse(h.Body!);
		Assert.That(body["google_pay"]!["apiVersion"]!.Value<int>(), Is.EqualTo(2));
		Assert.That(body["apple_pay"]!["token"], Is.Not.Null);
		Assert.That(body["personal_details"]!["birth_date"]!.Value<string>(), Is.EqualTo("1990-01-31"));
		Assert.That(body["personal_details"]!["tax_id"]!.Value<string>(), Is.EqualTo("123"));
		Assert.That(body["installments"], Is.Null);
	}

	[Test]
	public async Task ProcessCheckout_SendsTheWalletTokensAsTheyWereReceived()
	{
		const string applePay = "{\"token\":{\"paymentData\":{\"data\":\"d\",\"signature\":\"s\",\"header\":{\"publicKeyHash\":\"h\",\"ephemeralPublicKey\":\"k\",\"transactionId\":\"t\"},\"version\":\"EC_v1\"},\"paymentMethod\":{\"displayName\":\"MasterCard 8837\",\"network\":\"MasterCard\",\"type\":\"debit\"},\"transactionIdentifier\":\"T1\"}}";
		const string googlePay = "{\"apiVersion\":2,\"apiVersionMinor\":0,\"paymentMethodData\":{\"type\":\"CARD\",\"description\":\"Visa 1111\",\"info\":{\"cardNetwork\":\"VISA\",\"cardDetails\":\"1111\"},\"tokenizationData\":{\"type\":\"PAYMENT_GATEWAY\",\"token\":\"token-data\"}}}";
		var h = new RecordingHandler();

		await h.Client().Checkouts.ProcessAsync("c1", new CheckoutToProcess
		{
			ApplePay = JsonConvert.DeserializeObject<ApplePayPayment>(applePay),
			GooglePay = JsonConvert.DeserializeObject<GooglePayPaymentData>(googlePay)
		});

		var body = JObject.Parse(h.Body!);
		Assert.That(JToken.DeepEquals(body["apple_pay"], JObject.Parse(applePay)), Is.True, h.Body);
		Assert.That(JToken.DeepEquals(body["google_pay"], JObject.Parse(googlePay)), Is.True, h.Body);
	}

	[Test]
	public async Task ReaderCheckout_SendsTipTimeoutPaymentTypeAndFiscalData()
	{
		var h = new RecordingHandler();

		await h.Client().Readers.CreateCheckoutAsync("MC1", "r1", new ReaderCheckoutToCreate
		{
			TotalAmount = new TotalAmount { Currency = "EUR", MinorUnit = 2, Value = 100 },
			TipTimeout = 30,
			PaymentType = "card",
			Aade = new ReaderCheckoutAade { ProviderId = "p1" }
		});

		var body = JObject.Parse(h.Body!);
		Assert.That(body["tip_timeout"]!.Value<int>(), Is.EqualTo(30));
		Assert.That(body["payment_type"]!.Value<string>(), Is.EqualTo("card"));
		Assert.That(body["aade"]!["provider_id"]!.Value<string>(), Is.EqualTo("p1"));
		Assert.That(body["installments"], Is.Null);
	}

	[Test]
	public async Task Reader_ReadsMetadataAndServiceAccount()
	{
		var h = new RecordingHandler("{\"id\":\"r1\",\"metadata\":{\"till\":3},\"service_account_id\":\"s1\"}");

		var result = await h.Client().Readers.GetAsync("MC1", "r1");

		long till = result.Content!.Metadata!["till"];
		Assert.That(till, Is.EqualTo(3));
		Assert.That(result.Content.ServiceAccountId, Is.EqualTo("s1"));
	}

	[Test]
	public async Task Transaction_ReadsDeviceAndElvAccount()
	{
		var h = new RecordingHandler("{\"id\":\"t1\",\"device_info\":{\"system_name\":\"Android\"},\"elv_account\":{\"last_4_digits\":\"5674\"}}");

		var result = await h.Client().Transactions.GetAsync("MC1", "t1");

		Assert.That(result.Content!.DeviceInfo!.SystemName, Is.EqualTo("Android"));
		Assert.That(result.Content.ElvAccount!.Last4Digits, Is.EqualTo("5674"));
	}

	[Test]
	public async Task ListMembers_SendsTheUserAndScrollFilters()
	{
		var h = new RecordingHandler();

		await h.Client().Members.ListAsync("MC1", 0, 10, null, null, null, userId: "u1", scroll: true);

		Assert.That(h.Query, Does.Contain("user.id=u1"));
		Assert.That(h.Query, Does.Contain("scroll=true").IgnoreCase);
	}
}
