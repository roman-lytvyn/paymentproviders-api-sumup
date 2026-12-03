namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	internal interface ISumUpCollectionsApi
	{
		/// <summary>
		/// List collections.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		[Get("/v0.1/merchants/{merchantCode}/collections")]
		Task<IApiResponse<dynamic>> ListCollectionsAsync([Required] string merchantCode, CancellationToken cancellationToken = default);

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
		[Patch("/v0.1/merchants/{merchantCode}/collections/{id}")]
		Task<IApiResponse> UpdateCollectionAsync([Required] string merchantCode, [Required] string id, Collection collection, CancellationToken cancellationToken = default);
	}
}
