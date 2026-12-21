using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// As categorias de alojamento (só as ativas: RN17).
public interface ICategoriasApi
{
    Task<ResultadoApi<List<CategoriaDto>>> ObterTodasAsync();

    // Os alojamentos ativos de uma categoria (GET api/categorias/{id}/alojamentos).
    Task<ResultadoApi<List<AlojamentoDto>>> ObterAlojamentosAsync(int id);
}
