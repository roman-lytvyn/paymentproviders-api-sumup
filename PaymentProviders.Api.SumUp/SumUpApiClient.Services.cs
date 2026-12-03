namespace PaymentProviders.Api.SumUp
{
	public partial class SumUpApiClient
	{
		/// <summary>SumUp authorization and access tokens.</summary>
		public IAuthorizationService Authorization { get; private set; } = null!;

		/// <summary>SumUp account of the current user (<c>/me</c>).</summary>
		public IAccountService Account { get; private set; } = null!;

		/// <summary>SumUp sub-accounts.</summary>
		public ISubAccountsService SubAccounts { get; private set; } = null!;

		/// <summary>SumUp checkouts.</summary>
		public ICheckoutsService Checkouts { get; private set; } = null!;

		/// <summary>SumUp customers and their payment instruments.</summary>
		public ICustomersService Customers { get; private set; } = null!;

		/// <summary>SumUp transactions and refunds.</summary>
		public ITransactionsService Transactions { get; private set; } = null!;

		/// <summary>SumUp payouts.</summary>
		public IPayoutsService Payouts { get; private set; } = null!;

		/// <summary>SumUp receipts.</summary>
		public IReceiptsService Receipts { get; private set; } = null!;

		/// <summary>SumUp merchants and their persons.</summary>
		public IMerchantsService Merchants { get; private set; } = null!;

		/// <summary>SumUp memberships of the current user.</summary>
		public IMembershipsService Memberships { get; private set; } = null!;

		/// <summary>SumUp merchant members.</summary>
		public IMembersService Members { get; private set; } = null!;

		/// <summary>SumUp merchant roles.</summary>
		public IRolesService Roles { get; private set; } = null!;

		/// <summary>SumUp card readers.</summary>
		public IReadersService Readers { get; private set; } = null!;

		/// <summary>SumUp sales.</summary>
		public ISalesService Sales { get; private set; } = null!;

		/// <summary>SumUp API keys.</summary>
		public IApiKeysService ApiKeys { get; private set; } = null!;

		/// <summary>SumUp collections.</summary>
		public ICollectionsService Collections { get; private set; } = null!;

		/// <summary>SumUp file uploads.</summary>
		public IFilesService Files { get; private set; } = null!;

		private void InitializeServices(SumUpTransport transport)
		{
			Authorization = new AuthorizationService(transport);
			Account = new AccountService(transport);
			SubAccounts = new SubAccountsService(transport);
			Checkouts = new CheckoutsService(transport);
			Customers = new CustomersService(transport);
			Transactions = new TransactionsService(transport);
			Payouts = new PayoutsService(transport);
			Receipts = new ReceiptsService(transport);
			Merchants = new MerchantsService(transport);
			Memberships = new MembershipsService(transport);
			Members = new MembersService(transport);
			Roles = new RolesService(transport);
			Readers = new ReadersService(transport);
			Sales = new SalesService(transport);
			ApiKeys = new ApiKeysService(transport);
			Collections = new CollectionsService(transport);
			Files = new FilesService(transport);
		}
	}
}
