using Microsoft.AspNetCore.Identity;

namespace GestaoHoteis.Components.Account;

// As mensagens de erro do Identity, em português (o mesmo desenho da classe com este nome na RESTfulAPI).
// Aparecem nas páginas de registo, de mudar a palavra-passe e de mudar o email.
// Ligado no Program.cs com .AddErrorDescriber<ErrosIdentityPt>().
public class ErrosIdentityPt : IdentityErrorDescriber
{
    private static IdentityError Erro(string codigo, string descricao) => new() { Code = codigo, Description = descricao };

    public override IdentityError DefaultError() =>
        Erro(nameof(DefaultError), "Ocorreu um erro inesperado.");

    public override IdentityError ConcurrencyFailure() =>
        Erro(nameof(ConcurrencyFailure), "A conta foi alterada entretanto. Tente outra vez.");

    public override IdentityError PasswordMismatch() =>
        Erro(nameof(PasswordMismatch), "A palavra-passe atual está errada.");

    public override IdentityError InvalidToken() =>
        Erro(nameof(InvalidToken), "O código não é válido ou já expirou.");

    public override IdentityError PasswordTooShort(int length) =>
        Erro(nameof(PasswordTooShort), $"A palavra-passe tem de ter pelo menos {length} caracteres.");

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        Erro(nameof(PasswordRequiresUniqueChars), $"A palavra-passe tem de ter pelo menos {uniqueChars} caracteres diferentes.");

    public override IdentityError PasswordRequiresDigit() =>
        Erro(nameof(PasswordRequiresDigit), "A palavra-passe tem de ter pelo menos um algarismo (0-9).");

    public override IdentityError PasswordRequiresLower() =>
        Erro(nameof(PasswordRequiresLower), "A palavra-passe tem de ter pelo menos uma letra minúscula (a-z).");

    public override IdentityError PasswordRequiresUpper() =>
        Erro(nameof(PasswordRequiresUpper), "A palavra-passe tem de ter pelo menos uma letra maiúscula (A-Z).");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Erro(nameof(PasswordRequiresNonAlphanumeric), "A palavra-passe tem de ter pelo menos um símbolo (por exemplo ! ou .).");

    public override IdentityError DuplicateEmail(string email) =>
        Erro(nameof(DuplicateEmail), $"Já existe uma conta com o email {email}.");

    public override IdentityError DuplicateUserName(string userName) =>
        Erro(nameof(DuplicateUserName), $"Já existe uma conta com o email {userName}.");

    public override IdentityError InvalidEmail(string? email) =>
        Erro(nameof(InvalidEmail), $"O email {email} não é válido.");

    public override IdentityError InvalidUserName(string? userName) =>
        Erro(nameof(InvalidUserName), $"O email {userName} não é válido.");

    public override IdentityError LoginAlreadyAssociated() =>
        Erro(nameof(LoginAlreadyAssociated), "Esse serviço já está ligado a outra conta.");

    public override IdentityError UserAlreadyHasPassword() =>
        Erro(nameof(UserAlreadyHasPassword), "A conta já tem palavra-passe.");
}
