using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;

namespace RESTfulAPI.Services;

// As reservas dos clientes (Etapa 8, ficha 8 parte C). A ficha faz encomendas com stock;
// o MyHotels reserva NOITES: um alojamento tem NumUnidades, e cada reserva ocupa algumas
// unidades em cada noite da estadia. As mesmas duas ideias da ficha, adaptadas:
//
// 1. TRANSAÇÃO: finalizar é verificar a disponibilidade, gravar a morada, a reserva, as linhas
//    e o pagamento. Ou acontece tudo, ou nada (BeginTransactionAsync ... CommitAsync).
//
// 2. CONCORRÊNCIA: dois clientes a reservar a última unidade ao mesmo tempo. Na ficha, o stock
//    desce com "UPDATE ... WHERE EmStock >= q". Aqui não há uma coluna que desça: a
//    disponibilidade calcula-se das reservas que já existem. Por isso, dentro da transação,
//    o primeiro passo é um UPDATE que não muda nada às linhas dos alojamentos pedidos: a base
//    de dados tranca essas linhas até ao Commit. Um segundo pedido para os mesmos alojamentos
//    fica à espera nesse UPDATE, e quando passa já vê a reserva do primeiro.
public class ReservaService(AppDbContext db, ILogger<ReservaService> logger) : IReservaService
{
    // Uma estadia tem no máximo 30 noites (o cálculo é noite a noite).
    public const int MaximoNoites = 30;

    // O "banco" demora um pouco a responder: é o tempo em que a app mostra "A processar o pagamento".
    private static readonly TimeSpan DemoraPagamento = TimeSpan.FromSeconds(2);

    // RN81: estas reservas ocupam unidades; as rejeitadas libertam-nas.
    private static readonly string[] EstadosQueOcupam = [EstadoReserva.Pendente, EstadoReserva.Confirmada, EstadoReserva.Expedida];

    // O nome do modo de disponibilização que se pode reservar (RN29; o outro é "Listagem").
    private const string ModoReserva = "Reserva";

    // ---------- Simular ----------

    public async Task<Resultado<SimulacaoDto>> SimularAsync(PedidoReservaDto pedido)
    {
        var calculo = await CalcularAsync(pedido);
        return calculo.Sucesso
            ? Resultado<SimulacaoDto>.Ok(calculo.Valor!.ToDto())
            : Copiar<SimulacaoDto>(calculo);
    }

    // ---------- Criar ----------

    public async Task<Resultado<ReservaDto>> CriarAsync(string utilizadorId, CriarReservaDto dados)
    {
        var conta = await db.Users.Include(u => u.morada).FirstOrDefaultAsync(u => u.Id == utilizadorId);
        if (conta is null)
            return Resultado<ReservaDto>.NaoEncontrado(CodigosErro.ContaNaoEncontrada, "A conta já não existe.");
        if (conta.NIF is null)
            return Resultado<ReservaDto>.Invalido(CodigosErro.NifEmFalta, "A sua conta não tem NIF. Indique-o em A minha conta.");

        // RN41: a morada de faturação é sempre uma CÓPIA (uma linha nova em Moradas), só desta reserva:
        // a do pedido, se veio uma, ou a do perfil. Mudar a do perfil amanhã não muda esta (RN43).
        var morada = dados.MoradaFaturacao?.ToEntity() ?? (conta.morada is null ? null : Copia(conta.morada));
        if (morada is null)
            return Resultado<ReservaDto>.Invalido(CodigosErro.MoradaEmFalta, "Indique a morada de faturação: a sua conta não tem morada.");

        // 1. Uma primeira verificação, fora da transação: se as datas ou as linhas estão mal,
        //    ou já não há unidades, responde logo, sem fingir um pagamento.
        var previa = await CalcularAsync(dados);
        if (!previa.Sucesso)
            return Copiar<ReservaDto>(previa);
        if (previa.Valor!.Problema() is string semLugar)
            return Resultado<ReservaDto>.Conflito(CodigosErro.SemDisponibilidade, semLugar);

        // 2. O pagamento simulado (RN83). Fica fora da transação de propósito: assim as linhas
        //    dos alojamentos não ficam trancadas durante os 2 segundos do "banco".
        await Task.Delay(DemoraPagamento);

        // 3. A partir daqui, tudo ou nada.
        await using var transacao = await db.Database.BeginTransactionAsync();

        // O "UPDATE que não muda nada": SET NumUnidades = NumUnidades nas linhas pedidas.
        // Tranca-as até ao Commit (ver o comentário no topo da classe).
        var ids = dados.Linhas.Select(l => l.AlojamentoId).ToList();
        await db.Alojamentos
            .Where(a => ids.Contains(a.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.NumUnidades, a => a.NumUnidades));

        // 4. Verifica outra vez, agora com os alojamentos trancados: entre o passo 1 e aqui
        //    outro cliente pode ter reservado (ou a Gestão pode ter mudado um alojamento).
        var calculo = await CalcularAsync(dados);
        if (!calculo.Sucesso)
            return Copiar<ReservaDto>(calculo);
        var c = calculo.Valor!;
        if (c.Problema() is string problema)
            return Resultado<ReservaDto>.Conflito(CodigosErro.SemDisponibilidade,
                problema + " Outro cliente reservou entretanto. O pagamento não foi cobrado.");

        // 5. Grava. RN75: o subtotal de cada linha e o total ficam fixos a partir de agora.
        var agora = DateTime.UtcNow;
        var reserva = new Reserva
        {
            ClienteId = utilizadorId,
            HotelId = c.Hotel.Id,
            moradaFaturacao = morada,
            DataCriacao = agora,
            DataEntrada = c.Entrada,
            DataSaida = c.Saida,
            Estado = EstadoReserva.Pendente,                                  // RN77
            Total = c.Total,
            // Só as chaves estrangeiras: o EF Core não precisa dos objetos para gravar.
            linhas = c.Linhas.Select(l => new LinhaReserva
            {
                AlojamentoId = l.Alojamento.Id,
                RegimeAlimentarId = l.Regime.Id,
                Quantidade = l.Quantidade,
                NumHospedes = l.NumHospedes,
                Subtotal = l.Subtotal
            }).ToList(),
            // RN84 e RN85: um pagamento, no valor do total; só se guarda o método.
            pagamento = new Pagamento
            {
                Metodo = dados.MetodoPagamento,
                DataPagamento = agora,
                Estado = EstadoPagamento.Pago
            }
        };

        db.Reservas.Add(reserva);
        await db.SaveChangesAsync();
        await transacao.CommitAsync();

        logger.LogInformation("Reserva {Numero} criada para {Email}: {Total} EUR, {Metodo}.",
            ReservaMapper.Numero(reserva.Id, agora), conta.Email, reserva.Total, dados.MetodoPagamento);

        return await ObterAsync(utilizadorId, reserva.Id);
    }

    // ---------- Listar e obter ----------

    public async Task<List<ReservaResumoDto>> ListarAsync(string utilizadorId, string? estado)
    {
        var consulta = db.Reservas.AsNoTracking().Where(r => r.ClienteId == utilizadorId);
        if (!string.IsNullOrWhiteSpace(estado))
            consulta = consulta.Where(r => r.Estado == estado);

        var linhas = await consulta
            .OrderByDescending(r => r.DataCriacao)
            .Select(r => new
            {
                r.Id, r.DataCriacao, r.DataEntrada, r.DataSaida,
                Hotel = r.hotel.Nome, Alojamentos = r.linhas.Count, r.Estado, r.Total
            })
            .ToListAsync();

        // O número e as datas acertam-se em memória (o SQL não sabe fazer o "R-2026-000042").
        return linhas.Select(r => new ReservaResumoDto(
            r.Id, ReservaMapper.Numero(r.Id, r.DataCriacao), ReservaMapper.Utc(r.DataCriacao),
            r.DataEntrada.Date, r.DataSaida.Date, r.Hotel ?? "", r.Alojamentos, r.Estado, r.Total)).ToList();
    }

    public async Task<Resultado<ReservaDto>> ObterAsync(string utilizadorId, int id)
    {
        var reserva = await db.Reservas
            .AsNoTracking()
            .Include(r => r.hotel)
            .Include(r => r.moradaFaturacao)
            .Include(r => r.linhas).ThenInclude(l => l.alojamento)
            .Include(r => r.linhas).ThenInclude(l => l.regimeAlimentar)
            .Include(r => r.pagamento)
            .Include(r => r.fatura)
            // A reserva de outro cliente responde como se não existisse (RN66).
            .FirstOrDefaultAsync(r => r.Id == id && r.ClienteId == utilizadorId);

        return reserva is null
            ? Resultado<ReservaDto>.NaoEncontrado(CodigosErro.ReservaNaoEncontrada, "Não encontrámos esta reserva.")
            : Resultado<ReservaDto>.Ok(reserva.ToDto());
    }

    // ---------- O cálculo: regras, preços e disponibilidade ----------

    // O resultado do cálculo, antes de virar DTO.
    private record LinhaCalculada(Alojamento Alojamento, RegimeAlimentar Regime, int Quantidade, int NumHospedes,
                                  int Disponiveis, decimal Subtotal, string? Problema);

    private record Calculo(Hotel Hotel, DateTime Entrada, DateTime Saida, List<LinhaCalculada> Linhas, List<string> Campanhas)
    {
        public int Noites => (Saida - Entrada).Days;
        public decimal Total => Linhas.Sum(l => l.Subtotal);

        // A primeira linha sem unidades livres, com o nome do alojamento (null: há lugar para tudo).
        public string? Problema() => Linhas.FirstOrDefault(l => l.Problema is not null) is { } l
            ? $"{l.Alojamento.Nome}: {l.Problema}"
            : null;

        public SimulacaoDto ToDto() => new(
            new ReferenciaDto { Id = Hotel.Id, Nome = Hotel.Nome ?? "" },
            Entrada, Saida, Noites,
            Linhas.Select(l => new LinhaSimuladaDto(
                l.Alojamento.Id, l.Alojamento.Nome ?? "", l.Quantidade, l.Regime.Nome ?? "", l.NumHospedes,
                l.Disponiveis,
                Math.Round(l.Subtotal / (l.Quantidade * Noites), 2, MidpointRounding.AwayFromZero),
                l.Subtotal, l.Problema)).ToList(),
            Campanhas, Total, Linhas.All(l => l.Problema is null));
    }

    // Verifica o pedido e calcula tudo. Um erro de dados (datas, regime, hóspedes...) é um Resultado
    // com erro; a falta de unidades NÃO é erro aqui: fica no Problema da linha, para a simulação a mostrar.
    private async Task<Resultado<Calculo>> CalcularAsync(PedidoReservaDto pedido)
    {
        // RN70 e RN71: as datas. Conta só o dia; "hoje" é o dia no servidor.
        var entrada = pedido.DataEntrada.Date;
        var saida = pedido.DataSaida.Date;
        if (entrada < DateTime.Today)
            return Resultado<Calculo>.Invalido(CodigosErro.DataEntradaPassada, "A data de entrada não pode ser anterior a hoje.");
        if (saida <= entrada)
            return Resultado<Calculo>.Invalido(CodigosErro.DatasInvalidas, "A data de saída tem de ser posterior à data de entrada.");
        var noites = (saida - entrada).Days;
        if (noites > MaximoNoites)
            return Resultado<Calculo>.Invalido(CodigosErro.EstadiaDemasiadoLonga, $"Uma reserva tem no máximo {MaximoNoites} noites.");

        var ids = pedido.Linhas.Select(l => l.AlojamentoId).ToList();
        if (ids.Distinct().Count() != ids.Count)
            return Resultado<Calculo>.Invalido(CodigosErro.AlojamentoRepetido, "O mesmo alojamento aparece duas vezes. Junte as unidades numa só linha.");

        // Os alojamentos pedidos, com a unidade, o modo e os regimes. AsNoTracking: só para ler.
        var alojamentos = await db.Alojamentos
            .AsNoTracking()
            .Include(a => a.hotel)
            .Include(a => a.modoDisponibilizacao)
            .Include(a => a.regimes)
            .Where(a => ids.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id);

        foreach (var id in ids)
        {
            if (!alojamentos.TryGetValue(id, out var a))
                return Resultado<Calculo>.NaoEncontrado(CodigosErro.AlojamentoNaoEncontrado, $"O alojamento {id} não existe.");
            // RN72 (e RN04, RN11, RN28): ativo, da unidade ativa, em modo Reserva.
            if (!a.Ativo || !a.hotel.Ativo || a.modoDisponibilizacao.Nome != ModoReserva)
                return Resultado<Calculo>.Conflito(CodigosErro.AlojamentoNaoReservavel, $"{a.Nome} já não pode ser reservado.");
        }

        // RN68: todos da mesma unidade hoteleira.
        var hoteis = alojamentos.Values.Select(a => a.HotelId).Distinct().ToList();
        if (hoteis.Count > 1)
            return Resultado<Calculo>.Invalido(CodigosErro.UnidadesDiferentes, "Uma reserva só pode ter alojamentos de uma unidade hoteleira.");
        var hotel = alojamentos.Values.First().hotel;

        // As unidades já ocupadas, noite a noite: as linhas das reservas que ocupam (RN81)
        // e que se cruzam com estas datas (entram antes de esta sair e saem depois de esta entrar).
        var ocupadas = await db.LinhasReserva
            .AsNoTracking()
            .Where(l => ids.Contains(l.AlojamentoId)
                        && EstadosQueOcupam.Contains(l.reserva.Estado)
                        && l.reserva.DataEntrada < saida && l.reserva.DataSaida > entrada)
            .Select(l => new { l.AlojamentoId, l.Quantidade, l.reserva.DataEntrada, l.reserva.DataSaida })
            .ToListAsync();

        // As campanhas ativas da unidade que tocam nestas datas (RN48, RN53). DataFim conta (inclusive).
        var campanhas = await db.Campanhas
            .AsNoTracking()
            .Where(c => c.HotelId == hotel.Id && c.Ativo && c.DataInicio < saida && c.DataFim >= entrada)
            .ToListAsync();
        var campanhasUsadas = new SortedSet<string>();

        var linhas = new List<LinhaCalculada>();
        foreach (var pedida in pedido.Linhas)
        {
            var a = alojamentos[pedida.AlojamentoId];

            if (pedida.Quantidade > a.NumUnidades)
                return Resultado<Calculo>.Invalido(CodigosErro.QuantidadeInvalida,
                    $"{a.Nome} tem {(a.NumUnidades == 1 ? "1 unidade" : $"{a.NumUnidades} unidades")}.");

            // RN73 e RN35: um regime deste alojamento, e ativo.
            var regime = a.regimes.FirstOrDefault(r => r.Id == pedida.RegimeAlimentarId && r.Ativo);
            if (regime is null)
                return Resultado<Calculo>.Invalido(CodigosErro.RegimeNaoOferecido, $"{a.Nome} não oferece esse regime alimentar.");

            // RN74: os hóspedes cabem nas unidades escolhidas.
            var lugares = a.Capacidade * pedida.Quantidade;
            if (pedida.NumHospedes > lugares)
                return Resultado<Calculo>.Invalido(CodigosErro.HospedesExcedemCapacidade,
                    $"{a.Nome}: {pedida.Quantidade} {(pedida.Quantidade == 1 ? "unidade leva" : "unidades levam")} no máximo {lugares} pessoas.");

            // RN46 e RN47: as unidades livres são as do alojamento menos as ocupadas na noite MAIS cheia.
            // RN45, RN52: o preço de cada noite é o preço do alojamento, mais o regime, mais a campanha dessa noite.
            var maisOcupada = 0;
            var subtotal = 0m;
            for (var noite = entrada; noite < saida; noite = noite.AddDays(1))
            {
                var ocupadasNaNoite = ocupadas
                    .Where(o => o.AlojamentoId == a.Id && o.DataEntrada.Date <= noite && noite < o.DataSaida.Date)
                    .Sum(o => o.Quantidade);
                maisOcupada = Math.Max(maisOcupada, ocupadasNaNoite);

                var preco = a.PrecoNoite * (1 + regime.Percentagem / 100m);
                // RN51: as campanhas de uma unidade não se sobrepõem, por isso há no máximo uma por noite.
                var campanha = campanhas.FirstOrDefault(c => c.DataInicio.Date <= noite && noite <= c.DataFim.Date);
                if (campanha is not null)
                {
                    preco *= 1 + campanha.Percentagem / 100m;
                    campanhasUsadas.Add(campanha.Nome ?? "");
                }
                subtotal += preco * pedida.Quantidade;
            }

            // RN94: os preços já incluem IVA. Arredonda-se uma vez, no fim da linha.
            subtotal = Math.Round(subtotal, 2, MidpointRounding.AwayFromZero);

            var disponiveis = Math.Max(0, a.NumUnidades - maisOcupada);
            string? problema = null;
            if (pedida.Quantidade > disponiveis)
                problema = disponiveis == 0
                    ? "não há unidades livres nestas datas."
                    : $"só {(disponiveis == 1 ? "há 1 unidade livre" : $"há {disponiveis} unidades livres")} em todas as noites destas datas.";

            linhas.Add(new LinhaCalculada(a, regime, pedida.Quantidade, pedida.NumHospedes, disponiveis, subtotal, problema));
        }

        return Resultado<Calculo>.Ok(new Calculo(hotel, entrada, saida, linhas, campanhasUsadas.ToList()));
    }

    // ---------- Ajudantes ----------

    // Passa um erro de um Resultado para outro tipo (o Calculo vira ReservaDto ou SimulacaoDto).
    private static Resultado<T> Copiar<T>(Resultado erro) => new() { Erro = erro.Erro, Codigo = erro.Codigo, Mensagem = erro.Mensagem };

    private static Morada Copia(Morada m) => new()
    {
        Rua = m.Rua,
        CodigoPostal = m.CodigoPostal,
        Localidade = m.Localidade,
        Distrito = m.Distrito,
        Pais = m.Pais
    };
}
