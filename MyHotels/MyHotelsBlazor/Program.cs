using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MyHotelsBlazor.Components;
using MyHotelsBlazor.Sessao;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpClient com nome para chamar a RESTfulAPI (endereço em RCLAPI/AppConfig.cs).
// Timeout: ao fim de 15 segundos sem resposta, desiste (o cliente vê "está a demorar a responder").
builder.Services.AddHttpClient(AppConfig.ApiClientName, client =>
{
    client.BaseAddress = new Uri(AppConfig.ApiUrl);
    client.DefaultRequestHeaders.Add(AppConfig.DevTunnelHeader, "true");
    client.Timeout = TimeSpan.FromSeconds(15);
});

// Os serviços que falam com a API (RCLAPI). As páginas pedem a interface; aqui diz-se qual a classe.
builder.Services.AddScoped<IHoteisApi, HoteisApi>();
builder.Services.AddScoped<IAlojamentosApi, AlojamentosApi>();
builder.Services.AddScoped<ICategoriasApi, CategoriasApi>();

// O que fica guardado no dispositivo (localStorage) e a lista de reserva de quem não tem conta.
// Scoped: na Web, um por ligação ao browser (cada cliente tem a sua lista).
builder.Services.AddScoped<IArmazenamentoLocal, ArmazenamentoLocal>();
builder.Services.AddScoped<IListaReservaEstado, ListaReservaLocal>();

// As notificações do canto do ecrã (RCLComum).
builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

// ---------- Etapa 7 (ficha 8, parte B): a sessão na Web (padrão BFF) ----------
// Este projeto é um SERVIDOR: os componentes correm aqui, e o browser só desenha o que recebe pelo SignalR.
// Por isso é ele que fala com a API e guarda os tokens (na memória); o browser só leva um cookie.

// Os pedidos de /api/auth (registar, entrar, renovar, sair) e "a minha conta" (com token).
builder.Services.AddScoped<IAutenticacaoApi, AutenticacaoApi>();
builder.Services.AddScoped<IContaApi, ContaApi>();
// Etapa 8: as reservas do cliente (simular, finalizar e pagar, consultar).
builder.Services.AddScoped<IReservasApi, ReservasApi>();

// O cofre das sessões: Singleton, um para o servidor inteiro.
builder.Services.AddSingleton<ArmazemSessoes>();

// A sessão de cada separador (o ApiClienteBase pede-a para juntar o token aos pedidos).
builder.Services.AddScoped<ISessaoUtilizador, SessaoWeb>();

// O cookie de sessão. Leva só o número da gaveta do cofre e os dados para o "Olá, Ana" (cifrados).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "MyHotels.Sessao";
        // HttpOnly: o JavaScript do browser não o consegue ler (um script malicioso não o rouba).
        options.Cookie.HttpOnly = true;
        // Secure: só viaja por https.
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        // SameSite Lax: não vai em pedidos feitos por outros sites (protege contra CSRF),
        // mas vai quando o cliente chega por um link (por exemplo, de um email).
        options.Cookie.SameSite = SameSiteMode.Lax;
        // Dura o mesmo que o refresh token (7 dias). Depois disso, a sessão já não se podia renovar.
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.LoginPath = "/conta/entrar";
        // Quem abre uma página com [Authorize] sem sessão (por exemplo, /conta/perfil escrito no browser)
        // é mandado para /conta/entrar?voltar=/conta/perfil: o mesmo nome que a página Entrar e o IrParaEntrar usam
        // (por omissão seria ?ReturnUrl=).
        options.ReturnUrlParameter = "voltar";
        // Em cada pedido HTTP: o cookie é válido, mas a gaveta ainda existe? (ver ArmazemSessoes)
        options.Events.OnValidatePrincipal = ArmazemSessoes.ValidarCookieAsync;
    });
builder.Services.AddAuthorization();

// O estado de autenticação (quem é o utilizador) passa em cascata a todos os componentes:
// é o que o <AuthorizeView> do TopBar e o <AuthorizeRouteView> do Routes leem.
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Um endereço escrito no browser que nenhuma página tem: o servidor responderia 404 com uma
// página em branco. Assim, mostra a página "Página não encontrada" (RCLComum/Shared/NaoEncontrada.razor).
app.UseStatusCodePagesWithReExecute("/nao-encontrada");

app.UseHttpsRedirection();

app.UseStaticFiles();

// Etapa 7: lê o cookie (quem és) e verifica as permissões. Antes do UseAntiforgery.
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

// Etapa 7: sair. Um endpoint normal (não é uma página): o browser faz GET /conta/sair,
// e a resposta apaga o cookie e manda-o de volta para o início.
app.MapGet("/conta/sair", async (HttpContext http, ArmazemSessoes armazem, IAutenticacaoApi autenticacao) =>
{
    // 1. Tira a gaveta do cofre e avisa a API (o refresh token deixa de valer).
    var numero = http.User.FindFirst(Identidade.ClaimSessao)?.Value;
    if (numero is not null && armazem.Remover(numero) is { } sessao)
        await autenticacao.SairAsync(sessao.Tokens.RefreshToken);

    // 2. Apaga o cookie (a resposta leva um cookie vazio, já expirado) e volta ao início.
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect("~/");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(RCLComum._Imports).Assembly,
        typeof(RCLAlojamentos._Imports).Assembly,
        typeof(RCLReservas._Imports).Assembly);

app.Run();
