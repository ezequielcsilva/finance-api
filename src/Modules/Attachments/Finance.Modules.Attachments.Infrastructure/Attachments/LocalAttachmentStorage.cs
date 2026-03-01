using Finance.Modules.Attachments.Application.Attachments;

namespace Finance.Modules.Attachments.Infrastructure.Attachments;

internal sealed class LocalAttachmentStorage : IAttachmentStorage
{
    private readonly string _basePath;

    public LocalAttachmentStorage()
    {
        _basePath = Path.Combine(Path.GetTempPath(), "finance-attachments");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> SaveAsync(Guid tenantId, string ownerType, Guid ownerId, Guid attachmentId, Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        string relativePath = Path.Combine(tenantId.ToString("N"), ownerType, ownerId.ToString("N"), $"{attachmentId:N}_{SanitizeFileName(fileName)}");
        string fullPath = Path.Combine(_basePath, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using FileStream fs = File.Create(fullPath);
        await content.CopyToAsync(fs, cancellationToken);

        return relativePath.Replace(Path.DirectorySeparatorChar, '/');
    }

    public Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        string fullPath = Path.Combine(_basePath, storageKey.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(fullPath))
        {
            return Task.FromResult<Stream?>(null);
        }

        return Task.FromResult<Stream?>(File.OpenRead(fullPath));
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        string fullPath = Path.Combine(_basePath, storageKey.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private static string SanitizeFileName(string fileName)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        foreach (char c in invalid)
        {
            fileName = fileName.Replace(c, '_');
        }

        return fileName.Length > 100 ? fileName[..100] : fileName;
    }
}
