namespace PaymentProviders.Api.SumUp;

using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

/// <summary>Result of checking the signature of an incoming event.</summary>
public enum SumUpSignatureResult
{
	/// <summary>The signature matches and the timestamp is within the tolerance.</summary>
	Valid,

	/// <summary>The header is missing or not in the form <c>t=&lt;timestamp&gt;,v1=&lt;hex&gt;</c>.</summary>
	Malformed,

	/// <summary>The signature does not match the body and secret.</summary>
	Mismatch,

	/// <summary>The signature matches, but the timestamp is more than five minutes from now.</summary>
	Expired
}

/// <summary>
/// Verifies the <c>X-SumUp-Webhook-Signature</c> header of an event delivery. The signature is an HMAC-SHA256
/// over <c>v1:&lt;timestamp&gt;:</c> followed by the raw request body, keyed with the endpoint's signing secret.
/// </summary>
public static class SumUpEventSignature
{
	/// <summary>Name of the HTTP header that carries the signature.</summary>
	public const string HeaderName = "X-SumUp-Webhook-Signature";

	/// <summary>Allowed difference between the signed timestamp and the current time, in seconds.</summary>
	public const int ToleranceSeconds = 300;

	/// <summary>Checks a delivery.</summary>
	/// <param name="body">The unmodified request body bytes. Do not parse and re-serialize it first.</param>
	/// <param name="signatureHeader">The complete header value.</param>
	/// <param name="secret">The endpoint's signing secret (not an API token).</param>
	public static SumUpSignatureResult Verify(byte[] body, string? signatureHeader, string secret)
		=> Verify(body, signatureHeader, secret, DateTimeOffset.UtcNow);

	/// <summary>Checks a delivery against the given current time.</summary>
	public static SumUpSignatureResult Verify(byte[] body, string? signatureHeader, string secret, DateTimeOffset now)
	{
		if (body == null) throw new ArgumentNullException(nameof(body));
		if (string.IsNullOrWhiteSpace(secret)) throw new ArgumentException("The signing secret is required.", nameof(secret));

		var parts = signatureHeader?.Trim().Split(',');
		if (parts == null || parts.Length != 2 || !parts[0].StartsWith("t=", StringComparison.Ordinal)
			|| !parts[1].StartsWith("v1=", StringComparison.Ordinal))
			return SumUpSignatureResult.Malformed;

		var timestampText = parts[0].Substring(2);
		if (timestampText.Length == 0 || !long.TryParse(timestampText, NumberStyles.None, CultureInfo.InvariantCulture, out var timestamp))
			return SumUpSignatureResult.Malformed;

		var provided = ParseHex(parts[1].Substring(3));
		if (provided == null || provided.Length != 32)
			return SumUpSignatureResult.Malformed;

		var prefix = Encoding.UTF8.GetBytes("v1:" + timestampText + ":");
		var payload = new byte[prefix.Length + body.Length];
		Buffer.BlockCopy(prefix, 0, payload, 0, prefix.Length);
		Buffer.BlockCopy(body, 0, payload, prefix.Length, body.Length);

		byte[] expected;
		using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
			expected = hmac.ComputeHash(payload);

		if (!FixedTimeEquals(expected, provided))
			return SumUpSignatureResult.Mismatch;

		var delta = now.ToUnixTimeSeconds() - timestamp;
		return delta < -ToleranceSeconds || delta > ToleranceSeconds ? SumUpSignatureResult.Expired : SumUpSignatureResult.Valid;
	}

	private static byte[]? ParseHex(string hex)
	{
		if (hex.Length % 2 != 0) return null;
		var bytes = new byte[hex.Length / 2];
		for (var i = 0; i < bytes.Length; i++)
		{
			var hi = HexValue(hex[2 * i]);
			var lo = HexValue(hex[2 * i + 1]);
			if (hi < 0 || lo < 0) return null;
			bytes[i] = (byte)(hi << 4 | lo);
		}
		return bytes;
	}

	private static int HexValue(char c)
		=> c >= '0' && c <= '9' ? c - '0' : c >= 'a' && c <= 'f' ? c - 'a' + 10 : c >= 'A' && c <= 'F' ? c - 'A' + 10 : -1;

	private static bool FixedTimeEquals(byte[] a, byte[] b)
	{
		if (a.Length != b.Length) return false;
		var diff = 0;
		for (var i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
		return diff == 0;
	}
}