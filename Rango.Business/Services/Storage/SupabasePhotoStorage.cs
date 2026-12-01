using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Rango.Business.Interfaces.Services;

namespace Rango.Business.Services.Storage;

/// <summary>
/// Fotos no Supabase Storage (API REST). Usa a rota autenticada, então o bucket pode ser privado.
/// Os downloads ficam em cache local para não baixar a mesma foto a cada abertura de tela.
/// </summary>
public class SupabasePhotoStorage : IPhotoStorage
{
    private readonly HttpClient _http;
    private readonly string _bucket;
    private readonly LocalPhotoStorage _cache;

    public SupabasePhotoStorage(HttpClient http, string url, string apiKey, string bucket)
    {
        _http = http;
        _bucket = bucket;
        _http.BaseAddress = new Uri(url.TrimEnd('/') + "/storage/v1/");
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        _http.DefaultRequestHeaders.Add("apikey", apiKey);
        _cache = new LocalPhotoStorage(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Rango", "cache"));
    }

    public async Task<string> UploadAsync(string localFilePath, string folder, CancellationToken ct = default)
    {
        var key = $"{folder}/{Guid.NewGuid():N}{Path.GetExtension(localFilePath).ToLowerInvariant()}";

        await using var file = File.OpenRead(localFilePath);
        using var content = new StreamContent(file);
        content.Headers.ContentType = new MediaTypeHeaderValue(GetContentType(localFilePath));

        using var request = new HttpRequestMessage(HttpMethod.Post, $"object/{_bucket}/{key}") { Content = content };
        request.Headers.Add("x-upsert", "true");

        using var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Falha no upload da foto ({(int)response.StatusCode}): {await response.Content.ReadAsStringAsync(ct)}");
        return key;
    }

    public async Task<Stream?> OpenReadAsync(string key, CancellationToken ct = default)
    {
        var cached = await _cache.OpenReadAsync(key, ct);
        if (cached is not null)
            return cached;

        using var response = await _http.GetAsync($"object/authenticated/{_bucket}/{key}", ct);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest)
            return null;
        response.EnsureSuccessStatusCode();

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        await SaveToCacheAsync(key, bytes, ct);
        return new MemoryStream(bytes);
    }

    public async Task DeleteAsync(string key, CancellationToken ct = default)
    {
        await _cache.DeleteAsync(key, ct);

        var body = $"{{\"prefixes\":[\"{key}\"]}}";
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"object/{_bucket}")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        using var response = await _http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
    }

    private async Task SaveToCacheAsync(string key, byte[] bytes, CancellationToken ct)
    {
        try
        {
            var path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Rango", "cache",
                key.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllBytesAsync(path, bytes, ct);
        }
        catch
        {
        }
    }

    private static string GetContentType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => "image/jpeg"
    };
}
