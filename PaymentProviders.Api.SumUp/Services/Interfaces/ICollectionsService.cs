namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp collections.</summary>
	public interface ICollectionsService
	{
		/// <summary>
		/// List collections.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse<dynamic>> ListAsync([Required]string merchantCode, CancellationToken cancellationToken = default);

		/// <summary>
		/// Updates a Collection.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="id">
		/// Example: 123e4567-e89b-12d3-a456-426614174000
		/// </param>
		/// <param name="collection"></param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse> UpdateAsync([Required]string merchantCode, [Required]string id, Collection collection, CancellationToken cancellationToken = default);
	}
}
