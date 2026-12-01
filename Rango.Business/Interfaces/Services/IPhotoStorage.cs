namespace Rango.Business.Interfaces.Services;

/// <summary>
/// Armazenamento das fotos (pratos). No banco fica só a chave retornada pelo upload
/// (ex.: "dishes/3f2a...jpg", cabe no photo_url varchar(80)), nunca o caminho/URL completo.
/// </summary>
public interface IPhotoStorage
{
    /// <summary>Envia o arquivo local e retorna a chave para gravar no banco.</summary>
    Task<string> UploadAsync(string localFilePath, string folder, CancellationToken ct = default);

    /// <summary>Abre a foto pela chave; null se não existir.</summary>
    Task<Stream?> OpenReadAsync(string key, CancellationToken ct = default);

    Task DeleteAsync(string key, CancellationToken ct = default);
}
