using RESTfulAPI.DTOs;

namespace RESTfulAPI.Services;

// As reservas dos clientes (Etapa 8, ficha 8 parte C).
// O cliente vem sempre do token (utilizadorId = claim "sub"), nunca do pedido.
public interface IReservaService
{
    // Calcula preços e disponibilidade sem gravar nada (o resumo da página Finalizar reserva).
    Task<Resultado<SimulacaoDto>> SimularAsync(PedidoReservaDto pedido);

    // Paga (simulado) e grava a reserva no estado Pendente (RN77, RN83).
    Task<Resultado<ReservaDto>> CriarAsync(string utilizadorId, CriarReservaDto dados);

    // O histórico do cliente (RN82), as mais recentes primeiro. estado: null = todas.
    Task<List<ReservaResumoDto>> ListarAsync(string utilizadorId, string? estado);

    // Uma reserva do cliente, com as linhas, a morada, o pagamento e a fatura.
    Task<Resultado<ReservaDto>> ObterAsync(string utilizadorId, int id);
}
