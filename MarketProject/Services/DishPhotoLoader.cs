using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Rango.Business.Interfaces.Services;

namespace Rango.App.Services;

/// <summary>
/// Carrega as fotos dos pratos (por chave do armazenamento) como Bitmap, já reduzidas para o
/// tamanho exibido e em cache de memória. Sem foto, ou se a foto falhar, usa a imagem padrão.
/// </summary>
public static class DishPhotoLoader
{
    private const string DefaultPhoto = "avares://Rango.App/Assets/DefaultFoodBackground.jpg";
    private const string DefaultDashboardPhoto = "avares://Rango.App/Assets/DefaultFoodDashboard_bg.jpg";

    private static IPhotoStorage? _storage;
    private static readonly ConcurrentDictionary<string, Task<Bitmap?>> Cache = new();

    public static void Initialize(IPhotoStorage storage) => _storage = storage;

    public static Bitmap DefaultBitmap(bool dashboard = false)
        => new(AssetLoader.Open(new Uri(dashboard ? DefaultDashboardPhoto : DefaultPhoto)));

    /// <summary>Foto do prato decodificada na largura indicada; a padrão quando não há foto.</summary>
    public static async Task<Bitmap> LoadAsync(string? key, int width, bool dashboard = false)
    {
        if (string.IsNullOrWhiteSpace(key) || _storage is null)
            return DefaultBitmap(dashboard);

        var bitmap = await Cache.GetOrAdd($"{key}@{width}", _ => DecodeAsync(key, width));
        if (bitmap is null)
            Cache.TryRemove($"{key}@{width}", out _);
        return bitmap ?? DefaultBitmap(dashboard);
    }

    /// <summary>Descarta do cache as versões de uma foto (após troca ou exclusão).</summary>
    public static void Invalidate(string? key)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        foreach (var cacheKey in Cache.Keys)
            if (cacheKey.StartsWith(key + "@", StringComparison.Ordinal))
                Cache.TryRemove(cacheKey, out _);
    }

    private static async Task<Bitmap?> DecodeAsync(string key, int width)
    {
        try
        {
            await using var stream = await _storage!.OpenReadAsync(key);
            if (stream is null)
                return null;

            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer);
            buffer.Position = 0;
            return await Task.Run(() => Bitmap.DecodeToWidth(buffer, width, BitmapInterpolationMode.MediumQuality));
        }
        catch (Exception ex)
        {
            Rango.Business.Helpers.ServiceErrors.Friendly(ex, string.Empty);
            return null;
        }
    }

    /// <summary>Pré-visualização de um arquivo local (foto recém-escolhida, ainda não enviada).</summary>
    public static async Task<Bitmap?> LoadLocalPreviewAsync(string filePath, int width)
    {
        try
        {
            await using var file = File.OpenRead(filePath);
            using var buffer = new MemoryStream();
            await file.CopyToAsync(buffer);
            buffer.Position = 0;
            return await Task.Run(() => Bitmap.DecodeToWidth(buffer, width, BitmapInterpolationMode.MediumQuality));
        }
        catch
        {
            return null;
        }
    }
}
