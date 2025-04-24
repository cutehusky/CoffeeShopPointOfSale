namespace Backend.Models;

public class LocalFileStorage: IFileStorage
{
    private readonly string _fileStorageRootPath;
    public LocalFileStorage(IHostEnvironment hostEnvironment)
    {
        _fileStorageRootPath = Path.Combine(hostEnvironment.ContentRootPath, "Files");
        if (!Directory.Exists(_fileStorageRootPath))
        {
            Directory.CreateDirectory(_fileStorageRootPath);
        }
    }
    
    public Task<string> SaveFileAsync(string fileName, string filePath, Stream stream, string contentType)
    {
        try
        {
            var dirPath = Path.Combine(_fileStorageRootPath, filePath);
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
            var finalPath = Path.Combine(dirPath, fileName);
            using (var fileStream = new FileStream(finalPath, FileMode.Create, FileAccess.Write))
            {
                stream.CopyTo(fileStream);
            }
            return Task.FromResult(Path.Combine(filePath, fileName).Replace(Path.DirectorySeparatorChar, '/'));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return Task.FromResult("");
        }
    }

    public Task<bool> DeleteFileAsync(string fileName)
    {
        try
        {
            var filePath = Path.Combine(_fileStorageRootPath, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return Task.FromResult(false);
        }
    }

    public Task<Stream?> GetFileAsync(string fileName)
    {
        try
        {
            var filePath = Path.Combine(_fileStorageRootPath, fileName);
            if (File.Exists(filePath))
            {
                return Task.FromResult<Stream?>(new FileStream(filePath, FileMode.Open, FileAccess.Read));
            }
            return Task.FromResult<Stream?>(null);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return Task.FromResult<Stream?>(null);
        }
    }

    public Task<bool> FileExistsAsync(string fileName)
    {
        try
        {
            var filePath = Path.Combine(_fileStorageRootPath, fileName);
            return Task.FromResult(File.Exists(filePath));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return Task.FromResult(false);
        }
    }

    public async Task<string> ReadTextFileAsync(string fileName)
    {
        try
        {
            var filePath = Path.Combine(_fileStorageRootPath, fileName);
            if (File.Exists(filePath))
            {
                return await File.ReadAllTextAsync(filePath);
            }
            return "";
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return "";
        }
    }
}