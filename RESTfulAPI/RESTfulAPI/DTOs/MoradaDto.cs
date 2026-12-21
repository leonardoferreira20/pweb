using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

// Uma morada, como entra e sai da API: a de uma unidade hoteleira (dentro do HotelDto)
// e, desde a Etapa 7, a do cliente (registo e "a minha conta").
// Sem o Id: a morada não é um recurso com endereço próprio na API; só existe dentro de quem a tem.
// As validações (Etapa 7) são as da entidade Morada; só contam quando a morada ENTRA (registo, PUT).
/// <summary>Uma morada.</summary>
public class MoradaDto
{
    /// <summary>Rua, número e andar.</summary>
    /// <example>Avenida do Mar 12</example>
    [Required(ErrorMessage = "A rua é obrigatória.")]
    [StringLength(100, ErrorMessage = "A rua tem no máximo 100 caracteres.")]
    public string Rua { get; set; } = "";

    /// <summary>O código postal, no formato 1234-567.</summary>
    /// <example>3080-000</example>
    [Required(ErrorMessage = "O código postal é obrigatório.")]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal deve estar no formato '1234-567'.")]
    public string CodigoPostal { get; set; } = "";

    /// <summary>A localidade.</summary>
    /// <example>Figueira da Foz</example>
    [Required(ErrorMessage = "A localidade é obrigatória.")]
    [StringLength(100, ErrorMessage = "A localidade tem no máximo 100 caracteres.")]
    public string Localidade { get; set; } = "";

    /// <summary>O distrito.</summary>
    /// <example>Coimbra</example>
    [Required(ErrorMessage = "O distrito é obrigatório.")]
    [StringLength(100, ErrorMessage = "O distrito tem no máximo 100 caracteres.")]
    public string Distrito { get; set; } = "";

    /// <summary>O país.</summary>
    /// <example>Portugal</example>
    [Required(ErrorMessage = "O país é obrigatório.")]
    [StringLength(100, ErrorMessage = "O país tem no máximo 100 caracteres.")]
    public string Pais { get; set; } = "Portugal";
}
