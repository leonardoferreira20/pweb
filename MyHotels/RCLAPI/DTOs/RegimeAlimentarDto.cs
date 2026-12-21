namespace RCLAPI.DTOs;

// Um regime alimentar oferecido por um alojamento (Sem refeições, Pequeno-almoço, ...).
// Percentagem: o acréscimo sobre o preço por noite (RN34, RN45). "Sem refeições" tem 0 (RN33).
public class RegimeAlimentarDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public decimal Percentagem { get; set; }
    public string? Icone { get; set; }
    public byte[]? IconeImagem { get; set; }
    public bool Ativo { get; set; }
}
