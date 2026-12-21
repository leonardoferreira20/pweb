using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// O que chega do GET /api/auth/me: a conta de quem tem a sessão iniciada.
public record ContaDto(string Id, string Email, string? Nome, string? Apelido,
    string? Telemovel, long? NIF, string? MatriculaVeiculo, MoradaDto? Morada,
    string Estado, DateTime DataRegisto, List<string> Roles);

// O que vai no PUT /api/auth/me, e o modelo do formulário "A minha conta".
// Não tem id nem email: a conta alterada é sempre a do token.
public class AtualizarContaDto
{
    [Required(ErrorMessage = "Escreva o nome.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Escreva o apelido.")]
    [StringLength(100, ErrorMessage = "O apelido tem no máximo 100 caracteres.")]
    public string Apelido { get; set; } = "";

    [Required(ErrorMessage = "Escreva o telemóvel.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string Telemovel { get; set; } = "";

    [Required(ErrorMessage = "Escreva o NIF.")]
    [Range(100000000, 999999999, ErrorMessage = "O NIF tem 9 algarismos.")]
    public long? NIF { get; set; }

    private string? matricula;
    [RegularExpression(@"^[A-Z0-9]{2}-[A-Z0-9]{2}-[A-Z0-9]{2}$", ErrorMessage = "A matrícula é assim: AA-00-AA.")]
    public string? MatriculaVeiculo
    {
        get => matricula;
        set => matricula = string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();
    }

    public MoradaDto Morada { get; set; } = new();
}
