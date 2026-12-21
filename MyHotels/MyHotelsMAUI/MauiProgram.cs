using Microsoft.Extensions.Logging;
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

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
