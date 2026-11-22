using CicloHelper.Application.Common;

namespace CicloHelper.Application.Authentication;

public static class AuthErrors
{
    public static readonly Error InvalidEmailFormat = new("AUTH.INVALID_EMAIL", "Formato de e-mail inválido.");
    public static readonly Error InvalidCodeFormat = new("AUTH.INVALID_CODE_FORMAT", "Código deve ter 6 dígitos numéricos.");
    public static readonly Error CodeNotFoundOrExpired = new("AUTH.CODE_NOT_FOUND", "Código não encontrado ou expirado.");
    public static readonly Error InvalidCode = new("AUTH.INVALID_CODE", "Código inválido.");
    public static readonly Error MaxAttemptsExceeded = new("AUTH.MAX_ATTEMPTS", "Número máximo de tentativas excedido. Solicite um novo código.");
    public static readonly Error TooManyRequests = new("AUTH.TOO_MANY_REQUESTS", "Muitas solicitações. Aguarde antes de tentar novamente.");
    public static readonly Error EmailSendFailed = new("AUTH.EMAIL_SEND_FAILED", "Falha ao enviar e-mail. Tente novamente mais tarde.");
    public static readonly Error AdminNotAllowed = new("AUTH.ADMIN_NOT_ALLOWED", "Contas administrativas não podem usar este método de acesso.");
    public static readonly Error SessionNotFound = new("AUTH.SESSION_NOT_FOUND", "Sessão não encontrada.");
    public static readonly Error Unauthorized = new("AUTH.UNAUTHORIZED", "Não autorizado.");
}
