using MedLink.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace MedLink.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _root;

    public LocalFileStorageService(IConfiguration configuration)
    {
        var path = configuration["Storage:Path"] ?? "MedicalFiles";
        _root = Path.GetFullPath(path);
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(Stream content, string extension)
    {
        var fileName = $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(_root, fileName);

        await using var target = File.Create(fullPath);
        await content.CopyToAsync(target);

        return fileName;
    }

    public Task<Stream?> OpenReadAsync(string storedFileName)
    {
        // نمنع أي محاولة للخروج برا الفولدر
        var safeName = Path.GetFileName(storedFileName);
        var fullPath = Path.Combine(_root, safeName);

        if (!File.Exists(fullPath))
            return Task.FromResult<Stream?>(null);

        return Task.FromResult<Stream?>(File.OpenRead(fullPath));
    }
}