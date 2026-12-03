namespace PaymentProviders.Api.SumUp
{
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpRolesApi
	{
		/// <summary>
		/// Lists roles of a merchant.
		/// </summary>
		[Get("/v0.1/merchants/{merchantCode}/roles")]
		Task<IApiResponse<Roles>> ListRolesAsync(string merchantCode, CancellationToken cancellationToken = default);

		/// <summary>
		/// Creates a custom role.
		/// </summary>
		[Post("/v0.1/merchants/{merchantCode}/roles")]
		Task<IApiResponse<Role>> CreateRoleAsync(string merchantCode, RoleToCreate role, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves a role.
		/// </summary>
		[Get("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse<Role>> GetRoleAsync(string merchantCode, string roleId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Updates a custom role.
		/// </summary>
		[Patch("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse<Role>> UpdateRoleAsync(string merchantCode, string roleId, RoleToUpdate role, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deletes a custom role.
		/// </summary>
		[Delete("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse> DeleteRoleAsync(string merchantCode, string roleId, CancellationToken cancellationToken = default);
	}
}
