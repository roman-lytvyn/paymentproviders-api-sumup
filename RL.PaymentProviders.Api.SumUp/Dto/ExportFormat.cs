namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System.Runtime.Serialization;

	public enum ExportFormat
	{
		[EnumMember(Value = "json")]
		Json = 1,
		[EnumMember(Value = "csv")]
		Csv
	}
}