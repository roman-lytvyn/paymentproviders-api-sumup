namespace PaymentProviders.Api.SumUp.Tests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Offline tests: the requests the client sends for account, profile, access and token operations.</summary>
[Category("Offline")]
public class AccountOfflineTests
{
	private static readonly HttpMethod Patch = new("PATCH");

	[Test]
	public async Task RetrieveAccount_GetsMe()
	{
		var h = new RecordingHandler();
		await h.Client().RetrieveAccountAsync();
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me"));
	}

	[TestCase("personal-profile")]
	[TestCase("merchant-profile")]
	[TestCase("merchant-profile/settings")]
	[TestCase("merchant-profile/doing-business-as")]
	public async Task ProfileReads_GetTheProfilePath(string suffix)
	{
		var h = new RecordingHandler();
		var client = h.Client();
		switch (suffix)
		{
			case "personal-profile": await client.RetrievePersonalProfileAsync(); break;
			case "merchant-profile": await client.RetrieveMerchantProfileAsync(); break;
			case "merchant-profile/settings": await client.ListSettingsAsync(); break;
			default: await client.RetrieveDbaAsync(); break;
		}

		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/" + suffix));
	}

	[Test]
	public async Task ListBankAccounts_SendsPrimaryFilter()
	{
		var h = new RecordingHandler("[]");
		await h.Client().ListBankAccountsAsync(true);
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/merchant-profile/bank-accounts"));
		Assert.That(h.Query, Does.Contain("primary=True").IgnoreCase);
	}

	[Test]
	public async Task ListSubAccounts_GetsAccounts()
	{
		var h = new RecordingHandler("[]");
		await h.Client().ListSubAccountsAsync();
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/accounts"));
	}

	[Test]
	public async Task CreateSubAccount_PostsCredentials()
	{
		var h = new RecordingHandler();
		await h.Client().CreateSubAccountAsync("operator@example.com", "secret");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/accounts"));
		Assert.That(h.Body, Does.Contain("operator@example.com"));
	}

	[Test]
	public async Task UpdateSubAccount_PutsToTheOperatorCode()
	{
		var h = new RecordingHandler();
		await h.Client().UpdateSubAccountAsync("op1", "operator@example.com", "secret");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Put));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/accounts/op1"));
	}

	[Test]
	public async Task DeactivateSubAccount_DeletesTheOperatorCode()
	{
		var h = new RecordingHandler();
		await h.Client().DeactivateSubAccountAsync("op1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/accounts/op1"));
	}

	[Test]
	public async Task GetMerchant_GetsTheMerchant()
	{
		var h = new RecordingHandler("{\"merchant_code\":\"MC1\"}");
		var result = await h.Client().GetMerchantAsync("MC1");
		Assert.That(h.Path, Is.EqualTo("/v1/merchants/MC1"));
		Assert.That(result.Content!.MerchantCode, Is.EqualTo("MC1"));
	}

	[Test]
	public async Task ListMerchantPersons_GetsPersons()
	{
		var h = new RecordingHandler();
		await h.Client().ListMerchantPersonsAsync("MC1");
		Assert.That(h.Path, Is.EqualTo("/v1/merchants/MC1/persons"));
	}

	[Test]
	public async Task GetMerchantPerson_GetsOnePerson()
	{
		var h = new RecordingHandler();
		await h.Client().GetMerchantPersonAsync("MC1", "p1");
		Assert.That(h.Path, Is.EqualTo("/v1/merchants/MC1/persons/p1"));
	}

	[Test]
	public async Task ListMemberships_SendsFilters()
	{
		var h = new RecordingHandler();
		await h.Client().ListMembershipsAsync(offset: 5, limit: 10, kind: "merchant", status: "accepted", resourceType: "merchant", resourceSandbox: true);
		Assert.That(h.Path, Is.EqualTo("/v0.1/memberships"));
		Assert.That(h.Query, Does.Contain("offset=5"));
		Assert.That(h.Query, Does.Contain("limit=10"));
		Assert.That(h.Query, Does.Contain("kind=merchant"));
		Assert.That(h.Query, Does.Contain("status=accepted"));
		Assert.That(h.Query, Does.Contain("resource.type=merchant"));
		Assert.That(h.Query, Does.Contain("resource.attributes.sandbox="));
	}

	[Test]
	public async Task Roles_UseTheRolesPaths()
	{
		var h = new RecordingHandler();
		var client = h.Client();

		await client.ListRolesAsync("MC1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles"));

		await client.CreateRoleAsync("MC1", new RoleToCreate { Name = "Cashier", Permissions = ["transactions.read"] });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles"));
		Assert.That(h.Body, Does.Contain("Cashier"));

		await client.GetRoleAsync("MC1", "r1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles/r1"));

		await client.UpdateRoleAsync("MC1", "r1", new RoleToUpdate { Name = "Manager" });
		Assert.That(h.Request!.Method, Is.EqualTo(Patch));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles/r1"));

		await client.DeleteRoleAsync("MC1", "r1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles/r1"));
	}

	[Test]
	public async Task CreateMerchantToken_PostsActions()
	{
		var h = new RecordingHandler();
		await h.Client().CreateMerchantTokenAsync("MC1", new MerchantTokenRequest { Actions = ["checkouts.read"] });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/tokens"));
		Assert.That(h.Body, Does.Contain("checkouts.read"));
	}

	[Test]
	public async Task CreateToken_PostsToTheTokenPath()
	{
		var h = new RecordingHandler("{\"access_token\":\"t\"}");
		var result = await h.Client().CreateTokenAsync("client", "secret", "refresh_token", refreshToken: "r");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/token"));
		Assert.That(h.Body, Does.Contain("refresh_token"));
		Assert.That(result.Content!.AccessToken, Is.EqualTo("t"));
	}

	[Test]
	public async Task Authorize_GetsTheAuthorizePath()
	{
		var h = new RecordingHandler("\"https://api.sumup.com/continue\"");
		await h.Client().AuthorizeAsync("client", "https://example.com/cb", "payments", "state1");
		Assert.That(h.Path, Is.EqualTo("/authorize"));
		Assert.That(h.Query, Does.Contain("state=state1"));
	}
}
