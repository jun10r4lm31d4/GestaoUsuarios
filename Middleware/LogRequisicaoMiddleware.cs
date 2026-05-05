using System.Diagnostics;

namespace GestaoUsuarios.Middleware;

/// <summary>
/// Middleware customizado que registra cada requisição recebida
/// e adiciona o header X-Response-Time-Ms na resposta.
/// Também captura e loga exceções não tratadas.
/// </summary>
public class LogRequisicaoMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LogRequisicaoMiddleware> _logger;

    public LogRequisicaoMiddleware(RequestDelegate next, ILogger<LogRequisicaoMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8];
        var metodo = context.Request.Method;
        var caminho = context.Request.Path;

        _logger.LogInformation("[{RequestId}] → {Method} {Path}", requestId, metodo, caminho);

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex, "[{RequestId}] ✗ Exceção não tratada em {Method} {Path}", requestId, metodo, caminho);
            throw; // repropaga para o handler de exceções global
        }
        finally
        {
            sw.Stop();
            context.Response.Headers["X-Response-Time-Ms"] = sw.ElapsedMilliseconds.ToString();
            _logger.LogInformation("[{RequestId}] ← {StatusCode} em {Elapsed}ms",
                requestId, context.Response.StatusCode, sw.ElapsedMilliseconds);
        }
    }
}
