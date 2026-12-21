using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public class CategoriasApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), ICategoriasApi
{
    public Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync() =>
        GetAsync<List<CategoriaDto>>("api/categorias");

    public Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync(int id) =>
        GetAsync<List<AlojamentoDto>>($"api/categorias/{id}/alojamentos");
}
