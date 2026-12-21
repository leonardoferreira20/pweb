using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// As reservas do cliente (Etapa 8): /api/reservas. Todos os pedidos levam o token (RN67).
public interface IReservasApi
{
    // Os preços e as unidades livres, sem gravar nada.
    Task<ResultadoApi<SimulacaoDto>> SimularAsync(PedidoReservaDto pedido);

    // Paga (simulado) e grava a reserva. Demora uns segundos: o "banco" a responder.
    Task<ResultadoApi<ReservaDto>> CriarAsync(CriarReservaDto dados);

    // O histórico (RN82). estado: null = todas.
    Task<ResultadoApi<List<ReservaResumoDto>>> ListarAsync(string? estado = null);

    Task<ResultadoApi<ReservaDto>> ObterAsync(int id);
}
