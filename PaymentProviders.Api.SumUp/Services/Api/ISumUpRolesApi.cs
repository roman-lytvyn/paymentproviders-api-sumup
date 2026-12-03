namespace PaymentProviders.Api.SumUp
{
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpRolesApi
	{
		/// <summary>
		/// Lists roles of a merchant.
		/// </summary>
		[Get("/v0.1/merchants/{merchantCode}/roles")]
		Task<IApiResponse<Roles>> ListRolesAsync(string merchantCode);

		/// <summary>
		/// Creates a custom role.
		/// </summary>
		[Post("/v0.1/merchants/{merchantCode}/roles")]
		Task<IApiResponse<Role>> CreateRoleAsync(string merchantCode, RoleToCreate role);

		/// <summary>
		/// Retrieves a role.
		/// </summary>
		[Get("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse<Role>> GetRoleAsync(string merchantCode, string roleId);

		/// <summary>
		/// Updates a custom role.
		/// </summary>
		[Patch("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse<Role>> UpdateRoleAsync(string merchantCode, string roleId, RoleToUpdate role);

		/// <summary>
		/// Deletes a custom role.
		/// </summary>
		[Delete("/v0.1/merchants/{merchantCode}/roles/{roleId}")]
		Task<IApiResponse> DeleteRoleAsync(string merchantCode, string roleId);
	}
}
