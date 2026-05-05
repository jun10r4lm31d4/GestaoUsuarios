using GestaoUsuarios.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GestaoUsuarios.Services;

/// <summary>
/// Implementa hashing seguro de senha usando o PasswordHasher do ASP.NET Core Identity,
/// que aplica PBKDF2 com HMAC-SHA512, salt aleatório e múltiplas iterações.
/// Não armazena senha em texto puro em nenhum momento.
/// </summary>
public class PasswordHasherService : IPasswordHasher
{
    // Usamos um tipo fictício apenas para aproveitar a implementação do framework
    private readonly PasswordHasher<object> _hasher = new();
    private static readonly object _dummyUser = new();

    public string Hash(string senha)
    {
        return _hasher.HashPassword(_dummyUser, senha);
    }

    public bool Verificar(string senha, string hash)
    {
        var result = _hasher.VerifyHashedPassword(_dummyUser, hash, senha);
        return result != PasswordVerificationResult.Failed;
    }
}
