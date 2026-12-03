namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp merchant roles.</summary>
	public interface IRolesService
	{
		/// <summary>
		/// Lists roles of a merchant.
		/// </summary>
		Task<SumUpApiResponse<Roles>> ListAsync([Required] string merchantCode, CancellationToken cancellationToken = default);

		/// <summary>
		/// Creates a custom role.
		/// </summary>
		Task<SumUpApiResponse<Role>> CreateAsync([Required] string merchantCode, RoleToCreate role, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieves a role.
		/// </summary>
		Task<SumUpApiResponse<Role>> GetAsync([Required] string merchantCode, string roleId, CancellationToken cancellationToken = default);

		/// <summary>
		/// Updates a custom role.
		/// </summary>
		Task<SumUpApiResponse<Role>> UpdateAsync([Required] string merchantCode, string roleId, RoleToUpdate role, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deletes a custom role.
		/// </summary>
		Task<SumUpApiResponse> DeleteAsync([Required] string merchantCode, string roleId, CancellationToken cancellationToken = default);
	}
}
