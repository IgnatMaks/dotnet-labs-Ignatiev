using Microsoft.AspNetCore.Diagnostics;
using System.ComponentModel.DataAnnotations;

namespace Shop.Api;

public class AppExceptionHandler(ILogger<AppExceptionHandler> log)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context,
        Exception error, CancellationToken ct)
    {
        var status = error switch
        {
            ValidationException => 400,
            ForbiddenException => 403,
            NotFoundException => 404,
            ConflictException => 409,
            BusinessRuleException => 422,
            _ => 500
        };
        if (status == 500)
            log.LogError(error, "Помилка сервера на {Path}", context.Request.Path);
        else
            log.LogWarning("HTTP {Code} для {Path}: {Message}",
                status, context.Request.Path, error.Message);

        var detail = status == 500 ? "Внутрішня помилка сервера." : error.Message;
        await Results.Problem(statusCode: status, detail: detail).ExecuteAsync(context);
        return true;
    }
}
