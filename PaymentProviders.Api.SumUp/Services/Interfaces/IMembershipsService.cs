namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp memberships of the current user.</summary>
	public interface IMembershipsService
	{
		/// <summary>
		/// Lists memberships of the authenticated user.
		/// </summary>
		Task<SumUpApiResponse<Memberships>> ListAsync(int? offset = null, int? limit = null, string? kind = null, string? status = null, string? resourceType = null, bool? resourceSandbox = null, string? resourceName = null, string? resourceId = null, string? resourceParentId = null, string? resourceParentType = null, string[]? roles = null, CancellationToken cancellationToken = default);
	}
}
