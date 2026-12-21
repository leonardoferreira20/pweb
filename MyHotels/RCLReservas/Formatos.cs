using RCLComum;

namespace RCLReservas;

// Os formatos das páginas de reservas (Etapa 8), num só sítio: datas, noites e euros à portuguesa.
public static class Formatos
{
    // "10/01/2027"
    public static string Data(DateTime d) => d.ToString("dd/MM/yyyy", Empresa.Portugues);

    // "dom., 10 jan. 2027": para as datas de entrada e saída, onde o dia da semana ajuda.
    public static string DataLonga(DateTime d) => d.ToString("ddd, d MMM yyyy", Empresa.Portugues);

    // A data e a hora de quando algo aconteceu. A API manda-as em UTC (com o "Z"); mostram-se na hora local.
    public static string Momento(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm", Empresa.Portugues);

    // "1 noite", "3 noites"
    public static string Noites(int n) => n == 1 ? "1 noite" : $"{n} noites";

    // "1 hóspede", "4 hóspedes"
    public static string Hospedes(int n) => n == 1 ? "1 hóspede" : $"{n} hóspedes";

    // "1 410,00 €"
    public static string Euros(decimal v) => v.ToString("#,##0.00", Empresa.Portugues) + " €";

    // A API escreve o problema de uma linha para vir depois do nome ("Suite Panorama: não há unidades...").
    // Sozinho, por baixo do alojamento, começa com maiúscula.
    public static string Frase(string texto) =>
        texto.Length == 0 ? texto : char.ToUpper(texto[0], Empresa.Portugues) + texto[1..];

    // O ícone de cada método de pagamento (pasta images/icons da RCLComum).
    public static string IconePagamento(string metodo) => metodo switch
    {
        "MB WAY" => "pagamento-mbway",
        "Multibanco" => "pagamento-multibanco",
        _ => "pagamento-cartao"
    };
}
