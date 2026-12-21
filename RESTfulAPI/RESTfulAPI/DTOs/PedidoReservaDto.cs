using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// O que a app manda para simular ou finalizar uma reserva (Etapa 8, ficha 8 parte C).
// Só ESCOLHAS: os alojamentos, as unidades, o regime e os hóspedes de cada um, e as datas.
// Os preços, os regimes, as campanhas e a disponibilidade vêm sempre da base de dados:
// a API nunca confia num preço que venha da app.

// Uma linha: um alojamento, quantas unidades, que regime e quantas pessoas.
public class LinhaPedidoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Indique o alojamento.")]
    public int AlojamentoId { get; set; }

    // RN69: pode reservar-se mais do que uma unidade do mesmo alojamento.
    [Range(1, 10000, ErrorMessage = "Escolha pelo menos 1 unidade.")]
    public int Quantidade { get; set; } = 1;

    // RN73: um dos regimes oferecidos pelo alojamento.
    [Range(1, int.MaxValue, ErrorMessage = "Escolha o regime alimentar.")]
    public int RegimeAlimentarId { get; set; }

    // RN74: não pode passar a capacidade vezes as unidades (verificado no ReservaService).
    [Range(1, 100000, ErrorMessage = "Indique pelo menos 1 hóspede.")]
    public int NumHospedes { get; set; } = 1;
}

// O pedido de simulação: as datas (iguais para todos os alojamentos, RN70) e as linhas.
public class PedidoReservaDto
{
    // Só conta o dia: a hora é ignorada. A entrada é a primeira noite; a saída, a manhã seguinte à última.
    public DateTime DataEntrada { get; set; }
    public DateTime DataSaida { get; set; }

    [MinLength(1, ErrorMessage = "Escolha pelo menos um alojamento.")]
    [MaxLength(20, ErrorMessage = "Uma reserva tem no máximo 20 alojamentos diferentes.")]
    public List<LinhaPedidoDto> Linhas { get; set; } = [];
}

// Finalizar: o mesmo pedido, mais o método de pagamento e, se quiser, outra morada de faturação.
public class CriarReservaDto : PedidoReservaDto
{
    // RN83: cartão, MB WAY ou Multibanco. Os valores são os do MetodoPagamento (Entities/Pagamento.cs).
    // RN84: só se guarda o método; nenhum dado do cartão ou do telemóvel chega à API.
    [Required(ErrorMessage = "Escolha o método de pagamento.")]
    [AllowedValues("Cartão", "MB WAY", "Multibanco", ErrorMessage = "O método de pagamento tem de ser Cartão, MB WAY ou Multibanco.")]
    public string MetodoPagamento { get; set; } = "";

    // RN41: null → usa a morada do perfil; preenchida → usa esta. Nos dois casos a API grava
    // uma morada NOVA, só desta reserva (a de faturação), que nunca mais muda (RN42, RN43).
    public MoradaDto? MoradaFaturacao { get; set; }
}
