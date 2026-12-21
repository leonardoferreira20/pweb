using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// Uma morada, como vem e vai para a API: a de uma unidade hoteleira (Etapa 6) e,
// desde a Etapa 7, a do cliente (registo e "a minha conta").
// É também o modelo do componente FormMorada: as validações avisam junto a cada campo.
// As regras são as da API (e da entidade Morada); a API volta a verificar tudo.
// class com { get; set; } (e não record): os campos do formulário escrevem nas propriedades.
public class MoradaDto
{
    [Required(ErrorMessage = "Escreva a rua e o número.")]
    [StringLength(100, ErrorMessage = "A rua tem no máximo 100 caracteres.")]
    public string Rua { get; set; } = "";

    [Required(ErrorMessage = "Escreva o código postal.")]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal é assim: 3000-123.")]
    public string CodigoPostal { get; set; } = "";

    [Required(ErrorMessage = "Escreva a localidade.")]
    [StringLength(100, ErrorMessage = "A localidade tem no máximo 100 caracteres.")]
    public string Localidade { get; set; } = "";

    [Required(ErrorMessage = "Escreva o distrito.")]
    [StringLength(100, ErrorMessage = "O distrito tem no máximo 100 caracteres.")]
    public string Distrito { get; set; } = "";

    [Required(ErrorMessage = "Escreva o país.")]
    [StringLength(100, ErrorMessage = "O país tem no máximo 100 caracteres.")]
    public string Pais { get; set; } = "Portugal";
}
