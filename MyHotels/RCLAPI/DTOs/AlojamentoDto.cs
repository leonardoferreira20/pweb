namespace RCLAPI.DTOs;

// Um alojamento (tipologia de quarto ou apartamento de um hotel), igual ao AlojamentoDto da RESTfulAPI.
// O hotel, a categoria e o modo vêm como referência (id e nome); os regimes e as características,
// completos (só os ativos: a API já os filtra).
public class AlojamentoDto
{
    // O nome do modo de disponibilização em que se pode reservar (RN26, RN29).
    // Os dois modos são criados pela Gestão de Hotéis: "Listagem" e "Reserva".
    public const string ModoReserva = "Reserva";

    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";

    // Pessoas por unidade (RN09) e unidades que existem desta tipologia (RN08).
    public int Capacidade { get; set; }
    public int NumUnidades { get; set; }

    // Preço por unidade e por noite, com IVA (RN44, RN94), antes do regime alimentar.
    public decimal PrecoNoite { get; set; }

    public bool Ativo { get; set; }

    public ReferenciaDto Hotel { get; set; } = new();
    public ReferenciaDto Categoria { get; set; } = new();
    public ReferenciaDto ModoDisponibilizacao { get; set; } = new();

    public List<RegimeAlimentarDto> Regimes { get; set; } = [];
    public List<CaracteristicaDto> Caracteristicas { get; set; } = [];

    public byte[]? Imagem { get; set; }

    // O regime mais barato que este alojamento oferece. Nem todos oferecem "Sem refeições".
    public RegimeAlimentarDto? RegimeMaisBarato => Regimes.Where(r => r.Ativo).MinBy(r => r.Percentagem);

    // O preço por noite que se anuncia: o mais baixo que se consegue mesmo reservar (RN45, RN73),
    // ou seja, com o regime mais barato.
    public decimal PrecoMinimo => RegimeMaisBarato?.Aplicar(PrecoNoite) ?? PrecoNoite;

    // Só os alojamentos em modo Reserva se podem juntar à lista de reserva (RN28, RN72).
    // Os do modo Listagem aparecem na loja, mas o botão de reservar fica desativado, com o motivo.
    public bool PodeReservar => Ativo && ModoDisponibilizacao.Nome == ModoReserva && NumUnidades > 0;
}
