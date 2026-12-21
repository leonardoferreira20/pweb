using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public class AlojamentosApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IAlojamentosApi
{
    public Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync(FiltroAlojamentos? filtro = null)
    {
        // Só se põem no endereço os filtros que vierem (os nomes são os do AlojamentosController).
        // Uri.EscapeDataString: "Funchal Atlântico" → "Funchal%20Atl%C3%A2ntico".
        var filtros = new List<string>();
        if (filtro?.HotelId is int hotel) filtros.Add($"hotelId={hotel}");
        if (filtro?.CategoriaId is int categoria) filtros.Add($"categoriaId={categoria}");
        if (filtro?.Estrelas is int estrelas) filtros.Add($"estrelas={estrelas}");
        if (!string.IsNullOrWhiteSpace(filtro?.Localidade)) filtros.Add($"localidade={Uri.EscapeDataString(filtro.Localidade)}");
        if (!string.IsNullOrWhiteSpace(filtro?.Pesquisa)) filtros.Add($"pesquisa={Uri.EscapeDataString(filtro.Pesquisa)}");

        var endereco = filtros.Count == 0 ? "api/alojamentos" : "api/alojamentos?" + string.Join("&", filtros);
        return GetAsync<List<AlojamentoDto>>(endereco);
    }

    public Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id) =>
        GetAsync<AlojamentoDto>($"api/alojamentos/{id}");
}
