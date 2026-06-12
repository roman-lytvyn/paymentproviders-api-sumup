namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Runtime.Serialization;

	public enum SortOrder
	{
		[EnumMember(Value = "asc")]
		Asc,
		[EnumMember(Value = "desc")]
		Desc
	}
}