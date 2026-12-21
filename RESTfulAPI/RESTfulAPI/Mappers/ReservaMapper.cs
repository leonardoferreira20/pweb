using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Converte a entidade Reserva nos DTOs de saída (Etapa 8).
// Precisa da reserva com tudo carregado (os Include do ReservaService.Completa).
public static class ReservaMapper
{
    // O número que o cliente vê: R-2026-000042 (o ano da reserva e o Id com seis dígitos).
    // Não é uma coluna: calcula-se sempre do Id, que é único.
    public static string Numero(int id, DateTime dataCriacao) => $"R-{dataCriacao:yyyy}-{id:D6}";

    // As datas guardadas em UTC voltam da base de dados com Kind "Unspecified":
    // marcá-las como UTC faz o JSON levar o "Z" no fim, e a app converte-as para a hora local.
    public static DateTime Utc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc);

    public static ReservaDto ToDto(this Reserva r) => new(
        r.Id,
        Numero(r.Id, r.DataCriacao),
        Utc(r.DataCriacao),
        r.DataEntrada.Date,
        r.DataSaida.Date,
        (r.DataSaida.Date - r.DataEntrada.Date).Days,
        r.Estado,
        r.Total,
        new ReferenciaDto { Id = r.hotel.Id, Nome = r.hotel.Nome ?? "" },
        r.moradaFaturacao.ToDto(),
        r.linhas
            .OrderBy(l => l.Id)
            .Select(l => new LinhaReservaDto(
                new ReferenciaDto { Id = l.alojamento.Id, Nome = l.alojamento.Nome ?? "" },
                new ReferenciaDto { Id = l.regimeAlimentar.Id, Nome = l.regimeAlimentar.Nome ?? "" },
                l.Quantidade,
                l.NumHospedes,
                l.Subtotal))
            .ToList(),
        r.pagamento is null ? null : new PagamentoDto(r.pagamento.Metodo ?? "", r.pagamento.Estado, Utc(r.pagamento.DataPagamento), r.Total),
        r.fatura is null ? null : new FaturaDto(r.fatura.Numero, Utc(r.fatura.DataEmissao), r.fatura.NomeCliente ?? "", r.fatura.NIFCliente));
}
