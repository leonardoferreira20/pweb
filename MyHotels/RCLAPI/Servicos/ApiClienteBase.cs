using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RCLAPI.Servicos;

// A base de todos os serviços que falam com a RESTfulAPI (HoteisApi, AlojamentosApi, ...).
// Faz o pedido, e transforma QUALQUER resposta num ResultadoApi:
//   2xx                → Ok, com os dados lidos do JSON;
//   4xx/5xx            → Falha, com o "codigo" e o "detail" do ProblemDetails da API (Etapa 4);
//   sem ligação        → Falha SEM_LIGACAO;
//   demorou demasiado  → Falha SEM_RESPOSTA.
// Assim, nenhuma exceção chega às páginas.
// abstract: não se usa sozinha; os serviços herdam dela.
public abstract class ApiClienteBase(IHttpClientFactory fabrica)
{
    // GET: devolve os dados (T) lidos do JSON da resposta.
    protected Task<ResultadoApi<T>> GetAsync<T>(string endereco) =>
        EnviarAsync<T>(new HttpRequestMessage(HttpMethod.Get, endereco));

    // O coração da classe: envia um pedido e traduz a resposta.
    // Na Etapa 7 é aqui que se acrescenta o token (Authorization: Bearer ...), uma vez para todos os serviços.
    protected async Task<ResultadoApi<T>> EnviarAsync<T>(HttpRequestMessage pedido)
    {
        // O HttpClient com o endereço da API e o header do Dev Tunnel (registado no Program.cs / MauiProgram.cs).
        var http = fabrica.CreateClient(AppConfig.ApiClientName);

        try
        {
            using var resposta = await http.SendAsync(pedido);

            if (!resposta.IsSuccessStatusCode)
                return await FalhaDaRespostaAsync<T>(resposta);

            // 204 No Content: correu bem, mas não há corpo para ler.
            if (resposta.StatusCode == HttpStatusCode.NoContent)
                return ResultadoApi<T>.Ok(default!);

            // ReadFromJsonAsync: lê o JSON para um T. Usa as regras da Web: "nome" no JSON → Nome no C#.
            var dados = await resposta.Content.ReadFromJsonAsync<T>();
            return ResultadoApi<T>.Ok(dados!);
        }
        catch (HttpRequestException)
        {
            // Não chegou resposta nenhuma: API parada, endereço errado, sem internet, túnel em baixo.
            return Falha<T>(MensagensErro.SemLigacao);
        }
        catch (TaskCanceledException)
        {
            // Passou o tempo máximo (Timeout do HttpClient) sem resposta.
            return Falha<T>(MensagensErro.SemResposta);
        }
        catch (JsonException)
        {
            // Chegou uma resposta, mas o JSON não é o que esperávamos.
            return Falha<T>(MensagensErro.RespostaInvalida);
        }
    }

    // Uma resposta de erro da API: lê o ProblemDetails e fica com o "codigo" e o "detail".
    private static async Task<ResultadoApi<T>> FalhaDaRespostaAsync<T>(HttpResponseMessage resposta)
    {
        ErroDaApi? erro = null;
        try
        {
            erro = await resposta.Content.ReadFromJsonAsync<ErroDaApi>();
        }
        catch (Exception)
        {
            // O corpo não era um ProblemDetails (por exemplo, a página de erro do Dev Tunnel).
        }

        // Sem "codigo" (não era a nossa API a responder): um código a partir do status.
        var codigo = erro?.Codigo ?? CodigoDoStatus(resposta.StatusCode);
        return ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo, erro?.Detail));
    }

    private static ResultadoApi<T> Falha<T>(string codigo) =>
        ResultadoApi<T>.Falha(codigo, MensagensErro.Traduzir(codigo));

    private static string CodigoDoStatus(HttpStatusCode status) => status switch
    {
        HttpStatusCode.Unauthorized => "NAO_AUTENTICADO",
        HttpStatusCode.Forbidden => "SEM_PERMISSAO",
        HttpStatusCode.NotFound => "NAO_ENCONTRADO",
        >= HttpStatusCode.InternalServerError => "ERRO_INTERNO",
        _ => MensagensErro.RespostaInvalida
    };

    // Os campos do ProblemDetails da API (Etapa 4) que nos interessam.
    private class ErroDaApi
    {
        public string? Codigo { get; set; }
        public string? Detail { get; set; }
    }
}
