namespace RESTfulAPI.Autenticacao;

// Os roles (perfis) que a Gestão de Hotéis cria no arranque (Data/Inicializacao.cs de lá),
// com os mesmos nomes. O quarto perfil, Anónimo, é quem não tem token: não é um role (RN54, RN55).
// Escritos num só sítio: [Authorize(Roles = Perfis.Funcionarios)] em vez de "Administrador,Funcionario" à mão.
public static class Perfis
{
    public const string Administrador = "Administrador";
    public const string Funcionario = "Funcionario";
    public const string Cliente = "Cliente";

    // No [Authorize], a vírgula quer dizer "OU": basta ter um dos roles.
    public const string Funcionarios = Administrador + "," + Funcionario;
}
