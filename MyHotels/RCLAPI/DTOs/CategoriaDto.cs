namespace RCLAPI.DTOs;

// Uma categoria de alojamento (Quarto Duplo, Suite, ...), igual ao CategoriaDto da RESTfulAPI.
// Icone: o nome de um ícone da lista (por exemplo "suite"); IconeImagem: um ícone carregado na Gestão.
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public string? Icone { get; set; }
    public byte[]? IconeImagem { get; set; }
    public bool Ativo { get; set; }
}
