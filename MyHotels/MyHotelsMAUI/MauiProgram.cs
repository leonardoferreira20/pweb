using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MyHotelsMAUI.Sessao;
using RCLAPI;
using RCLAPI.Servicos;
using RCLComum.Servicos;

namespace MyHotelsMAUI;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

		// HttpClient com nome para chamar a RESTfulAPI (endereço em RCLAPI/AppConfig.cs).
		// Timeout: ao fim de 15 segundos sem resposta, desiste (o cliente vê "está a demorar a responder").
		builder.Services.AddHttpClient(AppConfig.ApiClientName, client =>
		{
			client.BaseAddress = new Uri(AppConfig.ApiUrl);
			client.DefaultRequestHeaders.Add(AppConfig.DevTunnelHeader, "true");
			client.Timeout = TimeSpan.FromSeconds(15);
		});

		// Os mesmos serviços da Web (ver MyHotelsBlazor/Program.cs).
		// Scoped: no MAUI há uma só "ligação" (a app), por isso fica um objeto de cada para a app inteira.
		builder.Services.AddScoped<IHoteisApi, HoteisApi>();
		builder.Services.AddScoped<IAlojamentosApi, AlojamentosApi>();
		builder.Services.AddScoped<ICategoriasApi, CategoriasApi>();

		// O localStorage também existe dentro do BlazorWebView: a lista de reserva fica no telemóvel.
		builder.Services.AddScoped<IArmazenamentoLocal, ArmazenamentoLocal>();
		builder.Services.AddScoped<IListaReservaEstado, ListaReservaLocal>();

		builder.Services.AddScoped<INotificacoes, ServicoNotificacoes>();

		// ---------- Etapa 7 (ficha 8, parte B): a sessão no MAUI ----------
		// Sem servidor do frontend: a app fala diretamente com a API e guarda os tokens no SecureStorage.

		// Os pedidos de /api/auth (registar, entrar, renovar, sair) e "a minha conta" (com token).
		builder.Services.AddScoped<IAutenticacaoApi, AutenticacaoApi>();
		builder.Services.AddScoped<IContaApi, ContaApi>();
		// Etapa 8: as reservas do cliente (simular, finalizar e pagar, consultar).
		builder.Services.AddScoped<IReservasApi, ReservasApi>();

		// A sessão: um só objeto, pedido por dois nomes. A página Entrar pede SessaoMaui (para o EntrarAsync);
		// o ApiClienteBase e o TopBar pedem ISessaoUtilizador. As duas linhas dão o MESMO objeto.
		builder.Services.AddScoped<SessaoMaui>();
		builder.Services.AddScoped<ISessaoUtilizador>(servicos => servicos.GetRequiredService<SessaoMaui>());

		// Quem é o utilizador, para o <AuthorizeView> (na Web, o ASP.NET Core já traz um; aqui é o nosso).
		builder.Services.AddScoped<AuthenticationStateProvider, EstadoAutenticacaoMaui>();
		builder.Services.AddAuthorizationCore();
		builder.Services.AddCascadingAuthenticationState();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
