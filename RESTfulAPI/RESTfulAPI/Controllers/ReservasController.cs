using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.DTOs;
using RESTfulAPI.Services;

namespace RESTfulAPI.Controllers;

// Os endpoints de /api/reservas (Etapa 8, ficha 8 parte C).
// [Authorize(Roles = Cliente)] na classe: todos exigem um token de cliente (RN67).
// Um funcionário ou o administrador recebem 403 SEM_PERMISSAO: as reservas deles
// tratam-se na Gestão de Hotéis (RN59). O cliente vem sempre do token (UtilizadorId).
/// <summary>As reservas do cliente: simular, finalizar (com pagamento simulado) e consultar.</summary>
[ApiController]
[Route("api/reservas")]
[Authorize(Roles = Perfis.Cliente)]
public class ReservasController(IReservaService service) : ApiControllerBase
{
    // POST /api/reservas/simular → 200 com os preços e as unidades livres. Não grava nada.
    /// <summary>Calcula o preço e a disponibilidade de uma reserva, sem a gravar.</summary>
    /// <response code="200">A simulação. podeReservar = false quando alguma linha não tem unidades livres (ver "problema").</response>
    /// <response code="400">DATA_ENTRADA_PASSADA, DATAS_INVALIDAS, ESTADIA_DEMASIADO_LONGA, ALOJAMENTO_REPETIDO, UNIDADES_DIFERENTES, QUANTIDADE_INVALIDA, REGIME_NAO_OFERECIDO, HOSPEDES_EXCEDEM_CAPACIDADE ou DADOS_INVALIDOS.</response>
    /// <response code="404">ALOJAMENTO_NAO_ENCONTRADO.</response>
    /// <response code="409">ALOJAMENTO_NAO_RESERVAVEL.</response>
    [HttpPost("simular")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SimulacaoDto>> Simular(PedidoReservaDto pedido)
    {
        var r = await service.SimularAsync(pedido);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }

    // POST /api/reservas → 201 com a reserva (Pendente, paga).
    /// <summary>Finaliza a reserva: paga (simulado, demora 2 segundos) e grava-a no estado Pendente.</summary>
    /// <response code="201">A reserva criada, com o pagamento.</response>
    /// <response code="400">Os erros da simulação, MORADA_EM_FALTA ou NIF_EM_FALTA.</response>
    /// <response code="409">SEM_DISPONIBILIDADE (nada foi cobrado) ou ALOJAMENTO_NAO_RESERVAVEL.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaDto>> Criar(CriarReservaDto dados)
    {
        var r = await service.CriarAsync(UtilizadorId, dados);
        if (!r.Sucesso) return Erro(r);
        return CreatedAtAction(nameof(Obter), new { id = r.Valor!.Id }, r.Valor);
    }

    // GET /api/reservas?estado=Pendente → 200 com o histórico (RN82).
    /// <summary>As reservas do cliente, as mais recentes primeiro.</summary>
    /// <param name="estado">Opcional: Pendente, Confirmada, Rejeitada ou Expedida.</param>
    [HttpGet]
    public async Task<ActionResult<List<ReservaResumoDto>>> Listar([FromQuery] string? estado) =>
        Ok(await service.ListarAsync(UtilizadorId, estado));

    // GET /api/reservas/5 → 200 ou 404.
    /// <summary>Uma reserva do cliente, com as linhas, a morada de faturação, o pagamento e a fatura.</summary>
    /// <response code="404">RESERVA_NAO_ENCONTRADA (também se for de outro cliente).</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservaDto>> Obter(int id)
    {
        var r = await service.ObterAsync(UtilizadorId, id);
        if (!r.Sucesso) return Erro(r);
        return Ok(r.Valor);
    }
}
