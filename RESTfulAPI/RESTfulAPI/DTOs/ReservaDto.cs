namespace RESTfulAPI.DTOs;

// O que a API devolve sobre reservas (Etapa 8). Records: só dados, sem regras.

// ---------- A simulação (POST /api/reservas/simular) ----------

// Uma linha simulada: o preço calculado e se há unidades livres em todas as noites.
// Problema: null se a linha está pronta a reservar; senão, a frase para mostrar ao cliente.
public record LinhaSimuladaDto(
    int AlojamentoId,
    string Alojamento,
    int Quantidade,
    string Regime,
    int NumHospedes,
    int Disponiveis,
    decimal PrecoMedioNoite,
    decimal Subtotal,
    string? Problema);

// A simulação inteira. PodeReservar: todas as linhas têm unidades livres.
// Campanhas: os nomes das campanhas que mudaram o preço de alguma noite (RN52).
public record SimulacaoDto(
    ReferenciaDto Hotel,
    DateTime DataEntrada,
    DateTime DataSaida,
    int Noites,
    List<LinhaSimuladaDto> Linhas,
    List<string> Campanhas,
    decimal Total,
    bool PodeReservar);

// ---------- A reserva gravada ----------

public record LinhaReservaDto(
    ReferenciaDto Alojamento,
    ReferenciaDto Regime,
    int Quantidade,
    int NumHospedes,
    decimal Subtotal);

// RN86: Pago ou Reembolsado. O valor é sempre o total da reserva (RN85).
public record PagamentoDto(string Metodo, string Estado, DateTime DataPagamento, decimal Valor);

// A fatura só existe depois de a reserva ser confirmada na Gestão de Hotéis (RN88).
public record FaturaDto(int Numero, DateTime DataEmissao, string NomeCliente, long NIFCliente);

public record ReservaDto(
    int Id,
    string Numero,
    DateTime DataCriacao,
    DateTime DataEntrada,
    DateTime DataSaida,
    int Noites,
    string Estado,
    decimal Total,
    ReferenciaDto Hotel,
    MoradaDto MoradaFaturacao,
    List<LinhaReservaDto> Linhas,
    PagamentoDto? Pagamento,
    FaturaDto? Fatura);

// Uma linha da lista "As minhas reservas" (GET /api/reservas): o essencial, sem as linhas.
public record ReservaResumoDto(
    int Id,
    string Numero,
    DateTime DataCriacao,
    DateTime DataEntrada,
    DateTime DataSaida,
    string Hotel,
    int Alojamentos,
    string Estado,
    decimal Total);
