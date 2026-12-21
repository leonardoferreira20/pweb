namespace RCLAPI.DTOs;

// A morada de uma unidade hoteleira, como a API a manda.
public class MoradaDto
{
    public string Rua { get; set; } = "";
    public string CodigoPostal { get; set; } = "";
    public string Localidade { get; set; } = "";
    public string Distrito { get; set; } = "";
    public string Pais { get; set; } = "";
}
