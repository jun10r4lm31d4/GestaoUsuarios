using GestaoUsuarios.DTOs;
using GestaoUsuarios.Interfaces;
using GestaoUsuarios.Models;

namespace GestaoUsuarios.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly IPasswordHasher _passwordHasher;

    public UsuarioService(IUsuarioRepository repository, IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UsuarioResponse> CriarAsync(CriarUsuarioRequest request)
    {
        var existente = await _repository.ObterPorEmailAsync(request.Email);
        if (existente is not null)
            throw new InvalidOperationException($"Já existe um usuário com o email '{request.Email}'.");

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            SenhaHash = _passwordHasher.Hash(request.Senha),
            Ativo = true,
            CriadoEm = DateTime.UtcNow,
            Cargo = request.Cargo?.Trim()
        };

        var criado = await _repository.AdicionarAsync(usuario);
        return MapearParaResponse(criado);
    }

    public async Task<IEnumerable<UsuarioResponse>> ListarAsync()
    {
        var usuarios = await _repository.ListarTodosAsync();
        // LINQ: projeta para DTO de resposta
        return usuarios.Select(MapearParaResponse);
    }

    public async Task<UsuarioResponse> ObterPorIdAsync(Guid id)
    {
        var usuario = await _repository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com Id '{id}' não encontrado.");

        return MapearParaResponse(usuario);
    }

    public async Task<UsuarioResponse> AtualizarAsync(Guid id, AtualizarUsuarioRequest request)
    {
        var usuario = await _repository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com Id '{id}' não encontrado.");

        if (!usuario.Ativo)
            throw new InvalidOperationException("Não é possível atualizar um usuário desativado.");

        if (!string.IsNullOrWhiteSpace(request.Nome))
            usuario.Nome = request.Nome.Trim();

        if (request.Cargo is not null)
            usuario.Cargo = string.IsNullOrWhiteSpace(request.Cargo) ? null : request.Cargo.Trim();

        usuario.AtualizadoEm = DateTime.UtcNow;

        var atualizado = await _repository.AtualizarAsync(usuario);
        return MapearParaResponse(atualizado);
    }

    public async Task DesativarAsync(Guid id)
    {
        var usuario = await _repository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com Id '{id}' não encontrado.");

        if (!usuario.Ativo)
            throw new InvalidOperationException("Usuário já está desativado.");

        usuario.Ativo = false;
        usuario.AtualizadoEm = DateTime.UtcNow;

        await _repository.AtualizarAsync(usuario);
    }

    // ── Mapeamento ─────────────────────────────────────────
    private static UsuarioResponse MapearParaResponse(Usuario u) => new()
    {
        Id = u.Id,
        Nome = u.Nome,
        Email = u.Email,
        Ativo = u.Ativo,
        CriadoEm = FormatarData(u.CriadoEm),
        AtualizadoEm = u.AtualizadoEm.HasValue ? FormatarData(u.AtualizadoEm.Value) : null,
        Cargo = u.Cargo
    };

    private static string FormatarData(DateTime dt) =>
        dt.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
}
