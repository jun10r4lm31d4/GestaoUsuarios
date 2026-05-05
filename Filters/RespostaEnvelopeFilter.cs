using System.Diagnostics;
using GestaoUsuarios.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestaoUsuarios.Filters;

/// <summary>
/// Filtro de ação que envolve a resposta de sucesso no envelope padronizado ApiResponse,
/// adicionando timestamp e tempo de resposta conforme especificação do projeto.
/// </summary>
public class RespostaEnvelopeFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        // Só envelopa resultados bem-sucedidos (ObjectResult com status 2xx)
        if (context.Result is ObjectResult objectResult
            && objectResult.StatusCode is >= 200 and < 300)
        {
            // Recupera o tempo medido pelo middleware (via header interno temporário)
            var tempoMs = context.HttpContext.Items["ElapsedMs"] is long ms ? ms : 0L;

            var envelope = new ApiResponse<object>
            {
                DadosResposta = objectResult.Value,
                TimestampResposta = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                TempoDaResposta = $"{tempoMs} ms"
            };

            context.Result = new ObjectResult(envelope)
            {
                StatusCode = objectResult.StatusCode
            };
        }

        await next();
    }
}
