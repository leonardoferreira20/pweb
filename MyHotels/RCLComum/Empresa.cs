using System.Globalization;

namespace RCLComum;

// Os dados fixos do MyHotels que aparecem no ecrã, num só sítio
// (na ficha 8 esta classe chama-se Loja; aqui não há loja, há uma cadeia de hotéis).
public static class Empresa
{
    public const string Nome = "MyHotels";
    public const string Slogan = "Hotéis e aparthotéis em Portugal";

    // pt-PT: vírgula nas casas decimais e "€" depois do valor, seja qual for a língua
    // do computador ou do telemóvel. Usada pelo componente Preco e pelas páginas.
    public static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-PT");

    // "1 unidade", "3 unidades": o plural certo para os textos do ecrã.
    public static string Unidades(int n) => n == 1 ? "1 unidade" : $"{n} unidades";
}
