namespace PaymentProviders.Api.SumUp
{
	using System;
	using System.IO;
	using System.Threading.Tasks;
	using Dto;
	using Refit;

	/// <inheritdoc />
	public sealed class FilesService : IFilesService
	{
		private readonly SumUpTransport _transport;

		internal FilesService(SumUpTransport transport) => _transport = transport;

		/// <inheritdoc />
		[Obsolete("Not part of the current SumUp API description.")]
		public Task<SumUpApiResponse> UploadAsync(string merchantCode, Stream file, string fileName, string? contentType = null)
			=> _transport.SendAsync(_transport.Api.UploadFileAsync(merchantCode, new StreamPart(file, fileName, contentType)));
	}
}
