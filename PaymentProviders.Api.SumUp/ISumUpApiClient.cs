namespace PaymentProviders.Api.SumUp
{
	/// <summary>
	/// Entry point of the SumUp API. Each resource is a property with its operations.
	/// </summary>
	public interface ISumUpApiClient
	{
		/// <summary>SumUp authorization and access tokens.</summary>
		IAuthorizationService Authorization { get; }

		/// <summary>SumUp account of the current user (<c>/me</c>).</summary>
		IAccountService Account { get; }

		/// <summary>SumUp sub-accounts.</summary>
		ISubAccountsService SubAccounts { get; }

		/// <summary>SumUp checkouts.</summary>
		ICheckoutsService Checkouts { get; }

		/// <summary>SumUp customers and their payment instruments.</summary>
		ICustomersService Customers { get; }

		/// <summary>SumUp transactions and refunds.</summary>
		ITransactionsService Transactions { get; }

		/// <summary>SumUp payouts.</summary>
		IPayoutsService Payouts { get; }

		/// <summary>SumUp receipts.</summary>
		IReceiptsService Receipts { get; }

		/// <summary>SumUp merchants and their persons.</summary>
		IMerchantsService Merchants { get; }

		/// <summary>SumUp memberships of the current user.</summary>
		IMembershipsService Memberships { get; }

		/// <summary>SumUp merchant members.</summary>
		IMembersService Members { get; }

		/// <summary>SumUp merchant roles.</summary>
		IRolesService Roles { get; }

		/// <summary>SumUp card readers.</summary>
		IReadersService Readers { get; }

		/// <summary>SumUp sales.</summary>
		ISalesService Sales { get; }

		/// <summary>SumUp API keys.</summary>
		IApiKeysService ApiKeys { get; }

		/// <summary>SumUp collections.</summary>
		ICollectionsService Collections { get; }

		/// <summary>SumUp file uploads.</summary>
		IFilesService Files { get; }
	}
}
