using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

// Os pedidos de /api/auth que criam contas e abrem, renovam e fecham sessões.
// Nenhum leva token de acesso: para entrar ainda não há, e para renovar já expirou.
public interface IAutenticacaoApi
{
    // POST /api/auth/registar: cria a conta de cliente, no estado Pendente (RN58).
    Task<ResultadoApi> RegistarAsync(RegistarDto dados);

    // POST /api/auth/entrar: os tokens e o utilizador. Só contas com o perfil Cliente (RN59).
    Task<ResultadoApi<SessaoDto>> EntrarAsync(EntrarDto dados);

    // POST /api/auth/renovar: um par novo (o refresh token enviado deixa de valer).
    Task<ResultadoApi<SessaoDto>> RenovarAsync(string refreshToken);

    // POST /api/auth/sair: o refresh token deixa de valer.
    Task<ResultadoApi> SairAsync(string refreshToken);
}
