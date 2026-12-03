#pragma warning disable CS0618 // The deprecated operations are still part of the client and are tested too.
namespace PaymentProviders.Api.SumUp.Tests;

using System.Text;
using PaymentProviders.Api.SumUp.Dto;

/// <summary>Integration tests for API key, collection, file and member operations; they call the SumUp sandbox.</summary>
public class MerchantAdminTests : TestsBase
{
	[Test]
	public async Task ListApiKeys_ReturnsTheKeys()
	{
		var result = await Api.ListApiKeysAsync(MerchantCode, 0, 10);
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.Forbidden, "The API key has no access to API key management.");
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ApiKey_CanBeCreatedReadUpdatedAndRevoked()
	{
		RequireSandbox();
		var created = await Api.CreateApiKeysAsync(MerchantCode, new ApiKeyToCreate { Name = $"sandbox-{Guid.NewGuid():N}"[..20], Scopes = ["payments"] });
		SkipIfAccountDoesNotAllow(created, System.Net.HttpStatusCode.Forbidden, "The API key has no access to API key management.");
		Assert.That(created.IsSuccessStatusCode, Is.True, string.Join(";", created.Errors?.Select(e => e.Message) ?? []));
		var id = created.Content!.Id;

		try
		{
			var read = await Api.RetrieveApiKeysAsync(MerchantCode, id);
			Assert.That(read.IsSuccessStatusCode, Is.True);
			Assert.That(read.Content?.Id, Is.EqualTo(id));

			var updated = await Api.UpdateApiKeysAsync(MerchantCode, id, new ApiKey { Name = "sandbox-renamed", Scopes = ["payments"] });
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var revoked = await Api.RevokeApiKeysAsync(MerchantCode, id);
			Assert.That(revoked.IsSuccessStatusCode, Is.True);
		}
	}

	[Test]
	public async Task ListCollections_ReturnsAnAnswerFromTheApi()
	{
		var result = await Api.ListCollectionsAsync(MerchantCode);
		Assert.That((int)result.StatusCode, Is.LessThan(500));
	}

	[Test]
	public async Task UpdateCollection_ReturnsAnAnswerFromTheApi()
	{
		RequireSandbox();
		var result = await Api.UpdateCollectionAsync(MerchantCode, "does-not-exist", new Collection { Status = "active" });
		Assert.That((int)result.StatusCode, Is.LessThan(500));
	}

	[Test]
	public async Task UploadFile_ReturnsAnAnswerFromTheApi()
	{
		RequireSandbox();
		using var file = new MemoryStream(Encoding.UTF8.GetBytes("sandbox file"));
		var result = await Api.UploadFileAsync(MerchantCode, file, "sandbox.txt", "text/plain");
		Assert.That((int)result.StatusCode, Is.LessThan(500));
	}

	[Test]
	public async Task ListMembers_ReturnsTheMembers()
	{
		var result = await Api.ListMembersAsync(MerchantCode, 0, 10, null, null, null);
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task GetMerchantMember_ReturnsAListedMember()
	{
		var members = await Api.ListMembersAsync(MerchantCode, 0, 10, null, null, null);
		Assert.That(members.IsSuccessStatusCode, Is.True);
		var id = members.Content?.Items?.FirstOrDefault()?.Id;
		if (id == null)
			Assert.Ignore("The sandbox merchant has no members.");

		var member = await Api.GetMerchantMemberAsync(MerchantCode, id);
		Assert.That(member.IsSuccessStatusCode, Is.True);
		Assert.That(member.Content?.Id, Is.EqualTo(id));
	}

	[Test]
	public async Task Member_CanBeAddedUpdatedAndDeleted()
	{
		RequireSandbox();
		var email = $"sandbox-member-{Guid.NewGuid():N}@example.com";
		var added = await Api.AddMemberToMerchantAsync(MerchantCode, new MemberToCreate { Email = email, Roles = ["role_employee"] });
		SkipIfAccountDoesNotAllow(added, System.Net.HttpStatusCode.Forbidden, "The account may not add members.");
		Assert.That(added.IsSuccessStatusCode, Is.True, string.Join(";", added.Errors?.Select(e => e.Message) ?? []));
		var id = added.Content!.Id;

		try
		{
			var updated = await Api.UpdateMerchantMemberAsync(MerchantCode, id, new MemberToUpdate { Roles = ["role_manager"] });
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var deleted = await Api.DeleteMerchantMemberAsync(MerchantCode, id);
			Assert.That(deleted.IsSuccessStatusCode, Is.True);
		}
	}
}
