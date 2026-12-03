namespace PaymentProviders.Api.SumUp.IntegrationTests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Integration tests for account, profile, access and token operations; they call the SumUp sandbox.</summary>
public class AccountTests : TestsBase
{
	[Test]
	public async Task RetrieveAccount_ReturnsTheAccount()
	{
		var result = await Api.Account.GetAsync();
		Assert.That(result.IsSuccessStatusCode, Is.True, string.Join(";", result.Errors?.Select(e => e.Message) ?? []));
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task RetrievePersonalProfile_ReturnsTheProfile()
	{
		var result = await Api.Account.GetPersonalProfileAsync();
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.NotFound, "The account has no such legacy profile.");
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task RetrieveMerchantProfile_ReturnsTheProfile()
	{
		var result = await Api.Account.GetMerchantProfileAsync();
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.NotFound, "The account has no such legacy profile.");
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListSettings_ReturnsTheSettings()
	{
		var result = await Api.Account.GetSettingsAsync();
		SkipIfAccountDoesNotAllow(result, System.Net.HttpStatusCode.NotFound, "The account has no such legacy settings.");
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task RetrieveDba_ReturnsTheBusinessName()
	{
		var result = await Api.Account.GetDoingBusinessAsAsync();
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListBankAccounts_ReturnsTheAccounts()
	{
		var result = await Api.Account.ListBankAccountsAsync(null);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListSubAccounts_ReturnsTheAccounts()
	{
		var result = await Api.SubAccounts.ListAsync();
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task SubAccount_CanBeCreatedUpdatedAndDeactivated()
	{
		var username = $"sandbox-operator-{Guid.NewGuid():N}@example.com";

		var created = await Api.SubAccounts.CreateAsync(username, "Sandbox-pass-1!");
		SkipIfAccountDoesNotAllow(created, System.Net.HttpStatusCode.Forbidden, "The account may not add members.");
		Assert.That(created.IsSuccessStatusCode, Is.True, string.Join(";", created.Errors?.Select(e => e.Message) ?? []));
		var operatorCode = created.Content?.Id.ToString();
		Assert.That(operatorCode, Is.Not.Null);

		try
		{
			var updated = await Api.SubAccounts.UpdateAsync(operatorCode!, username, "Sandbox-pass-2!");
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var deactivated = await Api.SubAccounts.DeactivateAsync(operatorCode!);
			Assert.That(deactivated.IsSuccessStatusCode, Is.True);
		}
	}

	[Test]
	public async Task GetMerchant_ReturnsTheMerchant()
	{
		var result = await Api.Merchants.GetAsync(MerchantCode);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content?.MerchantCode, Is.EqualTo(MerchantCode));
	}

	[Test]
	public async Task ListMerchantPersons_ReturnsThePersons()
	{
		var result = await Api.Merchants.ListPersonsAsync(MerchantCode);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task GetMerchantPerson_ReturnsOneOfTheListedPersons()
	{
		var persons = await Api.Merchants.ListPersonsAsync(MerchantCode);
		Assert.That(persons.IsSuccessStatusCode, Is.True);
		var id = persons.Content?.Items?.FirstOrDefault()?.Id;
		if (id == null)
			Assert.Ignore("The sandbox merchant has no persons.");

		var person = await Api.Merchants.GetPersonAsync(MerchantCode, id);
		Assert.That(person.IsSuccessStatusCode, Is.True);
		Assert.That(person.Content?.Id, Is.EqualTo(id));
	}

	[Test]
	public async Task ListMemberships_ReturnsTheMemberships()
	{
		var result = await Api.Memberships.ListAsync(offset: 0, limit: 10);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task ListRoles_ReturnsTheRoles()
	{
		var result = await Api.Roles.ListAsync(MerchantCode);
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content, Is.Not.Null);
	}

	[Test]
	public async Task Role_CanBeCreatedReadUpdatedAndDeleted()
	{
		var created = await Api.Roles.CreateAsync(MerchantCode, new RoleToCreate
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
			var read = await Api.Roles.GetAsync(MerchantCode, id!);
			Assert.That(read.IsSuccessStatusCode, Is.True);
			Assert.That(read.Content?.Id, Is.EqualTo(id));

			var updated = await Api.Roles.UpdateAsync(MerchantCode, id!, new RoleToUpdate { Description = "Updated by the sandbox tests" });
			Assert.That(updated.IsSuccessStatusCode, Is.True);
		}
		finally
		{
			var deleted = await Api.Roles.DeleteAsync(MerchantCode, id!);
			Assert.That(deleted.IsSuccessStatusCode, Is.True);
		}
	}

	[Test]
	public async Task CreateMerchantToken_ReturnsAToken()
	{
		var result = await Api.Authorization.CreateMerchantTokenAsync(MerchantCode, new MerchantTokenRequest { Actions = ["checkout"] });
		Assert.That(result.IsSuccessStatusCode, Is.True);
		Assert.That(result.Content?.AccessToken, Is.Not.Empty);
	}

	[Test]
	public async Task CreateToken_WithInvalidClient_ReturnsAnError()
	{
		var result = await Api.Authorization.CreateTokenAsync("not-a-client", "not-a-secret", "refresh_token", refreshToken: "not-a-token");
		Assert.That(result.IsSuccessStatusCode, Is.False);
		Assert.That((int)result.StatusCode, Is.InRange(400, 499));
	}

	[Test]
	public async Task Authorize_WithInvalidClient_DoesNotReturnAServerError()
	{
		var result = await Api.Authorization.AuthorizeAsync("not-a-client", "https://example.com/callback", "payments", "state");
		Assert.That((int)result.StatusCode, Is.LessThan(500));
	}
}
