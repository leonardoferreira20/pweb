using GestaoHoteis.Data;
using GestaoHoteis.Entities;
using GestaoHoteis.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestaoHoteis.Services;

// Cumpre o IRegrasCatalogoService. Só lê: quem grava são as páginas.
// Cada verificação usa um contexto próprio, para não se misturar com o que a página está a alterar.
public class RegrasCatalogoService(IDbContextFactory<ApplicationDbContext> dbFactory) : IRegrasCatalogoService
{
    public async Task<string?> VerificaModoAsync(ModoDisponibilizacao modo)
    {
        using var context = dbFactory.CreateDbContext();
        var nomeAtual = await context.ModosDisponibilizacao
            .Where(m => m.Id == modo.Id).Select(m => m.Nome).FirstOrDefaultAsync();

        return ModoDisponibilizacao.EDaAplicacao(nomeAtual) && modo.Nome != nomeAtual
            ? $"O modo \"{nomeAtual}\" não pode mudar de nome: as reservas dependem dele. A descrição pode ser alterada."
            : null;
    }

    public async Task<string?> VerificaRegimeAsync(RegimeAlimentar regime)
    {
        using var context = dbFactory.CreateDbContext();
        // Num regime novo (Id = 0) não há nome atual: fica null.
        var nomeAtual = await context.RegimesAlimentares
            .Where(r => r.Id == regime.Id).Select(r => r.Nome).FirstOrDefaultAsync();

        if (nomeAtual == RegimeAlimentar.SemRefeicoes && regime.Nome != nomeAtual)
        {
            return $"O regime \"{nomeAtual}\" tem de existir: não pode mudar de nome.";
        }

        if (regime.Nome == RegimeAlimentar.SemRefeicoes && regime.Percentagem != 0)
        {
            return $"O regime \"{regime.Nome}\" não tem acréscimo de preço: a percentagem tem de ser 0.";
        }

        // Ao desativar: que alojamentos só têm este regime ativo?
        if (!regime.Ativo)
        {
            var semRegime = await context.Alojamentos
                .Where(a => a.regimes.Any(r => r.Id == regime.Id) && !a.regimes.Any(r => r.Ativo && r.Id != regime.Id))
                .OrderBy(a => a.Nome)
                .Select(a => a.Nome + " (" + a.hotel.Nome + ")")
                .ToListAsync();
            if (semRegime.Count > 0)
            {
                return "Não é possível desativar: é o único regime ativo de " + string.Join(", ", semRegime.Take(3))
                    + (semRegime.Count > 3 ? $" e mais {semRegime.Count - 3}" : "")
                    + ". Acrescente primeiro outro regime a cada um.";
            }
        }

        return null;
    }

    public async Task<string?> VerificaReservasAsync(int alojamentoId, int capacidade, int numUnidades)
    {
        using var context = dbFactory.CreateDbContext();

        // As reservas que ainda não acabaram e que ocupam unidades (as rejeitadas não ocupam).
        var hoje = DateTime.Today;
        var linhas = await context.LinhasReserva
            .Where(l => l.AlojamentoId == alojamentoId
                        && l.reserva.Estado != EstadoReserva.Rejeitada && l.reserva.DataSaida > hoje)
            .Select(l => new { l.ReservaId, l.Quantidade, l.NumHospedes, l.reserva.DataEntrada, l.reserva.DataSaida })
            .ToListAsync();

        // RN74: os hóspedes de cada reserva têm de continuar a caber.
        var naoCabe = linhas.FirstOrDefault(l => l.NumHospedes > capacidade * l.Quantidade);
        if (naoCabe is not null)
        {
            return $"A capacidade não pode ser {capacidade}: a reserva {naoCabe.ReservaId} tem {naoCabe.NumHospedes} hóspedes em {naoCabe.Quantidade} unidade(s).";
        }

        // RN46: na noite mais cheia, as unidades reservadas têm de existir. O máximo acontece sempre
        // no dia em que alguém entra (ou hoje), por isso basta ver essas noites.
        var noites = linhas.Select(l => l.DataEntrada.Date < hoje ? hoje : l.DataEntrada.Date).Distinct();
        foreach (var noite in noites.Order())
        {
            var ocupadas = linhas.Where(l => l.DataEntrada.Date <= noite && noite < l.DataSaida.Date).Sum(l => l.Quantidade);
            if (ocupadas > numUnidades)
            {
                return $"O número de unidades não pode ser {numUnidades}: na noite de {noite:dd/MM/yyyy} já há {ocupadas} reservadas.";
            }
        }

        return null;
    }
}
