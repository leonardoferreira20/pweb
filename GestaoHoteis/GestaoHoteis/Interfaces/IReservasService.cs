namespace GestaoHoteis.Interfaces;

// O contrato do tratamento das reservas pelos funcionários (Etapa 9; na ficha 8, parte C,
// é o IEncomendasService da Gestão de Loja). São as três mudanças de estado que só a Gestão faz:
//
//   Pendente ──Confirmar──> Confirmada ──Expedir──> Expedida
//      └──────Rejeitar────> Rejeitada
//
// Os três métodos devolvem null se correu bem, ou a frase do erro para mostrar.
public interface IReservasService
{
    // RN78 e RN88: confirma uma reserva pendente e emite a fatura.
    Task<string?> ConfirmarAsync(int id);

    // RN78 e RN80: rejeita uma reserva pendente e reembolsa o pagamento.
    Task<string?> RejeitarAsync(int id);

    // RN79 e RN95: expede os documentos de uma reserva confirmada (envia a fatura ao cliente).
    Task<string?> ExpedirAsync(int id);
}
