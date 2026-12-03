namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class MembershipsService : IMembershipsService
	{
		private readonly SumUpTransport _transport;

		internal MembershipsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Memberships>> ListAsync(int? offset = null, int? limit = null, string? kind = null, string? status = null, string? resourceType = null, bool? resourceSandbox = null, string? resourceName = null, string? resourceId = null, string? resourceParentId = null, string? resourceParentType = null, string[]? roles = null, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListMembershipsAsync(offset, limit, kind, status, resourceType, resourceSandbox?.ToString().ToLowerInvariant(), resourceName, resourceId, resourceParentId, resourceParentType, roles, cancellationToken));
	}
}
