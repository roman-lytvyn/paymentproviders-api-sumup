namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <inheritdoc />
	public sealed class SubAccountsService : ISubAccountsService
	{
		private readonly SumUpTransport _transport;

		internal SubAccountsService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use client.Members.ListAsync instead.")]
		public Task<SumUpApiResponse<SubAccount[]>> ListAsync(CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.ListSubAccountsAsync(cancellationToken));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use client.Members.AddAsync instead.")]
		public Task<SumUpApiResponse<SubAccount>> CreateAsync(string username, string password, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.CreateSubAccountAsync(new SubAccountCredentials { Username = username, Password = password }, cancellationToken));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use client.Members.UpdateAsync instead.")]
		public Task<SumUpApiResponse<SubAccount>> UpdateAsync(string operatorCode, string username, string password, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.UpdateSubAccountAsync(operatorCode, new SubAccountCredentials { Username = username, Password = password }, cancellationToken));

		/// <inheritdoc />
		[Obsolete("The /v0.1/me/accounts endpoints are replaced by merchant members. Use client.Members.DeleteAsync instead.")]
		public Task<SumUpApiResponse<SubAccount>> DeactivateAsync(string operatorCode, CancellationToken cancellationToken = default)
			=> _transport.SendAsync(_transport.Api.DeactivateSubAccountAsync(operatorCode, cancellationToken));
	}
}
