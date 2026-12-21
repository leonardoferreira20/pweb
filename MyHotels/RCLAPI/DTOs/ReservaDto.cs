namespace RCLAPI.DTOs;

// As reservas (Etapa 8, ficha 8 parte C): campo a campo iguais ao JSON da RESTfulAPI.

// ---------- O que a app envia ----------

// Uma linha: o alojamento, as unidades, o regime e os hóspedes. Só escolhas: os preços vêm da API.
public class LinhaPedidoDto
{
    public int AlojamentoId { get; set; }
    public int Quantidade { get; set; } = 1;
    public int RegimeAlimentarId { get; set; }
    public int NumHospedes { get; set; } = 1;
}

// POST /api/reservas/simular. As datas são dias (a hora não conta).
public class PedidoReservaDto
{
    public DateTime DataEntrada { get; set; }
    public DateTime DataSaida { get; set; }
    public List<LinhaPedidoDto> Linhas { get; set; } = [];
}

// POST /api/reservas: o pedido, mais o pagamento e (se for outra) a morada de faturação.
public class CriarReservaDto : PedidoReservaDto
{
    public string MetodoPagamento { get; set; } = "";

    // null → a API usa a morada do perfil (RN41).
    public MoradaDto? MoradaFaturacao { get; set; }
}

// Os métodos de pagamento (RN83), com os valores que a API aceita.
public static class MetodosPagamento
{
    public const string Cartao = "Cartão";
    public const string MBWay = "MB WAY";
    public const string Multibanco = "Multibanco";

    public static readonly string[] Todos = [Cartao, MBWay, Multibanco];
}

// ---------- O que a API devolve ----------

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

public record SimulacaoDto(
    ReferenciaDto Hotel,
    DateTime DataEntrada,
    DateTime DataSaida,
    int Noites,
    List<LinhaSimuladaDto> Linhas,
    List<string> Campanhas,
    decimal Total,
    bool PodeReservar);

public record LinhaReservaDto(ReferenciaDto Alojamento, ReferenciaDto Regime, int Quantidade, int NumHospedes, decimal Subtotal);

public record PagamentoDto(string Metodo, string Estado, DateTime DataPagamento, decimal Valor);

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

// Os estados de uma reserva (RN76) e o que cada um quer dizer para o cliente.
public static class EstadosReserva
{
    public const string Pendente = "Pendente";
    public const string Confirmada = "Confirmada";
    public const string Rejeitada = "Rejeitada";
    public const string Expedida = "Expedida";

    public static readonly string[] Todos = [Pendente, Confirmada, Rejeitada, Expedida];

    // A frase que acompanha o estado no detalhe da reserva.
    public static string Explicacao(string estado) => estado switch
    {
        Pendente => "Paga. Aguarda a confirmação do MyHotels.",
        Confirmada => "Confirmada pelo MyHotels. A fatura foi emitida.",
        Rejeitada => "Não foi possível aceitar esta reserva. O pagamento foi reembolsado.",
        Expedida => "Confirmada, e os documentos da reserva foram enviados.",
        _ => ""
    };
}
