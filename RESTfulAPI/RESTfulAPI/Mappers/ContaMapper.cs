using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

// Etapa 7: conversões da conta e da morada do cliente.
// O mesmo desenho dos outros mappers: ToDto (GET), ToEntity (POST), AplicarEm (PUT).
// (A morada → MoradaDto já existe no HotelMapper: serve aqui também.)
public static class ContaMapper
{
    // O nome para mostrar: "Ana Silva", ou o email se não houver nome.
    // Usado no token (claim "name") e na resposta do entrar.
    public static string NomeParaMostrar(this ApplicationUser u)
    {
        var nome = $"{u.Nome} {u.Apelido}".Trim();
        return nome == "" ? u.Email ?? "" : nome;
    }

    // Utilizador → DTO da conta (GET /api/auth/me). Precisa da morada carregada (Include).
    public static ContaDto ToDto(this ApplicationUser u, IList<string> roles) =>
        new(u.Id, u.Email ?? "", u.Nome, u.Apelido, u.Telemovel, u.NIF, u.MatriculaVeiculo,
            u.morada?.ToDto(), u.Estado, u.DataRegisto, roles);

    // DTO → morada nova (Id = 0: quem o dá é a base de dados).
    public static Morada ToEntity(this MoradaDto d) => d.AplicarEm(new Morada());

    // Copia os valores do DTO para uma morada que já existe (PUT), e devolve-a.
    public static Morada AplicarEm(this MoradaDto d, Morada m)
    {
        m.Rua = d.Rua.Trim();
        m.CodigoPostal = d.CodigoPostal.Trim();
        m.Localidade = d.Localidade.Trim();
        m.Distrito = d.Distrito.Trim();
        m.Pais = string.IsNullOrWhiteSpace(d.Pais) ? "Portugal" : d.Pais.Trim();
        return m;
    }

    // Matrícula: maiúsculas, e vazia passa a null (é opcional).
    public static string? Matricula(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim().ToUpperInvariant();
}
