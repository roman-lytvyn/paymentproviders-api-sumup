namespace RL.PaymentProviders.Api.SumUp.Dto
{
	using System;
	using System.Linq;
	using System.Net;

	public class SumUpApiResponse
	{
		/// <summary>
		/// If IsSuccessStatusCode = false return deserialized error object with description by SumUp request, otherwise return null
		/// </summary>
		[Obsolete("Use Errors instead.")]
		public SumUpApiError? Error => Errors?.FirstOrDefault();
		/// <summary>
		/// If IsSuccessStatusCode = false return a list of deserialized error objects with description by SumUp request, otherwise return null
		/// </summary>
		public SumUpApiError[]? Errors { get; internal set; }
		/// <summary>
		/// Http status code 
		/// </summary>
		public HttpStatusCode? StatusCode { get; internal set; }
		/// <summary>
		/// True if StatusCode = HttpStatusCode.OK
		/// </summary>
		public bool IsSuccessStatusCode  { get; internal set; }
	}
	
	public class SumUpApiResponse<TContent> : SumUpApiResponse where TContent: class
	{
		/// <summary>
		/// If IsSuccessStatusCode = true return deserialized object by SumUp request, otherwise return null 
		/// </summary>
		public TContent? Content { get; internal set; }
	}
}