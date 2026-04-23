using PersonDirectory.Core.Exceptions;
using PersonDirectory.Core.UseCase.Ports.Driven.Storage;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Storage;

public sealed class LocalImageStorage : IImageStorage
{
    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    private readonly string _root;
    public LocalImageStorage(string root)
    {
        _root = root;
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(Stream content, string originalFileName, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(originalFileName);
        if (string.IsNullOrEmpty(ext) || !Allowed.Contains(ext))
            throw new DomainException("Image.Invalid");

        var name = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(_root, name);
        await using var fs = File.Create(fullPath);
        await content.CopyToAsync(fs, ct);
        return Path.Combine("images", name).Replace('\\', '/');
    }

    public Task DeleteAsync(string relativePath, CancellationToken ct = default)
    {
        var rooted = Path.Combine(_root, Path.GetFileName(relativePath));
        if (File.Exists(rooted)) File.Delete(rooted);
        return Task.CompletedTask;
    }
}
