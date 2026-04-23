namespace PersonDirectory.Core.UseCase.Ports.Driven.Storage;

public interface IImageStorage
{
    /// <summary>Saves an image and returns the relative path stored in the DB.</summary>
    Task<string> SaveAsync(Stream content, string originalFileName, CancellationToken ct = default);

    Task DeleteAsync(string relativePath, CancellationToken ct = default);
}