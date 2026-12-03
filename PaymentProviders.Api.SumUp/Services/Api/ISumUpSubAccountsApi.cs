namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpSubAccountsApi
	{
		/// <summary>
		/// List subaccounts
		/// </summary>
		[Obsolete("Deprecated")]
		[Get("/v0.1/me/accounts")]
		Task<IApiResponse<SubAccount[]>> ListSubAccountsAsync(CancellationToken cancellationToken = default);

		/// <summary>
		/// Create a subaccount
		/// </summary>
		/// <param name="username">Username of the new account. Must be a valid email address</param>
		/// <param name="password">Password</param>
		[Post("/v0.1/me/accounts")]
		[Obsolete("Deprecated")]
		Task<IApiResponse<SubAccount>> CreateSubAccountAsync([Body] SubAccountCredentials credentials, CancellationToken cancellationToken = default);

		/// <summary>
		/// Update a subaccount
		/// </summary>
		/// <param name="username">Username of the new account. Must be a valid email address</param>
		/// <param name="password">Password</param>
		/// <param name="operatorCode">Operator code</param>
		[Obsolete("Deprecated")]
		[Put("/v0.1/me/accounts/{operatorCode}")]
		Task<IApiResponse<SubAccount>> UpdateSubAccountAsync([Required]string operatorCode, [Body] SubAccountCredentials credentials, CancellationToken cancellationToken = default);

		/// <summary>
		/// Deactivate a subaccount
		/// </summary>
		/// <param name="operatorCode">Operator code</param>
		[Obsolete("Deprecated")]
		[Delete("/v0.1/me/accounts/{operatorCode}")]
		Task<IApiResponse<SubAccount>> DeactivateSubAccountAsync([Required]string operatorCode, CancellationToken cancellationToken = default);
	}
}
