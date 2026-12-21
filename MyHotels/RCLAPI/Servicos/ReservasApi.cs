using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Como o ContaApi: com ISessaoUtilizador, o ApiClienteBase junta o token e renova-o se for preciso.
public class ReservasApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IReservasApi
{
    public Task<ResultadoApi<SimulacaoDto>> SimularAsync(PedidoReservaDto pedido) =>
        PostAsync<SimulacaoDto>("api/reservas/simular", pedido);

    public Task<ResultadoApi<ReservaDto>> CriarAsync(CriarReservaDto dados) =>
        PostAsync<ReservaDto>("api/reservas", dados);

    // Uri.EscapeDataString: o estado vai no endereço (?estado=...), e assim um espaço ou um acento não o estragam.
    public Task<ResultadoApi<List<ReservaResumoDto>>> ListarAsync(string? estado = null) =>
        GetAsync<List<ReservaResumoDto>>(string.IsNullOrEmpty(estado)
            ? "api/reservas"
            : $"api/reservas?estado={Uri.EscapeDataString(estado)}");

    public Task<ResultadoApi<ReservaDto>> ObterAsync(int id) =>
        GetAsync<ReservaDto>($"api/reservas/{id}");
}
