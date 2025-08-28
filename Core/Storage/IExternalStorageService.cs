using CleanBase.Core.Services.Storage;

namespace Core.Storage
{
    public interface IExternalStorageService : IStorageProvider
    {
        public Task<bool> RemoveFileIfExistedAsync(string blobContainerName, string blobFileName);
    }
}
