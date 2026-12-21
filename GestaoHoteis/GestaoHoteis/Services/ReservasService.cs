using Microsoft.EntityFrameworkCore;
using GestaoHoteis.Data;
using GestaoHoteis.Entities;
using GestaoHoteis.Interfaces;

namespace GestaoHoteis.Services;

// O tratamento das reservas pelos funcionários (Etapa 9; na ficha 8, parte C, é o EncomendasService).
// A Gestão de Hotéis fala diretamente com a base de dados (não passa pela API), por isso as regras
// ficam aqui, com as duas ideias da ficha:
//
// 1. TRANSAÇÃO: o estado da reserva e o que muda com ele (a fatura nova, o pagamento reembolsado)
//    mudam juntos, ou nada muda (BeginTransactionAsync ... CommitAsync).
//
// 2. CONCORRÊNCIA: o estado só muda se ainda for o que se leu (UPDATE ... WHERE Estado = 'Pendente').
//    Se duas pessoas tratarem a mesma reserva ao mesmo tempo, só uma consegue; a outra recebe a
//    frase Mudou.
//
// O contexto vem pelo construtor, como no ReservaService da API (Etapa 8). As páginas não pedem
// este serviço com @inject: pedem-no a um scope novo em cada ação (ver ReservaPages/Details.razor),
// como o UserManager do Gerir Utilizadores. Assim o contexto é novo, lê a reserva como está agora,
// e é libertado no fim da ação.
public class ReservasService(ApplicationDbContext db, ILogger<ReservasService> logger) : IReservasService
{
    // A resposta quando o UPDATE já não encontra a reserva no estado que se leu.
    private const string Mudou = "A reserva mudou entretanto (foi tratada noutra sessão). A página mostra agora o estado atual.";

    // ---------- Confirmar ----------

    public async Task<string?> ConfirmarAsync(int id)
    {
        // O estado e, do cliente, o nome e o NIF que a conta tem agora (RN91).
        var dados = await db.Reservas
            .Where(r => r.Id == id)
            .Select(r => new { r.Estado, r.cliente.Nome, r.cliente.Apelido, r.cliente.Email, r.cliente.NIF })
            .FirstOrDefaultAsync();
        if (dados is null)
            return "Esta reserva já não existe.";
        if (dados.Estado != EstadoReserva.Pendente)
            return $"Só uma reserva pendente pode ser confirmada. Esta está no estado {dados.Estado}.";
        // RN64: um cliente tem sempre NIF (a API não deixa reservar sem ele). Verifica-se na mesma:
        // sem NIF, a fatura não se pode emitir.
        if (dados.NIF is null)
            return "Esta conta de cliente não tem NIF: não é possível emitir a fatura.";

        // A partir daqui, tudo ou nada.
        await using var transacao = await db.Database.BeginTransactionAsync();

        // 1. O estado, só se ainda for Pendente.
        if (!await MudarEstadoAsync(id, EstadoReserva.Pendente, EstadoReserva.Confirmada))
            return Mudou;

        // 2. RN92: o número da fatura é o maior que já existe, mais 1.
        //    WITH (UPDLOCK, HOLDLOCK) tranca a tabela Faturas até ao Commit: se outra pessoa confirmar
        //    outra reserva no mesmo instante, a leitura dela espera por esta transação, e depois já vê
        //    o número novo. As duas nunca tiram o mesmo número. (O índice único de Numero, da Etapa 3,
        //    é a última garantia.)
        var ultimo = (await db.Database
            .SqlQuery<int>($"SELECT ISNULL(MAX([Numero]), 0) AS [Value] FROM [Faturas] WITH (UPDLOCK, HOLDLOCK)")
            .ToListAsync()).Single();

        // 3. RN88 e RN91: a fatura, com o nome e o NIF COPIADOS: se o cliente mudar o perfil amanhã,
        //    a fatura não muda. A morada (RN90) não precisa de cópia: a morada de faturação já é só
        //    desta reserva (Etapa 8). As linhas e o total (RN93) são os da reserva.
        var nome = Formatos.Nome(dados.Nome, dados.Apelido, dados.Email);
        db.Faturas.Add(new Fatura
        {
            ReservaId = id,
            Numero = ultimo + 1,
            DataEmissao = DateTime.UtcNow,
            NomeCliente = nome.Length <= 200 ? nome : nome[..200],   // a coluna tem 200 caracteres
            NIFCliente = dados.NIF.Value
        });
        await db.SaveChangesAsync();

        await transacao.CommitAsync();

        logger.LogInformation("Reserva {Id} confirmada: fatura n.º {Numero} emitida.", id, ultimo + 1);
        return null;
    }

    // ---------- Rejeitar ----------

    public async Task<string?> RejeitarAsync(int id)
    {
        var estado = await EstadoAtualAsync(id);
        if (estado is null)
            return "Esta reserva já não existe.";
        if (estado != EstadoReserva.Pendente)
            return $"Só uma reserva pendente pode ser rejeitada. Esta está no estado {estado}.";

        await using var transacao = await db.Database.BeginTransactionAsync();

        // 1. O estado, só se ainda for Pendente. RN81: as unidades ficam livres logo aqui, porque a
        //    disponibilidade (ReservaService da API) só conta as reservas Pendentes, Confirmadas e
        //    Expedidas. Não há stock para repor, ao contrário da ficha.
        if (!await MudarEstadoAsync(id, EstadoReserva.Pendente, EstadoReserva.Rejeitada))
            return Mudou;

        // 2. RN80: o pagamento é reembolsado (simulado, como o pagamento). Não há fatura para anular:
        //    só se emite ao confirmar, por isso uma reserva rejeitada nunca tem fatura (RN89).
        await db.Pagamentos
            .Where(p => p.ReservaId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Estado, EstadoPagamento.Reembolsado));

        await transacao.CommitAsync();

        logger.LogInformation("Reserva {Id} rejeitada: pagamento reembolsado (simulado).", id);
        return null;
    }

    // ---------- Expedir ----------

    public async Task<string?> ExpedirAsync(int id)
    {
        var dados = await db.Reservas
            .Where(r => r.Id == id)
            .Select(r => new { r.Estado, r.cliente.Email, Fatura = r.fatura == null ? (int?)null : r.fatura.Numero })
            .FirstOrDefaultAsync();
        if (dados is null)
            return "Esta reserva já não existe.";
        // RN79: só se expedem os documentos de uma reserva confirmada.
        if (dados.Estado != EstadoReserva.Confirmada)
            return $"Só os documentos de uma reserva confirmada podem ser expedidos. Esta está no estado {dados.Estado}.";

        // Um só UPDATE, que ou muda ou não muda: não precisa de transação.
        if (!await MudarEstadoAsync(id, EstadoReserva.Confirmada, EstadoReserva.Expedida))
            return Mudou;

        // RN95: expedir é enviar a fatura ao cliente. O envio é simulado, como o pagamento:
        // fica registado no log da aplicação (a janela onde a Gestão de Hotéis corre).
        logger.LogInformation("Reserva {Id} expedida: fatura n.º {Numero} enviada para {Email} (envio simulado).",
            id, dados.Fatura, dados.Email);
        return null;
    }

    // ---------- Ajudantes ----------

    private Task<string?> EstadoAtualAsync(int id) => db.Reservas
        .Where(r => r.Id == id)
        .Select(r => r.Estado)
        .FirstOrDefaultAsync();

    // O UPDATE condicional da ficha: muda o estado só se ainda for o esperado.
    // ExecuteUpdateAsync devolve quantas linhas mudou: 0 quer dizer que a reserva já não estava assim.
    private async Task<bool> MudarEstadoAsync(int id, string esperado, string novo) =>
        await db.Reservas
            .Where(r => r.Id == id && r.Estado == esperado)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Estado, novo)) == 1;
}
