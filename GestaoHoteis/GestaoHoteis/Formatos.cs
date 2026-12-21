using System.Globalization;
using System.Text.RegularExpressions;

namespace GestaoHoteis;

// Os formatos das páginas Gerir Reservas (Etapa 9), num só sítio: o número da reserva, as datas
// e os euros à portuguesa. São os mesmos das apps MyHotels (RCLReservas/Formatos.cs, Etapa 8):
// o funcionário e o cliente veem a mesma reserva escrita da mesma maneira.
// A classe é static, como a AppConfig, e está na raiz do projeto: o _Imports.razor já a inclui.
public static class Formatos
{
    // Português de Portugal, escrito aqui e não deixado ao computador: "1 410,00 €" em qualquer
    // servidor, mesmo num Windows em inglês.
    public static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-PT");

    // O número que o cliente vê: R-2026-000042, o ano da reserva e o Id com seis dígitos.
    // É a mesma conta do ReservaMapper.Numero da API (Etapa 8): não é uma coluna, calcula-se do Id.
    public static string Numero(int id, DateTime dataCriacao) => $"R-{dataCriacao:yyyy}-{id:D6}";

    // O caminho inverso, para a caixa Procurar: "R-2026-000042" dá o ano 2026 e o Id 42.
    // null se o texto não tiver a forma de um número de reserva.
    public static (int Ano, int Id)? NumeroLido(string texto)
    {
        var m = Regex.Match(texto.Trim(), @"^R-(\d{4})-(\d{1,9})$", RegexOptions.IgnoreCase);
        if (!m.Success)
            return null;
        return (int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value));
    }

    // O nome de uma pessoa: "Ana Silva". Se a conta não tiver nome, o email.
    public static string Nome(string? nome, string? apelido, string? email)
    {
        var completo = $"{nome} {apelido}".Trim();
        return completo != "" ? completo : email ?? "(sem nome)";
    }

    // "10/01/2027"
    public static string Data(DateTime d) => d.ToString("dd/MM/yyyy", Portugues);

    // A data e a hora de quando algo aconteceu. Ficam guardadas em UTC (DateTime.UtcNow);
    // ToLocalTime mostra-as na hora do servidor, como a data de registo no Gerir Utilizadores.
    public static string Momento(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm", Portugues);

    // "1 noite", "3 noites"
    public static string Noites(int n) => n == 1 ? "1 noite" : $"{n} noites";

    // "1 410,00 €". RN94: todos os valores já incluem IVA.
    public static string Euros(decimal v) => v.ToString("#,##0.00", Portugues) + " €";
}
