using Rango.Business.Interfaces.Services;

namespace Rango.Business.Services.Storage;

/// <summary>Fotos em %LOCALAPPDATA%\Rango\photos. Usado quando o Supabase Storage não está configurado.</summary>
public class LocalPhotoStorage : IPhotoStorage
{
    private readonly string _root;

    public LocalPhotoStorage(string? root = null)
    {
        _root = root ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Rango", "photos");
    }

    public async Task<string> UploadAsync(string localFilePath, string folder, CancellationToken ct = default)
    {
        var key = $"{folder}/{Guid.NewGuid():N}{Path.GetExtension(localFilePath).ToLowerInvariant()}";
        var destination = ToPath(key);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);

        await using var source = File.OpenRead(localFilePath);
        await using var target = File.Create(destination);
        await source.CopyToAsync(target, ct);
        return key;
    }

    public Task<Stream?> OpenReadAsync(string key, CancellationToken ct = default)
    {
        var path = ToPath(key);
        return Task.FromResult<Stream?>(File.Exists(path) ? File.OpenRead(path) : null);
    }

    public Task DeleteAsync(string key, CancellationToken ct = default)
    {
        var path = ToPath(key);
        if (File.Exists(path))
            File.Delete(path);
        return Task.CompletedTask;
    }

    private string ToPath(string key)
    {
        var path = Path.GetFullPath(Path.Combine(_root, key.Replace('/', Path.DirectorySeparatorChar)));
        if (!path.StartsWith(Path.GetFullPath(_root), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Chave de foto inválida.");
        return path;
    }
}
