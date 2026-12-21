namespace RCLAPI.Servicos;

// O catálogo das mensagens de erro: o código (da API ou nosso) → a frase para o cliente.
// Um só sítio para todos os textos de erro da app: o cliente nunca vê "Error 404".
public static class MensagensErro
{
    // Os nossos códigos: problemas que acontecem antes de haver uma resposta da API.
    public const string SemLigacao = "SEM_LIGACAO";
    public const string SemResposta = "SEM_RESPOSTA";
    public const string RespostaInvalida = "RESPOSTA_INVALIDA";
    // Etapa 7: a conta não tem o perfil Cliente (ver AutenticacaoApi).
    public const string ContaNaoCliente = "CONTA_NAO_CLIENTE";

    // Os códigos que merecem uma frase nossa. Os que não estão aqui usam o "detail" da API
    // (que já vem em português, Etapa 4) ou, em último caso, a frase genérica.
    private static readonly Dictionary<string, string> Frases = new()
    {
        [SemLigacao] = "Não foi possível contactar o MyHotels. Verifique a ligação à internet.",
        [SemResposta] = "O MyHotels está a demorar a responder. Tente outra vez daqui a pouco.",
        [RespostaInvalida] = "O MyHotels respondeu de forma inesperada. Tente outra vez.",
        ["NAO_AUTENTICADO"] = "A sessão terminou. Entre outra vez.",
        // Etapa 7: os outros 401 da API querem dizer o mesmo, para o cliente.
        ["SESSAO_EXPIRADA"] = "A sessão terminou. Entre outra vez.",
        ["TOKEN_EXPIRADO"] = "A sessão terminou. Entre outra vez.",
        ["TOKEN_INVALIDO"] = "A sessão terminou. Entre outra vez.",
        // Etapa 7: uma conta de funcionário ou de administrador tentou entrar na app dos clientes (RN59).
        [ContaNaoCliente] = "Esta conta é de um funcionário do MyHotels: use a aplicação Gestão de Hotéis.",
        ["SEM_PERMISSAO"] = "Não tem permissão para fazer isto.",
        ["NAO_ENCONTRADO"] = "Não encontrámos o que procurava.",
        ["HOTEL_NAO_ENCONTRADO"] = "Esta unidade hoteleira já não está disponível.",
        ["ALOJAMENTO_NAO_ENCONTRADO"] = "Este alojamento já não está disponível.",
        ["CATEGORIA_NAO_ENCONTRADA"] = "Esta categoria já não existe.",
        ["ERRO_INTERNO"] = "Aconteceu um erro no MyHotels. Tente outra vez daqui a pouco."
    };

    private const string Generica = "Não foi possível concluir o pedido. Tente outra vez.";

    // A frase para um código. detalheDaApi: o "detail" que a API mandou (pode ser null).
    public static string Traduzir(string codigo, string? detalheDaApi = null)
    {
        if (Frases.TryGetValue(codigo, out var frase))
            return frase;

        return string.IsNullOrWhiteSpace(detalheDaApi) ? Generica : detalheDaApi;
    }
}
