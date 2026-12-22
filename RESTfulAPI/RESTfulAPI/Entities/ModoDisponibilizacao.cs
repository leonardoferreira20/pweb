using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// A forma como um alojamento é disponibilizado: só em Listagem (aparece mas não se reserva)
// ou para Reserva. Cada objeto desta classe corresponde a uma linha da tabela ModosDisponibilizacao.
// Igual à classe da Gestão de Hotéis (Etapa 3), sem o [JsonIgnore]: na API quem vai para JSON são os DTOs.
public class ModoDisponibilizacao
{
    // Os dois modos que a aplicação conhece pelo nome (RN26). A API decide se um alojamento se pode
    // reservar comparando o nome do modo com "Reserva": mudar-lhe o nome parava todas as reservas.
    public const string Reserva = "Reserva";
    public const string Listagem = "Listagem";

    // Um modo da aplicação não muda de nome nem se apaga (a descrição pode mudar).
    public static bool EDaAplicacao(string? nome) => nome is Reserva or Listagem;

    // Chave primária, atribuída pela base de dados.
    public int Id { get; set; }

    // Nome do modo: obrigatório, até 100 caracteres.
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string? Nome { get; set; }

    // Descrição, opcional, até 200 caracteres.
    [StringLength(200)]
    public string? Descricao { get; set; }

    // Navegação de coleção: os alojamentos com este modo. Não cria colunas.
    public ICollection<Alojamento>? alojamentos { get; set; }
}
