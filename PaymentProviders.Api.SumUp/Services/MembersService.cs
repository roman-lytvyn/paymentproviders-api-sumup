namespace PaymentProviders.Api.SumUp
{
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class MembersService : IMembersService
	{
		private readonly SumUpTransport _transport;

		internal MembersService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		public Task<SumUpApiResponse<Members>> ListAsync(string merchantCode, int offset, int limit, string? email, string? status, string[]? roles, string? userId = null, bool? scroll = null)
			=> _transport.SendAsync(_transport.Api.ListMembersAsync(merchantCode, offset, limit, email, status, roles, userId, scroll));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Member>> AddAsync(string merchantCode, MemberToCreate member)
			=> _transport.SendAsync(_transport.Api.AddMemberToMerchantAsync(merchantCode, member));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Member>> GetAsync(string merchantCode, string id)
			=> _transport.SendAsync(_transport.Api.GetMerchantMemberAsync(merchantCode, id));

		/// <inheritdoc />
		public Task<SumUpApiResponse<Member>> UpdateAsync(string merchantCode, string id, MemberToUpdate member)
			=> _transport.SendAsync(_transport.Api.UpdateMerchantMemberAsync(merchantCode, id, member));

		/// <inheritdoc />
		public Task<SumUpApiResponse> DeleteAsync(string merchantCode, string id)
			=> _transport.SendAsync(_transport.Api.DeleteMerchantMemberAsync(merchantCode, id));
	}
}
