namespace PaymentProviders.Api.SumUp
{
	using System.ComponentModel.DataAnnotations;
	using System.Threading;
	using System.Threading.Tasks;
	using Refit;

	internal interface ISumUpFilesApi
	{
		/// <summary>
		/// Uploads a new file associated with a merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="file">
		/// </param>
		[Multipart]
		[Post("/v0.1/merchants/{merchantCode}/files")]
		Task<IApiResponse> UploadFileAsync([Required] string merchantCode, [AliasAs("file")] StreamPart file, CancellationToken cancellationToken = default);
	}
}
