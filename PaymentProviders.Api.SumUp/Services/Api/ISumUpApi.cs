namespace PaymentProviders.Api.SumUp
{
	using Refit;

	/// <summary>All SumUp endpoints; each resource declares its own in a separate interface.</summary>
	[Headers("Authorization: Bearer")]
	internal interface ISumUpApi :
		ISumUpAuthorizationApi,
		ISumUpAccountApi,
		ISumUpSubAccountsApi,
		ISumUpCheckoutsApi,
		ISumUpCustomersApi,
		ISumUpTransactionsApi,
		ISumUpPayoutsApi,
		ISumUpReceiptsApi,
		ISumUpMerchantsApi,
		ISumUpMembershipsApi,
		ISumUpMembersApi,
		ISumUpRolesApi,
		ISumUpReadersApi,
		ISumUpSalesApi,
		ISumUpApiKeysApi,
		ISumUpCollectionsApi,
		ISumUpFilesApi
	{
	}
}
