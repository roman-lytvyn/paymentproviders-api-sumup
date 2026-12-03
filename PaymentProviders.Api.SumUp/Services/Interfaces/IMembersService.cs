namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp merchant members.</summary>
	public interface IMembersService
	{
		/// <summary>
		/// Lists merchant members with their roles and permissions.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="offset"></param>
		/// <param name="limit">Example: 10</param>
		/// <param name="email"></param>
		/// <param name="status"></param>
		/// <param name="roles">Example: role_employee role_accountant</param>
		/// <param name="userId">Only the membership of this user.</param>
		/// <param name="scroll">Page through the list by scrolling.</param>
		Task<SumUpApiResponse<Members>> ListAsync([Required] string merchantCode, int offset, int limit,
			string? email, string? status, string[]? roles, string? userId = null, bool? scroll = null);

		/// <summary>
		/// Add member to merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="member"></param>
		Task<SumUpApiResponse<Member>> AddAsync([Required] string merchantCode, MemberToCreate member);

		/// <summary>
		/// Returns merchant member details.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP
		/// </param>
		Task<SumUpApiResponse<Member>> GetAsync([Required] string merchantCode, [Required]string id);

		/// <summary>
		/// Update assigned roles of the member.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP
		/// </param>
		/// <param name="member"></param>
		Task<SumUpApiResponse<Member>> UpdateAsync([Required] string merchantCode, [Required]string id, MemberToUpdate member);

		/// <summary>
		/// Deletes member by ID.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP
		/// </param>
		Task<SumUpApiResponse> DeleteAsync([Required] string merchantCode, [Required]string id);
	}
}
