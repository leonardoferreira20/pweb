namespace RCLAPI.DTOs;

// Uma característica (comodidade) de um alojamento: Wi-Fi, Varanda, Vista mar, ... (RN20).
public class CaracteristicaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Icone { get; set; }
    public byte[]? IconeImagem { get; set; }
    public bool Ativo { get; set; }
}
