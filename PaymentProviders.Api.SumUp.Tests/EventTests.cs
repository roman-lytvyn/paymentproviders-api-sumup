namespace PaymentProviders.Api.SumUp.Tests;

using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.SumUp.Dto;

[Category("Offline")]
public class EventTests
{
	private const string Secret = "whsec_test";
	private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

	private static string Sign(byte[] body, long timestamp, string secret = Secret)
	{
		var payload = Encoding.UTF8.GetBytes($"v1:{timestamp}:").Concat(body).ToArray();
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
		return $"t={timestamp},v1={Convert.ToHexString(hmac.ComputeHash(payload)).ToLowerInvariant()}";
	}

	private static byte[] Body(string json) => Encoding.UTF8.GetBytes(json);

	[Test]
	public void Event_ParsesIdentityOnlyPayload()
	{
		var json = "{\"id\":\"event_1\",\"type\":\"checkouts.paid\",\"created_at\":\"2026-10-15T12:00:00Z\",\"object\":{\"id\":\"c1\",\"type\":\"checkout\",\"url\":\"https://api.sumup.com/v0.1/checkouts/c1\"}}";
		var e = JsonConvert.DeserializeObject<SumUpEvent>(json)!;

		Assert.That(e.Type, Is.EqualTo(SumUpEventTypes.CheckoutPaid));
		Assert.That(e.Object!.Type, Is.EqualTo("checkout"));
		Assert.That(e.Object.Url, Is.EqualTo("https://api.sumup.com/v0.1/checkouts/c1"));
		Assert.That(e.CreatedAt.ToUniversalTime(), Is.EqualTo(new DateTime(2026, 10, 15, 12, 0, 0, DateTimeKind.Utc)));
	}

	[Test]
	public void Event_KeepsUnknownTypes()
	{
		var e = JsonConvert.DeserializeObject<SumUpEvent>("{\"id\":\"e\",\"type\":\"future.thing\",\"object\":{\"id\":\"x\",\"type\":\"gizmo\",\"url\":\"u\"}}")!;
		Assert.That(e.Type, Is.EqualTo("future.thing"));
		Assert.That(e.Object!.Type, Is.EqualTo("gizmo"));
	}

	[Test]
	public void ClassicNotification_ParsesCheckoutId()
	{
		var n = JsonConvert.DeserializeObject<ClassicCheckoutNotification>("{\"event_type\":\"CHECKOUT_STATUS_CHANGED\",\"id\":\"c1\"}")!;
		Assert.That(n.EventType, Is.EqualTo("CHECKOUT_STATUS_CHANGED"));
		Assert.That(n.Id, Is.EqualTo("c1"));
	}

	[Test]
	public void Signature_AcceptsValidDelivery()
	{
		var body = Body("{\"id\":\"e\"}");
		Assert.That(SumUpEventSignature.Verify(body, Sign(body, Now.ToUnixTimeSeconds()), Secret, Now), Is.EqualTo(SumUpSignatureResult.Valid));
	}

	[Test]
	public void Signature_RejectsChangedBodyOrWrongSecret()
	{
		var body = Body("{\"id\":\"e\"}");
		var header = Sign(body, Now.ToUnixTimeSeconds());
		Assert.That(SumUpEventSignature.Verify(Body("{\"id\":\"f\"}"), header, Secret, Now), Is.EqualTo(SumUpSignatureResult.Mismatch));
		Assert.That(SumUpEventSignature.Verify(body, header, "other", Now), Is.EqualTo(SumUpSignatureResult.Mismatch));
	}

	[Test]
	public void Signature_RejectsTimestampOutsideFiveMinutes()
	{
		var body = Body("{}");
		Assert.That(SumUpEventSignature.Verify(body, Sign(body, Now.ToUnixTimeSeconds() - 301), Secret, Now), Is.EqualTo(SumUpSignatureResult.Expired));
		Assert.That(SumUpEventSignature.Verify(body, Sign(body, Now.ToUnixTimeSeconds() + 301), Secret, Now), Is.EqualTo(SumUpSignatureResult.Expired));
		Assert.That(SumUpEventSignature.Verify(body, Sign(body, Now.ToUnixTimeSeconds() - 300), Secret, Now), Is.EqualTo(SumUpSignatureResult.Valid));
	}

	[TestCase(null)]
	[TestCase("")]
	[TestCase("garbage")]
	[TestCase("t=abc,v1=00")]
	[TestCase("t=1,v1=zz")]
	[TestCase("v1=00,t=1")]
	public void Signature_RejectsMalformedHeader(string? header)
		=> Assert.That(SumUpEventSignature.Verify(Body("{}"), header, Secret, Now), Is.EqualTo(SumUpSignatureResult.Malformed));

	[Test]
	public void Signature_RequiresSecret()
		=> Assert.Throws<ArgumentException>(() => SumUpEventSignature.Verify(Body("{}"), "t=1,v1=00", " ", Now));
}