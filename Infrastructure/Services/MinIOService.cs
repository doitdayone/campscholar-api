using Core.Storage;
using Microsoft.Extensions.Configuration;
using Minio;
using Minio.DataModel.Args;

namespace Infrastructure.Services
{
    internal class MinIOService : IExternalStorageService
    {
        private readonly IMinioClient _minioClient;
        private readonly IConfiguration _configuration;

        public MinIOService(IMinioClient minioClient, IConfiguration configuration)
        {
            _minioClient = minioClient;
            _configuration = configuration;
        }

        public Task<bool> CheckExistsAsync(string blobFilePath)
        {
            throw new NotImplementedException();
        }

        public Uri GenerateReadSasUri(string blobFilePath, DateTimeOffset expiresOn)
        {
            throw new NotImplementedException();
        }

        public Task<IDictionary<string, string>> GetMetadataAsync(string blobContainerName, string blobName)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<string>> ListFilesAsync(string blobContainerName)
        {
            throw new NotImplementedException();
        }

        public async Task<string> ReadFileAsBase64Async(string blobContainerName, string blobFileName)
        {
            var statObjectArgs = new StatObjectArgs()
                .WithBucket(blobContainerName)
                .WithObject(blobFileName);
            await _minioClient.StatObjectAsync(statObjectArgs);

            using var memoryStream = new MemoryStream();
            var getObjectArgs = new GetObjectArgs()
                .WithBucket(blobContainerName)
                .WithObject(blobFileName)
                .WithCallbackStream(stream =>
                {
                    stream.CopyTo(memoryStream);
                });

            await _minioClient.GetObjectAsync(getObjectArgs);

            memoryStream.Seek(0, SeekOrigin.Begin); // Ensure the stream starts from the beginning
            using var reader = new StreamReader(memoryStream);
            string content = reader.ReadToEnd();

            return content;
        }

        public Task<string> ReadFileAsBase64Async(string absoluteUri)
        {
            throw new NotImplementedException();
        }

        public Task<Stream> ReadFileAsStreamAsync(string blobContainerName, string blobFileName)
        {
            throw new NotImplementedException();
        }

        public Task<Stream> ReadFileAsStreamAsync(string absoluteUri)
        {
            throw new NotImplementedException();
        }

        public Task<string> ReadFileAsStringAsync(string blobContainerName, string blobFileName)
        {
            throw new NotImplementedException();
        }

        public Task<string> ReadFileAsStringAsync(string absoluteUri)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> RemoveFileIfExistedAsync(string blobContainerName, string blobFileName)
        {
            try
            {
                var statObjectArgs = new StatObjectArgs()
                    .WithBucket(blobContainerName)
                    .WithObject(blobFileName);
                await _minioClient.StatObjectAsync(statObjectArgs);

                var removeObjectArgs = new RemoveObjectArgs()
                .WithBucket(blobContainerName)
                .WithObject(blobFileName);
                await _minioClient.RemoveObjectAsync(removeObjectArgs);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public Task SetMetadataAsync(string blobContainerName, string blobName, IDictionary<string, string> metadata)
        {
            throw new NotImplementedException();
        }

        public async Task<string> UploadBytesAsync(string relativeFilePath, string containerName, byte[] data, string contentType = null)
        {
            using (var stream = new MemoryStream(data))
            {
                var putObjectArgs = new PutObjectArgs()
                    .WithStreamData(stream)
                    .WithObjectSize(stream.Length)
                    .WithBucket(containerName)
                    .WithObject(relativeFilePath)
                    .WithContentType(contentType);

                await _minioClient.PutObjectAsync(putObjectArgs).ConfigureAwait(false);
            }

            var statObjectArgs = new StatObjectArgs().WithBucket(containerName).WithObject(relativeFilePath);
            await _minioClient.StatObjectAsync(statObjectArgs);

            return relativeFilePath;
        }

        public Task<string> UploadFileAsync(string filePath, string blobFilePath)
        {
            throw new NotImplementedException();
        }
    }
}
