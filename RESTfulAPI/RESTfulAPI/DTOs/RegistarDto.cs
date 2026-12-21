using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Data;

namespace RESTfulAPI.DTOs;

// O que entra no POST /api/auth/registar: um cliente novo do MyHotels.
// Não traz perfil nem estado: quem decide é a API (Cliente, Pendente: RN58). Se viessem do cliente,
// bastava mandar "role": "Administrador" para ficar administrador.
// Os campos são os que o enunciado pede para um cliente: NIF obrigatório (RN64), matrícula opcional (RN65)
// e morada obrigatória (RN39). As regras da palavra-passe (maiúscula, algarismo, símbolo...) são as do
// Identity: verifica-as o UserManager, no AuthService.
/// <summary>O que se envia no POST /api/auth/registar.</summary>
public class RegistarDto
{
    /// <summary>Nome próprio.</summary>
    /// <example>Ana</example>
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome tem no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    /// <summary>Apelido.</summary>
    /// <example>Silva</example>
    [Required(ErrorMessage = "O apelido é obrigatório.")]
    [StringLength(100, ErrorMessage = "O apelido tem no máximo 100 caracteres.")]
    public string Apelido { get; set; } = "";

    /// <summary>O email, que é também o nome de utilizador.</summary>
    /// <example>ana.silva@exemplo.pt</example>
    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    /// <summary>A palavra-passe: pelo menos 6 caracteres, com maiúscula, minúscula, algarismo e símbolo.</summary>
    /// <example>Ferias.2026</example>
    [Required(ErrorMessage = "A palavra-passe é obrigatória.")]
    public string Password { get; set; } = "";

    /// <summary>Telemóvel português: 9 algarismos, a começar por 9.</summary>
    /// <example>912345678</example>
    [Required(ErrorMessage = "O telemóvel é obrigatório.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O número de telemóvel deve ter 9 dígitos e começar com '9'.")]
    public string Telemovel { get; set; } = "";

    // O mesmo atributo de validação do ApplicationUser (módulo 11). Sem NIF, diz "O NIF é obrigatório."
    /// <summary>NIF português: obrigatório para um cliente (RN64), 9 algarismos, com dígito de controlo.</summary>
    /// <example>123456789</example>
    [validarNIF(ErrorMessage = "O NIF é inválido.")]
    public long? NIF { get; set; }

    // Opcional (RN65). O mesmo formato do ApplicationUser.
    /// <summary>Matrícula do veículo, opcional, no formato AA-00-AA.</summary>
    /// <example>AA-00-AA</example>
    [StringLength(8)]
    [RegularExpression(@"^[A-Z0-9]{2}-[A-Z0-9]{2}-[A-Z0-9]{2}$", ErrorMessage = "A matrícula deve estar no formato 'AA-00-AA'.")]
    public string? MatriculaVeiculo { get; set; }

    // [Required] num objeto: o JSON tem de trazer "morada": { ... }. Os campos lá dentro
    // são validados pelos atributos do MoradaDto.
    /// <summary>A morada (obrigatória para um cliente, RN39).</summary>
    [Required(ErrorMessage = "A morada é obrigatória.")]
    public MoradaDto? Morada { get; set; }
}
