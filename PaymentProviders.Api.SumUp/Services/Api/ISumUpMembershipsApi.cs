namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpMembershipsApi
	{
		/// <summary>
		/// Lists memberships of the authenticated user.
		/// </summary>
		[Get("/v0.1/memberships")]
		Task<IApiResponse<Memberships>> ListMembershipsAsync(int? offset = null, int? limit = null, string? kind = null, string? status = null, [AliasAs("resource.type")] string? resourceType = null, [AliasAs("resource.attributes.sandbox")] string? resourceSandbox = null, [AliasAs("resource.name")] string? resourceName = null, [AliasAs("resource.id")] string? resourceId = null, [AliasAs("resource.parent.id")] string? resourceParentId = null, [AliasAs("resource.parent.type")] string? resourceParentType = null, [Query(CollectionFormat.Multi)] string[]? roles = null, CancellationToken cancellationToken = default);
	}
}
