namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp sub-accounts.</summary>
	public interface ISubAccountsService
	{
		/// <summary>
		/// List subaccounts
		/// </summary>
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use client.Members.ListAsync instead.")]
		Task<SumUpApiResponse<SubAccount[]>> ListAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Create a subaccount
		/// </summary>
		/// <param name="username">Username of the new account. Must be a valid email address</param>
		/// <param name="password">Password</param>
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use client.Members.AddAsync instead.")]
		Task<SumUpApiResponse<SubAccount>> CreateAsync(string username, string password, CancellationToken cancellationToken = default);

		/// <summary>
		/// Update a subaccount
		/// </summary>
		/// <param name="username">Username of the new account. Must be a valid email address</param>
		/// <param name="password">Password</param>
		/// <param name="operatorCode">Operator code</param>
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use client.Members.UpdateAsync instead.")]
		Task<SumUpApiResponse<SubAccount>> UpdateAsync([Required]string operatorCode, string username, string password, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deactivate a subaccount
		/// </summary>
		/// <param name="operatorCode">Operator code</param>
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use client.Members.DeleteAsync instead.")]
		Task<SumUpApiResponse<SubAccount>> DeactivateAsync([Required]string operatorCode, CancellationToken cancellationToken = default);
	}
}
