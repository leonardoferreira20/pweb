namespace RCLAPI;

// Endereço da RESTfulAPI usado pelas duas aplicações (Web e MAUI).
// UsarTunel = true quando se testa num telemóvel/emulador através do Dev Tunnel.
public static class AppConfig
{
    public const bool UsarTunel = false;

    public const string ApiUrlLocal = "https://localhost:7171/";
    public const string ApiUrlTunel = "https://n3r62rtr-7171.uks1.devtunnels.ms/";

    public static string ApiUrl => UsarTunel ? ApiUrlTunel : ApiUrlLocal;

    public const string ApiClientName = "RESTfulAPI";
    public const string DevTunnelHeader = "X-Tunnel-Skip-AntiPhishing-Page";
}
