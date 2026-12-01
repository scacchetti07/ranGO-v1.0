using System;
using System.IO;
using SkiaSharp;

namespace Rango.App.Helpers;

/// <summary>
/// Prepara a foto do prato antes do upload: corrige a rotação de fotos de celular (EXIF),
/// limita o maior lado e converte para JPEG. Uma foto de 5 MB costuma cair para ~150 KB.
/// </summary>
internal static class ImageOptimizer
{
    public const long MaxSourceBytes = 15 * 1024 * 1024;
    private const int MaxSide = 1024;
    private const int JpegQuality = 85;

    /// <summary>Gera uma cópia otimizada em uma pasta temporária e retorna o caminho do arquivo.</summary>
    public static string CreateOptimizedJpeg(string sourcePath)
    {
        var info = new FileInfo(sourcePath);
        if (!info.Exists)
            throw new FileNotFoundException("A imagem selecionada não foi encontrada.", sourcePath);
        if (info.Length > MaxSourceBytes)
            throw new InvalidOperationException("A imagem é muito grande. Escolha um arquivo de até 15 MB.");

        using var codec = SKCodec.Create(sourcePath)
            ?? throw new InvalidOperationException("O arquivo selecionado não é uma imagem válida.");
        using var original = SKBitmap.Decode(codec)
            ?? throw new InvalidOperationException("Não foi possível ler a imagem selecionada.");

        var origin = codec.EncodedOrigin;
        var rotated = origin is SKEncodedOrigin.RightTop or SKEncodedOrigin.LeftBottom
            or SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightBottom;

        int srcWidth = rotated ? original.Height : original.Width;
        int srcHeight = rotated ? original.Width : original.Height;
        var scale = Math.Min(1f, (float)MaxSide / Math.Max(srcWidth, srcHeight));
        int width = Math.Max(1, (int)Math.Round(srcWidth * scale));
        int height = Math.Max(1, (int)Math.Round(srcHeight * scale));

        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.White);

        ApplyOrientation(canvas, origin, width, height);
        var dest = rotated ? new SKRect(0, 0, height, width) : new SKRect(0, 0, width, height);
        using (var image = SKImage.FromBitmap(original))
            canvas.DrawImage(image, dest, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

        using var snapshot = surface.Snapshot();
        using var data = snapshot.Encode(SKEncodedImageFormat.Jpeg, JpegQuality);

        var folder = Path.Combine(Path.GetTempPath(), "Rango");
        Directory.CreateDirectory(folder);
        var output = Path.Combine(folder, $"{Guid.NewGuid():N}.jpg");
        using (var file = File.Create(output))
            data.SaveTo(file);
        return output;
    }

    private static void ApplyOrientation(SKCanvas canvas, SKEncodedOrigin origin, int width, int height)
    {
        switch (origin)
        {
            case SKEncodedOrigin.TopRight:
                canvas.Scale(-1, 1, width / 2f, 0);
                break;
            case SKEncodedOrigin.BottomRight:
                canvas.RotateDegrees(180, width / 2f, height / 2f);
                break;
            case SKEncodedOrigin.BottomLeft:
                canvas.Scale(1, -1, 0, height / 2f);
                break;
            case SKEncodedOrigin.LeftTop:
                canvas.RotateDegrees(90);
                canvas.Scale(1, -1);
                break;
            case SKEncodedOrigin.RightTop:
                canvas.Translate(width, 0);
                canvas.RotateDegrees(90);
                break;
            case SKEncodedOrigin.RightBottom:
                canvas.Translate(width, height);
                canvas.RotateDegrees(90);
                canvas.Scale(-1, 1);
                break;
            case SKEncodedOrigin.LeftBottom:
                canvas.Translate(0, height);
                canvas.RotateDegrees(-90);
                break;
        }
    }
}
