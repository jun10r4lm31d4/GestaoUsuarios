using GestaoUsuarios.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestaoUsuarios.Filters;

/// <summary>
/// Filtro de ação que intercepta requisições com ModelState inválido
/// e retorna 400 com resposta padronizada antes de chegar ao controller.
/// </summary>
public class ValidacaoModelFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            var erros = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            var resposta = new ErroResponse
            {
                Mensagem = "Dados de entrada inválidos.",
                Detalhes = erros
            };

            context.Result = new BadRequestObjectResult(resposta);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
