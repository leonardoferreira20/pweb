using GestaoHoteis.Entities;

namespace GestaoHoteis.Interfaces;

// As regras do catálogo que precisam de olhar para outros registos da base de dados antes de gravar.
// Os três métodos devolvem null se a alteração se pode fazer, ou a frase do erro para mostrar.
public interface IRegrasCatalogoService
{
    // RN26 e RN29: os modos "Reserva" e "Listagem" não mudam de nome.
    Task<string?> VerificaModoAsync(ModoDisponibilizacao modo);

    // RN32 e RN33: "Sem refeições" mantém o nome e os 0 %, e nenhum alojamento fica sem regimes ativos.
    Task<string?> VerificaRegimeAsync(RegimeAlimentar regime);

    // RN46 e RN74: as reservas já feitas continuam a caber na capacidade e nas unidades novas.
    Task<string?> VerificaReservasAsync(int alojamentoId, int capacidade, int numUnidades);
}
