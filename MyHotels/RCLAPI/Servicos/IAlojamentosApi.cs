using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Os filtros da listagem de alojamentos (RN19: por unidade, categoria, estrelas e localização).
// Todos opcionais: só os que vierem preenchidos vão para o endereço.
// record: uma classe só com dados, criada numa linha.
public record FiltroAlojamentos(int? HotelId = null, int? CategoriaId = null, int? Estrelas = null,
                                string? Localidade = null, string? Pesquisa = null);

// Os alojamentos (só os ativos, de unidades ativas: RN04, RN11).
public interface IAlojamentosApi
{
    Task<ResultadoApi<List<AlojamentoDto>>> ObterTodosAsync(FiltroAlojamentos? filtro = null);
    Task<ResultadoApi<AlojamentoDto>> ObterAsync(int id);
}
