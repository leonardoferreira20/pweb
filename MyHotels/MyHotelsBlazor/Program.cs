using MyHotelsBlazor.Components;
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
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(RCLComum._Imports).Assembly,
        typeof(RCLAlojamentos._Imports).Assembly,
        typeof(RCLReservas._Imports).Assembly);

app.Run();
