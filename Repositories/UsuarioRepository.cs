using GestaoUsuarios.Interfaces;
using GestaoUsuarios.Models;

namespace GestaoUsuarios.Repositories;

/// <summary>
/// Repositório em memória utilizando Dictionary com chave pelo Email do usuário,
/// permitindo lookup eficiente tanto por Id (via LINQ) quanto por Email (O(1)).
/// </summary>
public class UsuarioRepository : IUsuarioRepository
{
    private readonly Dictionary<string, Usuario> _store = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<Usuario?> ObterPorIdAsync(Guid id)
    {
        await _lock.WaitAsync();
        try
        {
            return _store.Values.FirstOrDefault(u => u.Id == id);
        }
        finally { _lock.Release(); }
    }

    public async Task<Usuario?> ObterPorEmailAsync(string email)
    {
        await _lock.WaitAsync();
        try
        {
            return _store.TryGetValue(email, out var usuario) ? usuario : null;
        }
        finally { _lock.Release(); }
    }

    public async Task<IEnumerable<Usuario>> ListarTodosAsync()
    {
        await _lock.WaitAsync();
        try
        {
            // LINQ: retorna snapshot ordenado
            return _store.Values
                .OrderBy(u => u.Nome)
                .ToList();
        }
        finally { _lock.Release(); }
    }

    public async Task<Usuario> AdicionarAsync(Usuario usuario)
    {
        await _lock.WaitAsync();
        try
        {
            _store[usuario.Email] = usuario;
            return usuario;
        }
        finally { _lock.Release(); }
    }

    public async Task<Usuario> AtualizarAsync(Usuario usuario)
    {
        await _lock.WaitAsync();
        try
        {
            _store[usuario.Email] = usuario;
            return usuario;
        }
        finally { _lock.Release(); }
    }
}
