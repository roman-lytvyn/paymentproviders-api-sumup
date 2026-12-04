#pragma warning disable CS0618 // The deprecated operations are still part of the client and are tested too.
namespace PaymentProviders.Api.SumUp.IntegrationTests;

using System.Text;
using PaymentProviders.Api.SumUp.Dto;

/// <summary>Integration tests for API key, collection, file and member operations; they call the SumUp sandbox.</summary>
public class MerchantAdminTests : TestsBase
{
	[Test]
	public async Task ListApiKeys_ReturnsTheKeys()
	{
		var result = await Api.ApiKeys.ListAsync(MerchantCode, 0, 10);
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.Forbidden, "The API key has no access to API key management.");
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ApiKey_CanBeCreatedReadUpdatedAndRevoked()
	{
		var created = await Api.ApiKeys.CreateAsync(MerchantCode, new ApiKeyToCreate { Name = $"sandbox-{Guid.NewGuid():N}"[..20], Scopes = ["payments"] });
		SkipIfAccountDoesNotAllow(created, System.Net.HttpStatusCode.Forbidden, "The API key has no access to API key management.");
		Assert.That(created.IsSuccessStatusCode, Is.True, string.Join(";", created.Errors?.Select(e => e.Message) ?? []));
		var id = created.Content!.Id;

		try
		{
			var read = await Api.ApiKeys.GetAsync(MerchantCode, id);
			Assert.That(read.IsSuccessStatusCode, Is.True);
			Assert.That(read.Content?.Id, Is.EqualTo(id));

			var updated = await Api.ApiKeys.UpdateAsync(MerchantCode, id, new ApiKey { Name = "sandbox-renamed", Scopes = ["payments"] });
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var revoked = await Api.ApiKeys.RevokeAsync(MerchantCode, id);
			Assert.That(revoked.IsSuccessStatusCode, Is.True);
		}
	}

	[Test]
	public async Task ListCollections_ReturnsTheCollections()
	{
		var result = await Api.Collections.ListAsync(MerchantCode);
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.Forbidden, "The API key lacks the scope this operation requires.");
		Assert.That(result.IsSuccessStatusCode, Is.True, Describe(result));
	}

	[Test]
	public async Task UpdateCollection_ForAMissingCollection_ReturnsNotFound()
	{
		var result = await Api.Collections.UpdateAsync(MerchantCode, "does-not-exist", new Collection { Status = "active" });
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.Forbidden, "The API key lacks the scope this operation requires.");
		Assert.That(result.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.NotFound), Describe(result));
	}

	[Test]
	public async Task UploadFile_AcceptsTheFile()
	{
		using var file = new MemoryStream(Encoding.UTF8.GetBytes("sandbox file"));
		var result = await Api.Files.UploadAsync(MerchantCode, file, "sandbox.txt", "text/plain");
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.Forbidden, "The API key lacks the scope this operation requires.");
		Assert.That(result.IsSuccessStatusCode, Is.True, Describe(result));
	}

	[Test]
	public async Task ListMembers_ReturnsTheMembers()
	{
		var result = await Api.Members.ListAsync(MerchantCode, 0, 10, null, null, null);
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task GetMerchantMember_ReturnsAListedMember()
	{
		var members = await Api.Members.ListAsync(MerchantCode, 0, 10, null, null, null);
		Assert.That(members.IsSuccessStatusCode, Is.True);
		var id = members.Content?.Items?.FirstOrDefault()?.Id;
		if (id == null)
			Assert.Ignore("The sandbox merchant has no members.");

		var member = await Api.Members.GetAsync(MerchantCode, id);
		Assert.That(member.IsSuccessStatusCode, Is.True);
		Assert.That(member.Content?.Id, Is.EqualTo(id));
	}

	[Test]
	public async Task Member_CanBeAddedUpdatedAndDeleted()
	{
		var email = $"sandbox-member-{Guid.NewGuid():N}@example.com";
		var added = await Api.Members.AddAsync(MerchantCode, new MemberToCreate { Email = email, Roles = ["role_employee"] });
		SkipIfAccountDoesNotAllow(added, System.Net.HttpStatusCode.Forbidden, "The account may not add members.");
		Assert.That(added.IsSuccessStatusCode, Is.True, string.Join(";", added.Errors?.Select(e => e.Message) ?? []));
		var id = added.Content!.Id;

		try
		{
			var updated = await Api.Members.UpdateAsync(MerchantCode, id!, new MemberToUpdate { Roles = ["role_manager"] });
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var deleted = await Api.Members.DeleteAsync(MerchantCode, id!);
			Assert.That(deleted.IsSuccessStatusCode, Is.True);
		}
	}
}
