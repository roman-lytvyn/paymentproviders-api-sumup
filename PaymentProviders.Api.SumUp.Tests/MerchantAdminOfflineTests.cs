#pragma warning disable CS0618 // The deprecated operations are still part of the client and are tested too.
namespace PaymentProviders.Api.SumUp.Tests;

using System.Text;
using PaymentProviders.Api.SumUp.Dto;

/// <summary>Offline tests: the requests the client sends for API key, collection, file and member operations.</summary>
[Category("Offline")]
public class MerchantAdminOfflineTests
{
	private static readonly HttpMethod Patch = new("PATCH");

	[Test]
	public async Task ListApiKeys_SendsThePaging()
	{
		var h = new RecordingHandler();
		await h.Client().ListApiKeysAsync("MC1", 10, 20);
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/api-keys"));
		Assert.That(h.Query, Does.Contain("offset=10"));
		Assert.That(h.Query, Does.Contain("limit=20"));
	}

	[Test]
	public async Task ApiKeys_UseTheApiKeyPaths()
	{
		var h = new RecordingHandler();
		var client = h.Client();

		await client.CreateApiKeysAsync("MC1", new ApiKeyToCreate { Name = "key", Scopes = ["payments"] });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/api-keys"));
		Assert.That(h.Body, Does.Contain("\"name\":\"key\""));

		await client.RetrieveApiKeysAsync("MC1", "k1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/api-keys/k1"));

		await client.UpdateApiKeysAsync("MC1", "k1", new ApiKey { Name = "renamed" });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Put));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/api-keys/k1"));

		await client.RevokeApiKeysAsync("MC1", "k1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/api-keys/k1"));
	}

	[Test]
	public async Task Collections_UseTheCollectionPaths()
	{
		var h = new RecordingHandler();
		var client = h.Client();

		await client.ListCollectionsAsync("MC1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/collections"));

		await client.UpdateCollectionAsync("MC1", "col1", new Collection { Status = "active" });
		Assert.That(h.Request!.Method, Is.EqualTo(Patch));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/collections/col1"));
		Assert.That(h.Body, Is.EqualTo("{\"status\":\"active\"}"));
	}

	[Test]
	public async Task UploadFile_SendsMultipartContent()
	{
		var h = new RecordingHandler();
		using var file = new MemoryStream(Encoding.UTF8.GetBytes("content"));
		await h.Client().UploadFileAsync("MC1", file, "doc.txt", "text/plain");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/files"));
		Assert.That(h.Request.Content!.Headers.ContentType!.MediaType, Is.EqualTo("multipart/form-data"));
		Assert.That(h.Body, Does.Contain("doc.txt"));
		Assert.That(h.Body, Does.Contain("content"));
	}

	[Test]
	public async Task ListMembers_SendsTheFilters()
	{
		var h = new RecordingHandler();
		await h.Client().ListMembersAsync("MC1", 0, 10, "jane.doe@example.com", "accepted", ["role-1"]);
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/members"));
		Assert.That(h.Query, Does.Contain("email=jane.doe%40example.com"));
		Assert.That(h.Query, Does.Contain("status=accepted"));
		Assert.That(h.Query, Does.Contain("limit=10"));
	}

	[Test]
	public async Task Members_UseTheMemberPaths()
	{
		var h = new RecordingHandler();
		var client = h.Client();

		await client.AddMemberToMerchantAsync("MC1", new MemberToCreate { Email = "jane.doe@example.com", Roles = ["role-1"] });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/members"));
		Assert.That(h.Body, Does.Contain("jane.doe@example.com"));

		await client.GetMerchantMemberAsync("MC1", "m1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/members/m1"));

		await client.UpdateMerchantMemberAsync("MC1", "m1", new MemberToUpdate { Roles = ["role-2"] });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Put));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/members/m1"));
		Assert.That(h.Body, Does.Contain("role-2"));

		await client.DeleteMerchantMemberAsync("MC1", "m1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/members/m1"));
	}
}
