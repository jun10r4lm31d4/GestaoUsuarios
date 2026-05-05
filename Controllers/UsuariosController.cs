using GestaoUsuarios.DTOs;
using GestaoUsuarios.Filters;
using GestaoUsuarios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestaoUsuarios.Controllers;

/// <summary>
/// Controller de usuários com roteamento versionado (/api/v1/usuarios).
/// Demonstra rotas customizadas: versionamento de API e rota nomeada para obter por ID.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[ServiceFilter(typeof(RespostaEnvelopeFilter))]
[ServiceFilter(typeof(ValidacaoModelFilter))]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;
    private readonly ILogger<UsuariosController> _logger;

    public UsuariosController(IUsuarioService service, ILogger<UsuariosController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // POST /api/v1/usuarios
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] CriarUsuarioRequest request)
    {
        _logger.LogInformation("Criando usuário com email {Email}", request.Email);
        var usuario = await _service.CriarAsync(request);
        // Rota nomeada "ObterUsuarioPorId" usada para montar o Location header
        return CreatedAtRoute("ObterUsuarioPorId", new { id = usuario.Id }, usuario);
    }

    // GET /api/v1/usuarios
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UsuarioResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var usuarios = await _service.ListarAsync();
        return Ok(usuarios);
    }

    // GET /api/v1/usuarios/{id}
    [HttpGet("{id:guid}", Name = "ObterUsuarioPorId")]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var usuario = await _service.ObterPorIdAsync(id);
        return Ok(usuario);
    }

    // PUT /api/v1/usuarios/{id}
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<UsuarioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarUsuarioRequest request)
    {
        _logger.LogInformation("Atualizando usuário {Id}", id);
        var usuario = await _service.AtualizarAsync(id, request);
        return Ok(usuario);
    }

    // DELETE /api/v1/usuarios/{id}  →  desativação lógica (não remove do banco)
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desativar(Guid id)
    {
        _logger.LogInformation("Desativando usuário {Id}", id);
        await _service.DesativarAsync(id);
        return NoContent();
    }
}
