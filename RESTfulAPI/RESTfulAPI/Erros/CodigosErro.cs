namespace RESTfulAPI.Erros;

// Os códigos de erro da API: fazem parte do contrato com a app frontend.
// A app decide o que fazer pelo código (que nunca muda); mostra ao utilizador o "detail" (que pode mudar).
// Exemplo: se receber "CATEGORIA_COM_ALOJAMENTOS", a app pode oferecer-se para mostrar os alojamentos.
// São constantes (const): escreve-se CodigosErro.AlojamentoNomeRepetido, e um engano no nome
// dá erro de compilação, em vez de um texto errado que só se descobre na app.
public static class CodigosErro
{
    // Gerais: postos pelo ErrosApi quando o erro não traz um código mais específico.
    // 400: um ou mais campos não passaram nas validações (vem com "errors").
    public const string DadosInvalidos = "DADOS_INVALIDOS";
    // 400: o corpo do pedido nem sequer é JSON válido.
    public const string JsonInvalido = "JSON_INVALIDO";
    // 401: o pedido não traz token (header Authorization: Bearer ...).
    public const string NaoAutenticado = "NAO_AUTENTICADO";
    // 403: o token é válido, mas o utilizador não tem o perfil que o endpoint pede.
    public const string SemPermissao = "SEM_PERMISSAO";
    // 404: o endereço não existe.
    public const string NaoEncontrado = "NAO_ENCONTRADO";
    // 405: o endereço existe, mas não aceita este verbo (por exemplo, PATCH).
    public const string MetodoNaoPermitido = "METODO_NAO_PERMITIDO";
    // 409: o pedido choca com os dados que já existem.
    public const string Conflito = "CONFLITO";
    // 415: o corpo não vem como JSON (falta o Content-Type: application/json).
    public const string FormatoNaoSuportado = "FORMATO_NAO_SUPORTADO";
    // Outro 4xx sem código próprio.
    public const string PedidoInvalido = "PEDIDO_INVALIDO";
    // 500: um erro inesperado (uma exceção). Os detalhes ficam só na consola da API.
    public const string ErroInterno = "ERRO_INTERNO";

    // Categorias
    // 404: GET, PUT ou DELETE de uma categoria que não existe.
    public const string CategoriaNaoEncontrada = "CATEGORIA_NAO_ENCONTRADA";
    // 409: já há uma categoria com esse nome.
    public const string CategoriaNomeRepetido = "CATEGORIA_NOME_REPETIDO";
    // 409: não se apaga uma categoria que tem alojamentos (RN18).
    public const string CategoriaComAlojamentos = "CATEGORIA_COM_ALOJAMENTOS";
    // 400: um alojamento aponta para uma categoria que não existe.
    public const string CategoriaInexistente = "CATEGORIA_INEXISTENTE";

    // Modos de disponibilização (o mesmo raciocínio das categorias)
    public const string ModoNaoEncontrado = "MODO_NAO_ENCONTRADO";
    public const string ModoNomeRepetido = "MODO_NOME_REPETIDO";
    // 409: não se apaga um modo usado por alojamentos (RN30).
    public const string ModoEmUso = "MODO_EM_USO";
    public const string ModoInexistente = "MODO_INEXISTENTE";
    // 409: os modos "Reserva" e "Listagem" não mudam de nome nem se apagam (RN26, RN29).
    public const string ModoDaAplicacao = "MODO_DA_APLICACAO";

    // Alojamentos
    public const string AlojamentoNaoEncontrado = "ALOJAMENTO_NAO_ENCONTRADO";
    // 409: já há, na mesma unidade, um alojamento com esse nome.
    public const string AlojamentoNomeRepetido = "ALOJAMENTO_NOME_REPETIDO";
    // 409: não se apaga um alojamento que aparece em reservas (RN12).
    public const string AlojamentoComReservas = "ALOJAMENTO_COM_RESERVAS";
    // 409: com menos unidades ou menos capacidade, as reservas já feitas deixavam de caber (RN46, RN74).
    public const string ReservasNaoCabem = "RESERVAS_NAO_CABEM";

    // Unidades hoteleiras, regimes e características (só leitura nesta etapa)
    public const string HotelNaoEncontrado = "HOTEL_NAO_ENCONTRADO";
    public const string HotelInexistente = "HOTEL_INEXISTENTE";
    public const string RegimeNaoEncontrado = "REGIME_NAO_ENCONTRADO";
    // 400: um dos regimes do alojamento não existe.
    public const string RegimeInexistente = "REGIME_INEXISTENTE";
    // 400: os regimes escolhidos existem, mas nenhum está ativo (RN32, RN35).
    public const string SemRegimeAtivo = "SEM_REGIME_ATIVO";
    public const string CaracteristicaNaoEncontrada = "CARACTERISTICA_NAO_ENCONTRADA";
    public const string CaracteristicaInexistente = "CARACTERISTICA_INEXISTENTE";

    // Imagens (o campo "imagem" do POST e do PUT de alojamentos) e base de dados
    // 400: a imagem não é Base64 válido, ou não é uma imagem PNG, JPEG, GIF ou WebP.
    public const string ImagemInvalida = "IMAGEM_INVALIDA";
    // 400: a imagem tem mais de 2 MB.
    public const string ImagemDemasiadoGrande = "IMAGEM_DEMASIADO_GRANDE";
    // 409: a base de dados recusou a gravação (raro: dois pedidos ao mesmo tempo, por exemplo).
    public const string GravacaoRecusada = "GRAVACAO_RECUSADA";

    // ---------- Etapa 7: autenticação (ficha 8, parte B) ----------
    // 401: o token de acesso passou da validade ("exp"). A app pede outro com o refresh token.
    public const string TokenExpirado = "TOKEN_EXPIRADO";
    // 401: o token não é válido: foi alterado (a assinatura não confere), não foi emitido por esta API,
    // ou não é para esta aplicação. Pedir outro não adianta: é preciso entrar outra vez.
    public const string TokenInvalido = "TOKEN_INVALIDO";
    // 401: email ou palavra-passe errados (de propósito, não se diz qual dos dois).
    public const string CredenciaisInvalidas = "CREDENCIAIS_INVALIDAS";
    // 401: o refresh token já não vale (expirou, já foi usado, ou a sessão foi terminada).
    public const string SessaoExpirada = "SESSAO_EXPIRADA";
    // 403: a conta existe, mas ainda não foi aprovada por um funcionário (estado Pendente, RN57 e RN58).
    public const string ContaPendente = "CONTA_PENDENTE";
    // 403: a conta foi desativada (estado Inativo, RN57).
    public const string ContaInativa = "CONTA_INATIVA";
    // 404: o token é válido, mas a conta já foi apagada.
    public const string ContaNaoEncontrada = "CONTA_NAO_ENCONTRADA";
    // 409: já existe uma conta com este email.
    public const string EmailRepetido = "EMAIL_REPETIDO";
    // 400: a palavra-passe não cumpre as regras do Identity.
    public const string PasswordFraca = "PASSWORD_FRACA";

    // ---------- Etapa 8: reservas (ficha 8, parte C) ----------
    // 400: a data de entrada é anterior a hoje (RN71).
    public const string DataEntradaPassada = "DATA_ENTRADA_PASSADA";
    // 400: a data de saída não é posterior à de entrada (RN71).
    public const string DatasInvalidas = "DATAS_INVALIDAS";
    // 400: a estadia tem mais noites do que o máximo aceite.
    public const string EstadiaDemasiadoLonga = "ESTADIA_DEMASIADO_LONGA";
    // 400: o mesmo alojamento aparece em duas linhas (junta-se numa só, com mais unidades).
    public const string AlojamentoRepetido = "ALOJAMENTO_REPETIDO";
    // 400: alojamentos de unidades hoteleiras diferentes na mesma reserva (RN68).
    public const string UnidadesDiferentes = "UNIDADES_DIFERENTES";
    // 409: o alojamento existe, mas já não se pode reservar: inativo, a unidade inativa, ou em modo Listagem (RN72).
    public const string AlojamentoNaoReservavel = "ALOJAMENTO_NAO_RESERVAVEL";
    // 400: mais unidades do que o alojamento tem.
    public const string QuantidadeInvalida = "QUANTIDADE_INVALIDA";
    // 400: o regime alimentar não é oferecido por este alojamento, ou está inativo (RN73, RN35).
    public const string RegimeNaoOferecido = "REGIME_NAO_OFERECIDO";
    // 400: mais hóspedes do que a capacidade vezes as unidades (RN74).
    public const string HospedesExcedemCapacidade = "HOSPEDES_EXCEDEM_CAPACIDADE";
    // 409: não há unidades livres suficientes em todas as noites (RN46, RN47).
    public const string SemDisponibilidade = "SEM_DISPONIBILIDADE";
    // 400: a conta não tem morada e o pedido não trouxe outra (RN41).
    public const string MoradaEmFalta = "MORADA_EM_FALTA";
    // 400: a conta não tem NIF (RN64): a fatura precisa dele.
    public const string NifEmFalta = "NIF_EM_FALTA";
    // 404: a reserva não existe, ou é de outro cliente.
    public const string ReservaNaoEncontrada = "RESERVA_NAO_ENCONTRADA";
}
