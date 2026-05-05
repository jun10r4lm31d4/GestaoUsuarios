using GestaoUsuarios.DTOs;

namespace GestaoUsuarios.Interfaces;

public interface IUsuarioService
{
    Task<UsuarioResponse> CriarAsync(CriarUsuarioRequest request);
    Task<IEnumerable<UsuarioResponse>> ListarAsync();
    Task<UsuarioResponse> ObterPorIdAsync(Guid id);
    Task<UsuarioResponse> AtualizarAsync(Guid id, AtualizarUsuarioRequest request);
    Task DesativarAsync(Guid id);
}
