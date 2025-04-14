using System;
using System.IO;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Services;

public interface IFileStorage
{
    Task<bool> UploadFileAsync(Guid id, string path, string fileName, Stream stream);
    Task<bool> DeleteFileAsync(string fileName);
    Task<Stream?> GetFileAsync(string filePath);
    Task<bool> FileExistsAsync(string fileName);
}