namespace PaymentProviders.Api.SumUp.Dto
{
	using System.Runtime.Serialization;

	/// <summary>
	/// Sort direction of the transaction history.
	/// </summary>
	public enum HistoryOrder
	{
		[EnumMember(Value = "ascending")]
		Ascending,
		[EnumMember(Value = "descending")]
		Descending
	}
}