using Microsoft.Extensions.Logging;
using RCLAPI;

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

		// HttpClient com nome para chamar a RESTfulAPI (endereço em RCLAPI/AppConfig.cs)
		builder.Services.AddHttpClient(AppConfig.ApiClientName, client =>
		{
			client.BaseAddress = new Uri(AppConfig.ApiUrl);
			client.DefaultRequestHeaders.Add(AppConfig.DevTunnelHeader, "true");
		});

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
