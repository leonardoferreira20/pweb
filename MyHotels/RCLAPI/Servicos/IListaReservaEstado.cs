using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Uma linha da lista de reserva, como se guarda: só o id do alojamento e quantas unidades.
// (O preço e o nome não se guardam: vêm sempre frescos da API.)
public record LinhaLista(int AlojamentoId, int Quantidade);

// A lista inteira, como se guarda: a unidade hoteleira e as linhas.
// Uma reserva é de UMA só unidade hoteleira (RN68), por isso a lista também.
public record ListaGuardada(ReferenciaDto? Hotel, List<LinhaLista> Linhas);

// Uma linha pronta a mostrar: o alojamento (da API), as unidades e o preço por noite dessas unidades.
public record ItemLista(AlojamentoDto Alojamento, int Quantidade)
{
    public decimal PorNoite => Alojamento.PrecoMinimo * Quantidade;
}

// A lista completa para a página Lista de reserva: as linhas e os avisos
// (por exemplo, "Este alojamento só tem 3 unidades. Ajustámos a quantidade.").
public record ListaDetalhe(List<ItemLista> Itens, List<string> Avisos)
{
    // O preço de UMA noite, com o regime mais barato de cada alojamento e sem campanhas.
    // O total a pagar só se sabe na finalização (Etapa 8): depende das datas e dos regimes.
    public decimal PorNoite => Itens.Sum(i => i.PorNoite);
}

// A lista de reserva (o "carrinho" do MyHotels), partilhada por toda a app:
// os botões de juntar, o contador do topo e a página da lista.
// Hoje guarda-se no dispositivo; na Etapa 7, com a sessão iniciada, passa a guardar-se na conta.
// Juntar à lista NÃO ocupa unidades (RN97): a disponibilidade nas datas vê-se ao finalizar.
public interface IListaReservaEstado
{
    // Avisa quem estiver a mostrar a lista (o topo, a página) que ela mudou.
    event Action? Mudou;

    // Quantos alojamentos diferentes há na lista (para o contador do topo).
    int Total { get; }

    // A unidade hoteleira da lista, ou null se a lista está vazia.
    ReferenciaDto? Hotel { get; }

    Task CarregarAsync();

    // Quantas unidades deste alojamento estão na lista (0 se não estiver).
    int QuantidadeDe(int alojamentoId);

    // O máximo de unidades que se pode pôr na lista: as que o alojamento tem (RN08).
    // 0 se não se pode reservar (modo Listagem ou inativo: RN28, RN72).
    static int Maximo(AlojamentoDto alojamento) => alojamento.PodeReservar ? alojamento.NumUnidades : 0;

    // Põe o alojamento na lista com estas unidades (ou muda as que lá estão).
    // Recusa, com uma mensagem clara: alojamentos que não se podem reservar, quantidades fora
    // dos limites e alojamentos de OUTRA unidade hoteleira (código OUTRA_UNIDADE).
    Task<ResultadoApi> DefinirAsync(AlojamentoDto alojamento, int quantidade);

    Task RemoverAsync(int alojamentoId);

    // Esvazia a lista (para começar outra noutra unidade hoteleira).
    Task EsvaziarAsync();

    // As linhas com os dados atuais da API. Se um alojamento deixou de se poder reservar ou
    // tem menos unidades, corrige a lista e explica porquê (Avisos).
    Task<ResultadoApi<ListaDetalhe>> ObterDetalheAsync();
}
