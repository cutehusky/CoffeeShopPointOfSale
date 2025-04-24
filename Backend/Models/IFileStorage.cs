namespace Backend.Models;

public interface IFileStorage
{
    public Task<string> SaveFileAsync(string fileName, string filePath, Stream stream, string contentType);
    public Task<bool> DeleteFileAsync(string fileName);
    public Task<Stream?> GetFileAsync(string fileName);
    public Task<bool> FileExistsAsync(string fileName);
    
    public Task<string> ReadTextFileAsync(string fileName);
}