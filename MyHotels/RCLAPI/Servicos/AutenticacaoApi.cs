using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Sem ISessaoUtilizador (como os serviços do catálogo): estes pedidos não levam token.
// E não podia levar: a sessão usa esta classe para renovar, e se esta classe usasse a sessão,
// cada uma precisava da outra para ser criada (uma dependência circular).
public class AutenticacaoApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IAutenticacaoApi
{
    // O perfil dos clientes, com o nome que a Gestão de Hotéis lhe dá.
    public const string PerfilCliente = "Cliente";

    public async Task<ResultadoApi> RegistarAsync(RegistarDto dados) =>
        await PostAsync<object>("api/auth/registar", dados);

    public async Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados)
    {
        var resultado = await PostAsync<SessaoDto>("api/auth/entrar", dados);
        if (!resultado.Sucesso)
            return resultado;

        // RN59: os clientes usam só a aplicação frontend; funcionários e administradores, só a Gestão de Hotéis.
        // A API dá tokens a qualquer conta Ativa (um administrador precisa deles para testar o catálogo no Swagger),
        // por isso é aqui, na app dos clientes, que se recusa quem não é Cliente.
        // Fecha-se logo a sessão que a API abriu, para o refresh token não ficar a valer.
        var sessao = resultado.Dados!;
        if (!sessao.Utilizador.Roles.Contains(PerfilCliente))
        {
            await SairAsync(sessao.RefreshToken);
            return ResultadoApi<SessaoDto>.Falha(MensagensErro.ContaNaoCliente, MensagensErro.Traduzir(MensagensErro.ContaNaoCliente));
        }

        return resultado;
    }

    // O corpo é { "refreshToken": "..." }: um objeto anónimo chega.
    public Task<ResultadoApi<SessaoDto>> RenovarAsync(string refreshToken) =>
        PostAsync<SessaoDto>("api/auth/renovar", new { refreshToken });

    public async Task<ResultadoApi> SairAsync(string refreshToken) =>
        await PostAsync<object>("api/auth/sair", new { refreshToken });
}
