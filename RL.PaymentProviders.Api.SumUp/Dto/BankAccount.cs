namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Diagnostics;
	using Newtonsoft.Json;

	[DebuggerDisplay("{BankName} {Iban}")]
	public class BankAccount
	{
		/// <summary>
		/// Account category - business or personal
		/// </summary>
		[JsonProperty("account_category")]
		public string? AccountCategory { get; set; }

		[JsonProperty("account_holder_name")]
		public string? AccountHolderName { get; set; }

		/// <summary>
		/// Account number
		/// </summary>
		[JsonProperty("account_number")]
		public string? AccountNumber { get; set; }

		/// <summary>
		/// Type of the account
		/// </summary>
		[JsonProperty("account_type")]
		public string? AccountType { get; set; }

		/// <summary>
		/// Bank code
		/// </summary>
		[JsonProperty("bank_code")]
		public string? BankCode { get; set; }

		/// <summary>
		/// Bank name
		/// </summary>
		[JsonProperty("bank_name")]
		public string? BankName { get; set; }

		/// <summary>
		/// Branch code
		/// </summary>
		[JsonProperty("branch_code")]
		public string? BranchCode { get; set; }

		/// <summary>
		/// Creation date of the bank account
		/// </summary>
		[JsonProperty("created_at")]
		public string? CreatedAt { get; set; }

		[JsonProperty("iban")]
		public string? Iban { get; set; }

		/// <summary>
		/// IBAN
		/// </summary>
		[JsonProperty("primary")]
		public bool Primary { get; set; }

		/// <summary>
		/// The primary bank account is the one used for settlements
		/// </summary>
		[JsonProperty("status")]
		public string? Status { get; set; }

		/// <summary>
		/// Status in the verification process
		/// </summary>
		[JsonProperty("swift")]
		public string? Swift { get; set; }
	}
}