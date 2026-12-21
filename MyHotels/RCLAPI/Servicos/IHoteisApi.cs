using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// As unidades hoteleiras, vistas pela API (só as ativas: RN04).
// As páginas pedem esta interface; quem a implementa é a HoteisApi (registada no Program.cs e no MauiProgram.cs).
public interface IHoteisApi
{
    Task<ResultadoApi<List<HotelDto>>> ObterTodosAsync();
    Task<ResultadoApi<HotelDto>> ObterAsync(int id);

    // Os alojamentos ativos de uma unidade (GET api/hoteis/{id}/alojamentos).
    Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync(int id);
}
