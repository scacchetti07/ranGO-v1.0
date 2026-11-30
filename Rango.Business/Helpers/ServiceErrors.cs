using System.Diagnostics;
using System.Net.Sockets;
using Npgsql;

namespace Rango.Business.Helpers;

/// <summary>
/// Converte exceções em mensagens amigáveis para o usuário. O detalhe técnico vai para o log
/// (%LOCALAPPDATA%\Rango\logs\rango-errors.log e janela Output do Visual Studio).
/// </summary>
public static class ServiceErrors
{
    public static readonly string LogFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Rango", "logs", "rango-errors.log");

    public static string Friendly(Exception ex, string fallback)
    {
        Log(ex);

        // O Postgres respondeu: a conexão funcionou, o erro é do comando (dados, estrutura ou permissão)
        var postgres = Find<PostgresException>(ex);
        if (postgres is not null)
        {
            return postgres.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => "Já existe um cadastro com esses dados.",
                PostgresErrorCodes.ForeignKeyViolation => "Este registro está vinculado a outro cadastro e não pode ser alterado.",
                PostgresErrorCodes.InvalidPassword or PostgresErrorCodes.InvalidAuthorizationSpecification =>
                    "Não foi possível acessar o banco de dados: credenciais inválidas.",
                PostgresErrorCodes.UndefinedTable or PostgresErrorCodes.UndefinedColumn =>
                    "O banco de dados não está com a estrutura esperada pelo sistema.",
                _ => fallback
            };
        }

        // Sem resposta do servidor: rede, DNS, timeout ou SSL
        if (Find<NpgsqlException>(ex) is not null || Find<SocketException>(ex) is not null || Find<TimeoutException>(ex) is not null)
            return "Não foi possível conectar ao banco de dados. Verifique sua conexão e tente novamente.";

        return fallback;
    }

    private static T? Find<T>(Exception? ex) where T : Exception
    {
        for (var current = ex; current is not null; current = current.InnerException)
            if (current is T match)
                return match;
        return null;
    }

    private static void Log(Exception ex)
    {
        var entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex}{Environment.NewLine}{Environment.NewLine}";
        Debug.WriteLine(entry);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogFilePath)!);
            File.AppendAllText(LogFilePath, entry);
        }
        catch
        {
            // O log nunca deve derrubar a operação
        }
    }
}
