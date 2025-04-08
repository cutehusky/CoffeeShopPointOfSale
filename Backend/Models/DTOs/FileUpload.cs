namespace Backend.Models.DTOs;

public class FileUpload
{
    public required Guid Id { get; set; }
    public required string Path { get; set; }
    public required IFormFile File { get; set; }
}