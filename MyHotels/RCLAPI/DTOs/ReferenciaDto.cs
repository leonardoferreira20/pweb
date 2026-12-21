namespace RCLAPI.DTOs;

// Uma referência a outro registo: só o id e o nome (o hotel, a categoria e o modo de um alojamento).
// Igual ao ReferenciaDto da RESTfulAPI (Etapa 4).
public class ReferenciaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
}
