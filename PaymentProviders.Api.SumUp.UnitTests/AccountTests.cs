#pragma warning disable CS0618 // The deprecated methods stay tested while the client offers them.
namespace PaymentProviders.Api.SumUp.UnitTests;

using PaymentProviders.Api.SumUp.Dto;

/// <summary>Offline tests: the requests the client sends for account, profile, access and token operations.</summary>
public class AccountTests
{
	private static readonly HttpMethod Patch = new("PATCH");

	[Test]
	public async Task RetrieveAccount_GetsMe()
	{
		var h = new RecordingHandler();
		await h.Client().Account.GetAsync();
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
			case "personal-profile": await client.Account.GetPersonalProfileAsync(); break;
			case "merchant-profile": await client.Account.GetMerchantProfileAsync(); break;
			case "merchant-profile/settings": await client.Account.GetSettingsAsync(); break;
			default: await client.Account.GetDoingBusinessAsAsync(); break;
		}

		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/" + suffix));
	}

	[Test]
	public async Task ListBankAccounts_SendsPrimaryFilter()
	{
		var h = new RecordingHandler("[]");
		await h.Client().Account.ListBankAccountsAsync(true);
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/merchant-profile/bank-accounts"));
		Assert.That(h.Query, Does.Contain("primary=True").IgnoreCase);
	}

	[Test]
	public async Task ListSubAccounts_GetsAccounts()
	{
		var h = new RecordingHandler("[]");
		await h.Client().SubAccounts.ListAsync();
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/accounts"));
	}

	[Test]
	public async Task CreateSubAccount_PostsCredentials()
	{
		var h = new RecordingHandler();
		await h.Client().SubAccounts.CreateAsync("operator@example.com", "secret");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/accounts"));
		Assert.That(h.Body, Does.Contain("operator@example.com"));
	}

	[Test]
	public async Task UpdateSubAccount_PutsToTheOperatorCode()
	{
		var h = new RecordingHandler();
		await h.Client().SubAccounts.UpdateAsync("op1", "operator@example.com", "secret");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Put));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/accounts/op1"));
	}

	[Test]
	public async Task DeactivateSubAccount_DeletesTheOperatorCode()
	{
		var h = new RecordingHandler();
		await h.Client().SubAccounts.DeactivateAsync("op1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/me/accounts/op1"));
	}

	[Test]
	public async Task GetMerchant_GetsTheMerchant()
	{
		var h = new RecordingHandler("{\"merchant_code\":\"MC1\"}");
		var result = await h.Client().Merchants.GetAsync("MC1");
		Assert.That(h.Path, Is.EqualTo("/v1/merchants/MC1"));
		Assert.That(result.Content!.MerchantCode, Is.EqualTo("MC1"));
	}

	[Test]
	public async Task ListMerchantPersons_GetsPersons()
	{
		var h = new RecordingHandler();
		await h.Client().Merchants.ListPersonsAsync("MC1");
		Assert.That(h.Path, Is.EqualTo("/v1/merchants/MC1/persons"));
	}

	[Test]
	public async Task GetMerchantPerson_GetsOnePerson()
	{
		var h = new RecordingHandler();
		await h.Client().Merchants.GetPersonAsync("MC1", "p1");
		Assert.That(h.Path, Is.EqualTo("/v1/merchants/MC1/persons/p1"));
	}

	[Test]
	public async Task ListMemberships_SendsFilters()
	{
		var h = new RecordingHandler();
		await h.Client().Memberships.ListAsync(offset: 5, limit: 10, kind: "merchant", status: "accepted", resourceType: "merchant", resourceSandbox: true);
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

		await client.Roles.ListAsync("MC1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles"));

		await client.Roles.CreateAsync("MC1", new RoleToCreate { Name = "Cashier", Permissions = ["transactions.read"] });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles"));
		Assert.That(h.Body, Does.Contain("Cashier"));

		await client.Roles.GetAsync("MC1", "r1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles/r1"));

		await client.Roles.UpdateAsync("MC1", "r1", new RoleToUpdate { Name = "Manager" });
		Assert.That(h.Request!.Method, Is.EqualTo(Patch));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles/r1"));

		await client.Roles.DeleteAsync("MC1", "r1");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Delete));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/roles/r1"));
	}

	[Test]
	public async Task CreateMerchantToken_PostsActions()
	{
		var h = new RecordingHandler();
		await h.Client().Authorization.CreateMerchantTokenAsync("MC1", new MerchantTokenRequest { Actions = ["checkouts.read"] });
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/v0.1/merchants/MC1/tokens"));
		Assert.That(h.Body, Does.Contain("checkouts.read"));
	}

	[Test]
	public async Task CreateToken_PostsToTheTokenPath()
	{
		var h = new RecordingHandler("{\"access_token\":\"t\"}");
		var result = await h.Client().Authorization.CreateTokenAsync("client", "secret", "refresh_token", refreshToken: "r");
		Assert.That(h.Request!.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(h.Path, Is.EqualTo("/token"));
		Assert.That(h.Body, Does.Contain("refresh_token"));
		Assert.That(result.Content!.AccessToken, Is.EqualTo("t"));
	}

	[Test]
	public void BuildAuthorizationUrl_AsksForACodeAndSendsNothing()
	{
		var h = new RecordingHandler();

		var url = h.Client().Authorization.BuildAuthorizationUrl("client", "https://example.com/cb", "payments transactions.history", "state1");

		Assert.That(url, Is.EqualTo("https://api.sumup.com/authorize?response_type=code&client_id=client" +
			"&redirect_uri=https%3A%2F%2Fexample.com%2Fcb&scope=payments%20transactions.history&state=state1"));
		Assert.That(h.Request, Is.Null);
	}

	[Test]
	public void BuildAuthorizationUrl_WithACodeChallenge_UsesPkce()
	{
		var url = new RecordingHandler().Client().Authorization.BuildAuthorizationUrl("client", "https://example.com/cb", "payments", "s", "challenge1");

		Assert.That(url, Does.EndWith("&code_challenge=challenge1&code_challenge_method=S256"));
	}

	[Test]
	public async Task CreateToken_FromACode_SendsRedirectAddressAndVerifier()
	{
		var h = new RecordingHandler();

		await h.Client().Authorization.CreateTokenAsync("client", "secret", "authorization_code", code: "c1",
			redirectUri: "https://example.com/cb", codeVerifier: "v1");

		Assert.That(h.Body, Does.Contain("code=c1"));
		Assert.That(h.Body, Does.Contain("redirect_uri=https%3A%2F%2Fexample.com%2Fcb"));
		Assert.That(h.Body, Does.Contain("code_verifier=v1"));
	}
}
