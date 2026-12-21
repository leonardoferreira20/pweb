namespace RCLComum.Servicos;

// Os quatro tipos de notificação (cada um com a sua cor e o seu ícone).
public enum TipoNotificacao
{
    Sucesso,
    Erro,
    Aviso,
    Info
}

// Uma notificação: um id (para a poder fechar), o tipo e o texto.
// record: uma classe só com dados, criada numa linha.
public record Notificacao(Guid Id, TipoNotificacao Tipo, string Texto);

// As mensagens para o cliente: "Juntou à lista de reserva", "Não foi possível contactar o MyHotels", ...
// Qualquer página ou componente pede INotificacoes e chama Sucesso, Erro, Aviso ou Info.
// O componente <Notificacoes /> do layout mostra-as no canto do ecrã.
// É a mesma ideia das mensagens da Gestão de Hotéis (ficha 5), agora no frontend.
public interface INotificacoes
{
    // As notificações que estão no ecrã agora.
    IReadOnlyList<Notificacao> Ativas { get; }

    // Avisa o componente <Notificacoes /> de que a lista mudou (para se desenhar outra vez).
    event Action? Mudou;

    // Sucesso, Aviso e Info desaparecem sozinhos; Erro fica até o cliente o fechar.
    void Sucesso(string texto);
    void Erro(string texto);
    void Aviso(string texto);
    void Info(string texto);

    // Tira uma notificação do ecrã (botão ✕, ou o tempo acabou).
    void Fechar(Guid id);
}
