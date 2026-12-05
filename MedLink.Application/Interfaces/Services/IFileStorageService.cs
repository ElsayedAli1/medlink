namespace MedLink.Application.Interfaces.Services;

public interface IFileStorageService
{
    Task<string> SaveAsync(Stream content, string extension);
    Task<Stream?> OpenReadAsync(string storedFileName);
}