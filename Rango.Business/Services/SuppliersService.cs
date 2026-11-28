using Newtonsoft.Json;
using Rango.Business.Interfaces.Services;
using System.Net;

namespace Rango.Business.Services;

public class SuppliersService : ISupplierServices
{
    public async Task<dynamic> ValidarCEP(string cep)
    {
        // Remove o hífen do CEP, se existir
        cep = cep.Replace("-", "");

        string url = $"https://viacep.com.br/ws/{cep}/json/";
        using HttpClient client = new HttpClient();
        var response = await client.GetAsync(url).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
            return null;

        var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        var jsonDefinition = new
        {
            logradouro = "",
            localidade = ""
        };
        var json = JsonConvert.DeserializeAnonymousType(content, jsonDefinition);
        return json;
    }

    public async Task<dynamic> ConsultaCNPJ(string cnpj)
    {
        var newCnpj = cnpj.Replace("-", "").Replace("/", "").Replace(".", "").Replace(",", "");
        var client = new HttpClient();
        var request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri($"https://receitaws.com.br/v1/cnpj/{newCnpj}"),
            Headers =
            {
                { "Accept", "application/json" },
            },
        };
        using var response = await client.SendAsync(request);
        if (response.StatusCode == (HttpStatusCode)429)
            throw new Exception("A consulta de CNPJ ultrapassou de 3 vezes, aguarde 1 minuto...");

        try
        {
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            if (content.Contains("ERROR"))
                throw new Exception("Não foi possível ver os dados do CNPJ informado");

            var jsonDefinition = new
            {
                fantasia = "",
                logradouro = "",
                uf = "",
                cep = "",
                email = "",
                telefone = ""
            };
            return JsonConvert.DeserializeAnonymousType(content, jsonDefinition);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        return null;
    }
}
