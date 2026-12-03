namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class RolesService : IRolesService
	{
		private readonly SumUpTransport _transport;

		internal RolesService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Roles>> ListAsync(string merchantCode, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListRolesAsync(merchantCode, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Role>> CreateAsync(string merchantCode, RoleToCreate role, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateRoleAsync(merchantCode, role, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Role>> GetAsync(string merchantCode, string roleId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.GetRoleAsync(merchantCode, roleId, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Role>> UpdateAsync(string merchantCode, string roleId, RoleToUpdate role, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.UpdateRoleAsync(merchantCode, roleId, role, cancellationToken));

		/// <inheritdoc />
		public Task<SumUpApiResponse> DeleteAsync(string merchantCode, string roleId, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.DeleteRoleAsync(merchantCode, roleId, cancellationToken));
	}
}
