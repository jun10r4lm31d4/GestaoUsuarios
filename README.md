# API Gestão de Usuários

API web em .NET 8 para gerenciamento de usuários, desenvolvida como projeto final dos módulos de POO II, Técnicas de Programação I e Programação Web II.

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)

Verifique com:

```bash
dotnet --version
# deve exibir 8.x.x
```

---

## Como executar

```bash
# 1. Clone ou extraia o projeto
cd GestaoUsuarios

# 2. Restaure as dependências
dotnet restore

# 3. Execute a aplicação
dotnet run
```

A API ficará disponível em:

- `http://localhost:5000`
- `https://localhost:5001`

---

## Endpoints disponíveis

| Método | Rota                    | Descrição                        |
|--------|-------------------------|----------------------------------|
| POST   | /api/v1/usuarios        | Cadastrar novo usuário           |
| GET    | /api/v1/usuarios        | Listar todos os usuários         |
| GET    | /api/v1/usuarios/{id}   | Buscar usuário por ID            |
| PUT    | /api/v1/usuarios/{id}   | Atualizar dados do usuário       |
| DELETE | /api/v1/usuarios/{id}   | Desativar usuário (soft delete)  |

---

## Exemplos de requisição e resposta

### POST /api/v1/usuarios

**Requisição:**
```json
{
    "nome": "João Silva",
    "email": "joao.silva@empresa.com",
    "senha": "Senha@123",
    "cargo": "Desenvolvedor"
}
```

**Resposta (201 Created):**
```json
{
    "dados_resposta": {
        "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        "nome": "João Silva",
        "email": "joao.silva@empresa.com",
        "ativo": true,
        "criado_em": "05/01/2025 14:30:00",
        "cargo": "Desenvolvedor"
    },
    "timestamp_resposta": "05/01/2025 14:30:00",
    "tempo_da_resposta": "12 ms"
}
```

### GET /api/v1/usuarios

**Resposta (200 OK):**
```json
{
    "dados_resposta": [
        {
            "id": "3fa85f64-...",
            "nome": "João Silva",
            "email": "joao.silva@empresa.com",
            "ativo": true,
            "criado_em": "05/01/2025 14:30:00",
            "cargo": "Desenvolvedor"
        }
    ],
    "timestamp_resposta": "05/01/2025 14:31:00",
    "tempo_da_resposta": "3 ms"
}
```

### PUT /api/v1/usuarios/{id}

**Requisição:**
```json
{
    "nome": "João da Silva",
    "cargo": "Desenvolvedor Sênior"
}
```

### DELETE /api/v1/usuarios/{id}

Retorna `204 No Content`. O registro permanece no armazenamento com `ativo: false`.

---

## Proteção de senha

A senha é processada pelo `PasswordHasher<T>` do ASP.NET Core Identity, que aplica **PBKDF2 com HMAC-SHA512**, salt aleatório e múltiplas iterações. A senha em texto puro jamais é persitida. O campo `senha_hash` nunca é exposto nas respostas da API.

Para verificação, o `IPasswordHasher.Verificar(senha, hash)` pode ser usado futuramente em um endpoint de login.

---

## Configuração CORS

O domínio liberado está em `appsettings.json`:

```json
"Cors": {
    "AllowedOrigins": [
        "https://brunotrbr.github.io",
        "http://brunotrbr.github.io"
    ],
    "PolicyName": "FrontendPolicy"
}
```

Para adicionar origens sem alterar código, basta editar o arquivo de configuração.
