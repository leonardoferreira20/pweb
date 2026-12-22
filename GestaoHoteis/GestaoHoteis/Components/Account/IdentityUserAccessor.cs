using GestaoHoteis.Data;
using Microsoft.AspNetCore.Identity;

namespace GestaoHoteis.Components.Account
{
    internal sealed class IdentityUserAccessor(UserManager<ApplicationUser> userManager, IdentityRedirectManager redirectManager)
    {
        public async Task<ApplicationUser> GetRequiredUserAsync(HttpContext context)
        {
            var user = await userManager.GetUserAsync(context.User);

            if (user is null)
            {
                redirectManager.RedirectToWithStatus("Account/InvalidUser", "Erro: a sua conta já não existe. Saia e volte a entrar.", context);
            }

            return user;
        }
    }
}
