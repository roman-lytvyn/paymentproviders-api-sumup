namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.IO;
	using System.Threading;
	using System.Threading.Tasks;
	using Dto;

	/// <summary>Operations on the SumUp file uploads.</summary>
	public interface IFilesService
	{
		/// <summary>
		/// Uploads a new file associated with a merchant.
		/// </summary>
		/// <param name="merchantCode">
		/// Example: MC0X0ABC
		/// </param>
		/// <param name="file"></param>
		/// <param name="fileName"></param>
		/// <param name="contentType"></param>
		[Obsolete("Not part of the current SumUp API description.")]
		Task<SumUpApiResponse> UploadAsync(string merchantCode, Stream file, string fileName,
			string? contentType = null, CancellationToken cancellationToken = default);
	}
}
