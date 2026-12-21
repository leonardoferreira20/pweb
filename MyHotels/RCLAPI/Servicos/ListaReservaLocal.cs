using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// A lista de reserva de quem ainda não entrou: a unidade, os ids e as quantidades no localStorage.
// As regras aplicam-se aqui para o cliente perceber logo o que se passa; a validação a sério
// (datas, disponibilidade, regimes, hóspedes) é na API, ao finalizar a reserva (Etapa 8).
// Registada como Scoped: na Web, uma por ligação ao browser; no MAUI, uma para a app toda.
public class ListaReservaLocal(IArmazenamentoLocal armazenamento, IHoteisApi hoteisApi) : IListaReservaEstado
{
    // A chave no localStorage. Com o nome da app à frente, para não chocar com outras.
    private const string Chave = "myhotels.lista-reserva";

    // Códigos das recusas (a página olha para o OUTRA_UNIDADE para oferecer "começar nova lista").
    public const string OutraUnidade = "OUTRA_UNIDADE";

    private ListaGuardada lista = new(null, []);

    // Ler o localStorage só uma vez, mesmo que várias partes da página peçam ao mesmo tempo.
    private Task? carregamento;

    public event Action? Mudou;

    public int Total => lista.Linhas.Count;

    public ReferenciaDto? Hotel => lista.Hotel;

    public Task CarregarAsync() => carregamento ??= LerAsync();

    private async Task LerAsync()
    {
        lista = await armazenamento.LerAsync<ListaGuardada>(Chave) ?? new(null, []);

        // Uma lista sem linhas não pertence a nenhuma unidade.
        if (lista.Linhas.Count == 0 && lista.Hotel is not null)
            lista = new(null, []);

        Mudou?.Invoke();
    }

    public int QuantidadeDe(int alojamentoId) =>
        lista.Linhas.FirstOrDefault(l => l.AlojamentoId == alojamentoId)?.Quantidade ?? 0;

    public async Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, int quantidade)
    {
        await CarregarAsync();

        var maximo = IListaReservaEstado.Maximo(alojamento);
        if (maximo == 0)
            return ResultadoApi.Falha("NAO_RESERVAVEL", $"{alojamento.Nome}: este alojamento só está em listagem e não pode ser reservado.");
        if (quantidade < 1)
            return ResultadoApi.Falha("QUANTIDADE_INVALIDA", "Escolha pelo menos 1 unidade.");
        if (quantidade > maximo)
            return ResultadoApi.Falha("UNIDADES_INSUFICIENTES", $"{alojamento.Nome} tem {(maximo == 1 ? "1 unidade" : $"{maximo} unidades")}.");

        // RN68: todos os alojamentos de uma reserva são da mesma unidade hoteleira.
        if (lista.Hotel is not null && lista.Hotel.Id != alojamento.Hotel.Id)
            return ResultadoApi.Falha(OutraUnidade,
                $"A sua lista tem alojamentos do {lista.Hotel.Nome}. Uma reserva só pode ter alojamentos de uma unidade hoteleira.");

        // Tira a linha antiga (se houver) e põe a nova.
        var linhas = lista.Linhas.Where(l => l.AlojamentoId != alojamento.Id).ToList();
        linhas.Add(new LinhaLista(alojamento.Id, quantidade));
        lista = new ListaGuardada(alojamento.Hotel, linhas);

        await GuardarAsync();
        return ResultadoApi.Ok();
    }

    public async Task RemoverAsync(int alojamentoId)
    {
        await CarregarAsync();

        var linhas = lista.Linhas.Where(l => l.AlojamentoId != alojamentoId).ToList();
        if (linhas.Count == lista.Linhas.Count)
            return;

        // Saiu o último: a lista deixa de ter unidade hoteleira.
        lista = new ListaGuardada(linhas.Count == 0 ? null : lista.Hotel, linhas);
        await GuardarAsync();
    }

    public async Task EsvaziarAsync()
    {
        await CarregarAsync();
        lista = new(null, []);
        await GuardarAsync();
    }

    public async Task<ResultadoApi<ListaDetalhe>> ObterDetalheAsync()
    {
        await CarregarAsync();

        if (lista.Hotel is null || lista.Linhas.Count == 0)
            return ResultadoApi<ListaDetalhe>.Ok(new ListaDetalhe([], []));

        // Um só pedido: os alojamentos ativos da unidade da lista.
        var resultado = await hoteisApi.ObterAlojamentosAsync(lista.Hotel.Id);

        // A unidade foi desativada ou apagada na Gestão (RN04): a API responde 404.
        if (!resultado.Sucesso && resultado.Codigo == "HOTEL_NAO_ENCONTRADO")
        {
            var nome = lista.Hotel.Nome;
            lista = new(null, []);
            await GuardarAsync();
            return ResultadoApi<ListaDetalhe>.Ok(new ListaDetalhe([],
                [$"O {nome} já não está disponível. A sua lista foi esvaziada."]));
        }

        if (!resultado.Sucesso)
            return ResultadoApi<ListaDetalhe>.Falha(resultado.Codigo!, resultado.Mensagem!);

        var alojamentos = resultado.Dados!.ToDictionary(a => a.Id);
        var itens = new List<ItemLista>();
        var avisos = new List<string>();
        var corrigidas = new List<LinhaLista>();

        foreach (var linha in lista.Linhas)
        {
            // Desativado ou apagado na Gestão de Hotéis (RN11).
            if (!alojamentos.TryGetValue(linha.AlojamentoId, out var alojamento))
            {
                avisos.Add("Um alojamento da sua lista já não está disponível e foi retirado.");
                continue;
            }

            // Passou para o modo Listagem (RN28).
            var maximo = IListaReservaEstado.Maximo(alojamento);
            if (maximo == 0)
            {
                avisos.Add($"{alojamento.Nome} deixou de aceitar reservas e foi retirado da lista.");
                continue;
            }

            var quantidade = linha.Quantidade;
            if (quantidade > maximo)
            {
                avisos.Add($"{alojamento.Nome} só tem {(maximo == 1 ? "1 unidade" : $"{maximo} unidades")}. Ajustámos a quantidade.");
                quantidade = maximo;
            }

            itens.Add(new ItemLista(alojamento, quantidade));
            corrigidas.Add(new LinhaLista(alojamento.Id, quantidade));
        }

        // Se alguma coisa foi corrigida, a lista guardada também é corrigida.
        if (avisos.Count > 0)
        {
            lista = new ListaGuardada(corrigidas.Count == 0 ? null : lista.Hotel, corrigidas);
            await GuardarAsync();
        }

        return ResultadoApi<ListaDetalhe>.Ok(new ListaDetalhe(itens, avisos));
    }

    private async Task GuardarAsync()
    {
        await armazenamento.GuardarAsync(Chave, lista);
        Mudou?.Invoke();
    }
}
