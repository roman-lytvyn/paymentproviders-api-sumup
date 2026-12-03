namespace PaymentProviders.Api.SumUp.Tests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Integration tests for account, profile, access and token operations; they call the SumUp sandbox.</summary>
public class AccountTests : TestsBase
{
	[Test]
	public async Task RetrieveAccount_ReturnsTheAccount()
	{
		var result = await Api.RetrieveAccountAsync();
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task RetrievePersonalProfile_ReturnsTheProfile()
	{
		var result = await Api.RetrievePersonalProfileAsync();
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.NotFound, "The account has no such legacy profile.");
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task RetrieveMerchantProfile_ReturnsTheProfile()
	{
		var result = await Api.RetrieveMerchantProfileAsync();
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.NotFound, "The account has no such legacy profile.");
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListSettings_ReturnsTheSettings()
	{
		var result = await Api.ListSettingsAsync();
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.NotFound, "The account has no such legacy settings.");
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task RetrieveDba_ReturnsTheBusinessName()
	{
		var result = await Api.RetrieveDbaAsync();
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListBankAccounts_ReturnsTheAccounts()
	{
		var result = await Api.ListBankAccountsAsync(null);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListSubAccounts_ReturnsTheAccounts()
	{
		var result = await Api.ListSubAccountsAsync();
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task SubAccount_CanBeCreatedUpdatedAndDeactivated()
	{
		RequireSandbox();
		var username = $"sandbox-operator-{Guid.NewGuid():N}@example.com";

		var created = await Api.CreateSubAccountAsync(username, "Sandbox-pass-1!");
		SkipIfAccountDoesNotAllow(created, System.Net.HttpStatusCode.Forbidden, "The account may not add members.");
		Assert.That(created.IsSuccessStatusCode, Is.True, string.Join(";", created.Errors?.Select(e => e.Message) ?? []));
		var operatorCode = created.Content?.Id.ToString();
		Assert.That(operatorCode, Is.Not.Null);

		try
		{
			var updated = await Api.UpdateSubAccountAsync(operatorCode!, username, "Sandbox-pass-2!");
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var deactivated = await Api.DeactivateSubAccountAsync(operatorCode!);
			Assert.That(deactivated.IsSuccessStatusCode, Is.True);
		}
	}

	[Test]
	public async Task GetMerchant_ReturnsTheMerchant()
	{
		var result = await Api.GetMerchantAsync(MerchantCode);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content?.MerchantCode, Is.EqualTo(MerchantCode));
	}

	[Test]
	public async Task ListMerchantPersons_ReturnsThePersons()
	{
		var result = await Api.ListMerchantPersonsAsync(MerchantCode);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task GetMerchantPerson_ReturnsOneOfTheListedPersons()
	{
		var persons = await Api.ListMerchantPersonsAsync(MerchantCode);
		Assert.That(persons.IsSuccessStatusCode, Is.True);
		var id = persons.Content?.Items?.FirstOrDefault()?.Id;
		if (id == null)
			Assert.Ignore("The sandbox merchant has no persons.");

		var person = await Api.GetMerchantPersonAsync(MerchantCode, id);
		Assert.That(person.IsSuccessStatusCode, Is.True);
		Assert.That(person.Content?.Id, Is.EqualTo(id));
	}

	[Test]
	public async Task ListMemberships_ReturnsTheMemberships()
	{
		var result = await Api.ListMembershipsAsync(offset: 0, limit: 10);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListRoles_ReturnsTheRoles()
	{
		var result = await Api.ListRolesAsync(MerchantCode);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task Role_CanBeCreatedReadUpdatedAndDeleted()
	{
		RequireSandbox();

		var created = await Api.CreateRoleAsync(MerchantCode, new RoleToCreate
		{
			Name = $"sandbox-role-{Guid.NewGuid():N}"[..24],
			Permissions = []
		});
		SkipIfAccountDoesNotAllow(created, System.Net.HttpStatusCode.BadRequest, "The account may not create custom roles.");
		Assert.That(created.IsSuccessStatusCode, Is.True, string.Join(";", created.Errors?.Select(e => e.Message) ?? []));
		var id = created.Content?.Id;
		Assert.That(id, Is.Not.Null);

		try
		{
			var read = await Api.GetRoleAsync(MerchantCode, id!);
			Assert.That(read.IsSuccessStatusCode, Is.True);
			Assert.That(read.Content?.Id, Is.EqualTo(id));

			var updated = await Api.UpdateRoleAsync(MerchantCode, id!, new RoleToUpdate { Description = "Updated by the sandbox tests" });
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var deleted = await Api.DeleteRoleAsync(MerchantCode, id!);
			Assert.That(deleted.IsSuccessStatusCode, Is.True);
		}
	}

	[Test]
	public async Task CreateMerchantToken_ReturnsAToken()
	{
		RequireSandbox();
		var result = await Api.CreateMerchantTokenAsync(MerchantCode, new MerchantTokenRequest { Actions = ["checkout"] });
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content?.AccessToken, Is.Not.Empty);
	}

	[Test]
	public async Task CreateToken_WithInvalidClient_ReturnsAnError()
	{
		var result = await Api.CreateTokenAsync("not-a-client", "not-a-secret", "refresh_token", refreshToken: "not-a-token");
		Assert.That(result.IsSuccessStatusCode, Is.False);
		Assert.That((int)result.StatusCode, Is.InRange(400, 499));
	}

	[Test]
	public async Task Authorize_WithInvalidClient_DoesNotReturnAServerError()
	{
		var result = await Api.AuthorizeAsync("not-a-client", "https://example.com/callback", "payments", "state");
		Assert.That((int)result.StatusCode, Is.LessThan(500));
	}
}
