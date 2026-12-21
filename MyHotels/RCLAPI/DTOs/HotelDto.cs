namespace RCLAPI.DTOs;

// Uma unidade hoteleira (hotel ou aparthotel), igual ao HotelDto da RESTfulAPI.
// A imagem vem em Base64 no JSON; o .NET converte-a sozinho para byte[].
public class HotelDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    // "Hotel" ou "Aparthotel" (RN02).
    public string Tipo { get; set; } = "";

    public int Estrelas { get; set; }
    public string Descricao { get; set; } = "";
    public bool Ativo { get; set; }
    public MoradaDto Morada { get; set; } = new();
    public byte[]? Imagem { get; set; }
}
