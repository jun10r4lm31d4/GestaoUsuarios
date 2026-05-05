using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestaoUsuarios.DTOs;

// ── Requests ──────────────────────────────────────────────

public class CriarUsuarioRequest
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [MinLength(6, ErrorMessage = "Senha deve ter ao menos 6 caracteres")]
    [JsonPropertyName("senha")]
    public string Senha { get; set; } = string.Empty;

    [JsonPropertyName("cargo")]
    public string? Cargo { get; set; }
}

public class AtualizarUsuarioRequest
{
    [JsonPropertyName("nome")]
    public string? Nome { get; set; }

    [JsonPropertyName("cargo")]
    public string? Cargo { get; set; }
}

// ── Responses ─────────────────────────────────────────────

public class UsuarioResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("ativo")]
    public bool Ativo { get; set; }

    [JsonPropertyName("criado_em")]
    public string CriadoEm { get; set; } = string.Empty;

    [JsonPropertyName("atualizado_em")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AtualizadoEm { get; set; }

    [JsonPropertyName("cargo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Cargo { get; set; }
}

public class ApiResponse<T>
{
    [JsonPropertyName("dados_resposta")]
    public T? DadosResposta { get; set; }

    [JsonPropertyName("timestamp_resposta")]
    public string TimestampResposta { get; set; } = string.Empty;

    [JsonPropertyName("tempo_da_resposta")]
    public string TempoDaResposta { get; set; } = string.Empty;
}

public class ErroResponse
{
    [JsonPropertyName("mensagem")]
    public string Mensagem { get; set; } = string.Empty;

    [JsonPropertyName("detalhes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Detalhes { get; set; }
}
