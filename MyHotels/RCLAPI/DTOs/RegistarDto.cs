using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RCLAPI.DTOs;

// O que vai no POST /api/auth/registar, e o modelo do formulário Registar.
// Os dados pedidos são os de um cliente (enunciado, 8.A): NIF obrigatório (RN64), matrícula opcional (RN65)
// e morada obrigatória (RN39). Não há perfil nem estado: a API cria um Cliente Pendente (RN58).
// As validações avisam o cliente no formulário; a API volta a verificar tudo
// (por exemplo, o dígito de controlo do NIF e as regras da palavra-passe).
public class RegistarDto
{
    [Required(ErrorMessage = "Escreva o nome.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Escreva o apelido.")]
    [StringLength(100, ErrorMessage = "O apelido tem no máximo 100 caracteres.")]
    public string Apelido { get; set; } = "";

    [Required(ErrorMessage = "Escreva o email.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escreva a palavra-passe.")]
    [MinLength(6, ErrorMessage = "A palavra-passe tem de ter pelo menos 6 caracteres.")]
    public string Password { get; set; } = "";

    // Só existe no formulário: [JsonIgnore] não a deixa ir para a API.
    [Compare(nameof(Password), ErrorMessage = "As duas palavras-passe não são iguais.")]
    [JsonIgnore]
    public string ConfirmarPassword { get; set; } = "";

    [Required(ErrorMessage = "Escreva o telemóvel.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string Telemovel { get; set; } = "";

    [Required(ErrorMessage = "Escreva o NIF.")]
    [Range(100000000, 999999999, ErrorMessage = "O NIF tem 9 algarismos.")]
    public long? NIF { get; set; }

    // Opcional. Guarda-se sempre em maiúsculas ("aa-00-aa" passa a "AA-00-AA"), como a API pede.
    private string? matricula;
    [RegularExpression(@"^[A-Z0-9]{2}-[A-Z0-9]{2}-[A-Z0-9]{2}$", ErrorMessage = "A matrícula é assim: AA-00-AA.")]
    public string? MatriculaVeiculo
    {
        get => matricula;
        set => matricula = string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();
    }

    // A morada obrigatória (validada pelo componente FormMorada).
    public MoradaDto Morada { get; set; } = new();
}
