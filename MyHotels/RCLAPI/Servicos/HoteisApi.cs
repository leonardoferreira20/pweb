using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Construtor primário: (IHttpClientFactory fabrica) é recebido e passado logo à ApiClienteBase.
public class HoteisApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IHoteisApi
{
    public Task<ResultadoApi<List<HotelDto>>> ObterTodosAsync() =>
        GetAsync<List<HotelDto>>("api/hoteis");

    public Task<ResultadoApi<HotelDto>> ObterAsync(int id) =>
        GetAsync<HotelDto>($"api/hoteis/{id}");

    public Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync(int id) =>
        GetAsync<List<AlojamentoDto>>($"api/hoteis/{id}/alojamentos");
}
