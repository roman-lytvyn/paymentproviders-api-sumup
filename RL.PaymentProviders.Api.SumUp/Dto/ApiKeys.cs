namespace RL.PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

public class ApiKeys
{
	[JsonProperty("items")]
	public List<ApiKey>? Items { get; set; }

	[JsonProperty("total_count")]
	public int TotalCount { get; set; }
}