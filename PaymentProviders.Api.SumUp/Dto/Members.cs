namespace PaymentProviders.Api.SumUp.Dto;

using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// Lists merchant members with their roles and permissions.
/// </summary>
public class Members
{
	/// <summary>
	/// List of merchant member objects.
	/// </summary>
	[JsonProperty("items")]
	public List<Member> Items { get; set; } = new();

	/// <summary>
	/// Total count of merchant members.
	/// Example: 3
	/// </summary>
	[JsonProperty("total_count")]
	public int TotalCount { get; set; }
}