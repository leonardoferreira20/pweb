namespace RCLComum;

// Os caminhos de todas as imagens do frontend, num só sítio.
// As imagens estão em RCLComum/wwwroot/images; as apps veem-nas em "_content/RCLComum/images/...".
// Nenhum componente escreve um caminho à mão: usa Recursos.Marca.Simbolo, Recursos.SemImagem, ...
// Mudar um ficheiro de sítio é mudar uma linha aqui, e muda na Web, no Windows e no Android.
public static class Recursos
{
    // const: o valor fica fixo quando o programa é compilado.
    private const string Pasta = "_content/RCLComum/images/";

    // A imagem que aparece quando um hotel ou um alojamento não tem fotografia.
    public const string SemImagem = Pasta + "icons/sem-imagem.svg";

    // As imagens da marca (as mesmas da Gestão de Hotéis).
    public static class Marca
    {
        public const string Simbolo = Pasta + "marca/simbolo.svg";
        public const string SimboloClaro = Pasta + "marca/simbolo-claro.svg";
        public const string Banner = Pasta + "marca/myhotels.jpg";
    }

    // Os ícones da interface (ficheiros .svg na pasta images/icons, desenhados só com traço).
    // O componente <Icone Nome="lista-reserva" /> usa o método Caminho.
    public static class Icones
    {
        // "lista-reserva" → "_content/RCLComum/images/icons/lista-reserva.svg"
        public static string Caminho(string nome) => $"{Pasta}icons/{nome}.svg";
    }

    // Os ícones do catálogo: categorias, características e regimes alimentares.
    // São os mesmos ficheiros da Gestão de Hotéis: na base de dados guarda-se só o nome
    // (coluna Icone, por exemplo "wifi") e a API devolve esse nome.
    public static class Catalogo
    {
        // Os três grupos: cada um é uma pasta de images/catalogo.
        public const string Categorias = "categorias";
        public const string Caracteristicas = "caracteristicas";
        public const string Regimes = "regimes";

        // O ícone genérico de cada grupo, para quando um item não tem ícone (ou tem um nome desconhecido).
        private static readonly Dictionary<string, string> Genericos = new()
        {
            [Categorias] = "categoria-generica",
            [Caracteristicas] = "caracteristica-generica",
            [Regimes] = "regime-generico",
        };

        // Os nomes que existem em cada pasta (os mesmos da classe Icones da Gestão de Hotéis).
        private static readonly Dictionary<string, HashSet<string>> Existentes = new()
        {
            [Categorias] = ["categoria-generica", "quarto-individual", "quarto-duplo", "quarto-familiar", "suite", "apartamento"],
            [Caracteristicas] = ["caracteristica-generica", "wifi", "ar-condicionado", "varanda", "vista-mar", "vista-montanha",
                                 "vista-rio", "kitchenette", "banheira", "lareira", "televisao", "frigorifico", "cofre",
                                 "estacionamento", "acessivel", "animais"],
            [Regimes] = ["regime-generico", "sem-refeicoes", "pequeno-almoco", "meia-pensao", "pensao-completa"],
        };

        // ("caracteristicas", "wifi") → "_content/RCLComum/images/catalogo/caracteristicas/wifi.svg"
        public static string Caminho(string grupo, string? nome)
        {
            var existe = nome is not null && Existentes[grupo].Contains(nome);
            return $"{Pasta}catalogo/{grupo}/{(existe ? nome : Genericos[grupo])}.svg";
        }
    }
}
