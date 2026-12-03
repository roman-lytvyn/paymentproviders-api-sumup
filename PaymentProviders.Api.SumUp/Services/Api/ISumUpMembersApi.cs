namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpMembersApi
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
		[Get("/v0.1/merchants/{merchantCode}/members")]
		Task<IApiResponse<Members>> ListMembersAsync([Required] string merchantCode, int offset, int limit,
			string? email, string? status, string[]? roles,
			[AliasAs("user.id")] string? userId, bool? scroll, CancellationToken cancellationToken = default);

		/// <summary>
		/// Add member to merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="member"></param>
		[Post("/v0.1/merchants/{merchantCode}/members")]
		Task<IApiResponse<Member>> AddMemberToMerchantAsync([Required] string merchantCode, MemberToCreate member, CancellationToken cancellationToken = default);

		/// <summary>
		/// Returns merchant member details.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/members/{id}")]
		Task<IApiResponse<Member>> GetMerchantMemberAsync([Required] string merchantCode, string id, CancellationToken cancellationToken = default);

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
		[Put("/v0.1/merchants/{merchantCode}/members/{id}")]
		Task<IApiResponse<Member>> UpdateMerchantMemberAsync([Required] string merchantCode, string id, MemberToUpdate member, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deletes member by ID.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP
		/// </param>
		[Delete("/v0.1/merchants/{merchantCode}/members/{id}")]
		Task<IApiResponse> DeleteMerchantMemberAsync([Required] string merchantCode, string id, CancellationToken cancellationToken = default);
	}
}
