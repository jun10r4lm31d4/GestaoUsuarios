# Documentação Técnica — Arquitetura da Solução

## Visão geral

A API segue uma arquitetura em camadas, separando claramente responsabilidades e facilitando extensão sem quebra do comportamento existente.

```
┌─────────────────────────────────────────┐
│             HTTP Request                │
└─────────────────────┬───────────────────┘
                      │
┌─────────────────────▼───────────────────┐
│         Pipeline de Middlewares         │
│  LogRequisicaoMiddleware (customizado)  │
│  ExceptionHandler (global)             │
│  CORS                                   │
└─────────────────────┬───────────────────┘
                      │
┌─────────────────────▼───────────────────┐
│               Filtros                   │
│  ValidacaoModelFilter  (IActionFilter)  │
│  RespostaEnvelopeFilter (IResultFilter) │
└─────────────────────┬───────────────────┘
                      │
┌─────────────────────▼───────────────────┐
│            Controllers                  │
│         UsuariosController              │
│  (roteamento, binding, HTTP verbs)      │
└─────────────────────┬───────────────────┘
                      │
┌─────────────────────▼───────────────────┐
│              Services                   │
│           UsuarioService                │
│  (regras de negócio, validações,        │
│   mapeamento de domínio para DTO)       │
└──────────┬──────────┬───────────────────┘
           │          │
┌──────────▼──┐  ┌────▼─────────────────┐
│ Repository  │  │   PasswordHasher     │
│ (IUsuario   │  │   Service            │
│  Repository)│  │ (IPasswordHasher)    │
└──────────┬──┘  └──────────────────────┘
           │
┌──────────▼──────────────────────────────┐
│     Armazenamento em memória            │
│  Dictionary<string, Usuario>            │
│  (chave = email, case-insensitive)      │
└─────────────────────────────────────────┘
```

---

## Decisões técnicas

### Chave do dicionário

O dicionário usa o **email** como chave (com `StringComparer.OrdinalIgnoreCase`), pois é o identificador de login e é garantidamente único. Isso permite busca por email em O(1). Busca por `Guid` usa LINQ sobre os valores.

### Separação de responsabilidades

| Camada | Responsabilidade |
|--------|-----------------|
| **Controller** | Receber requisição HTTP, fazer binding, devolver HTTP response |
| **Service** | Regras de negócio, validação de unicidade, mapeamento para DTO |
| **Repository** | Acesso ao armazenamento (substituível por EF Core sem alterar Service) |
| **PasswordHasher** | Isolado via `IPasswordHasher` — pode trocar algoritmo sem impacto |

### Interfaces e SOLID

- `IUsuarioService`, `IUsuarioRepository` e `IPasswordHasher` permitem injeção de dependência e facilitam testes unitários com mocks.
- O princípio **Open/Closed** é respeitado: para trocar o banco de dados, basta criar um novo `IUsuarioRepository`; para trocar o algoritmo de hash, uma nova `IPasswordHasher`.

### Middleware customizado

`LogRequisicaoMiddleware` registra `[RequestId] → METHOD /path` na entrada e `[RequestId] ← StatusCode em Xms` na saída, além de expor o header `X-Response-Time-Ms` ao cliente.

### Filtros

- **`ValidacaoModelFilter`** (`IActionFilter`): Intercepta requisições antes do controller quando o `ModelState` é inválido, retornando 400 com lista detalhada de erros por campo.
- **`RespostaEnvelopeFilter`** (`IAsyncResultFilter`): Envolve qualquer resposta 2xx no envelope `{ dados_resposta, timestamp_resposta, tempo_da_resposta }` conforme especificação.

### Serialização JSON

Configurado via `AddJsonOptions`:
- `PropertyNamingPolicy = SnakeCaseLower` → campos em `snake_case`
- `DefaultIgnoreCondition = WhenWritingNull` → campos nulos omitidos
- Datas formatadas como `dd/MM/yyyy HH:mm:ss` no service antes da serialização

### Programação assíncrona

Todos os métodos do repositório e do service usam `async/await` com `Task<T>`. O repositório usa `SemaphoreSlim` para thread safety no acesso ao dicionário, já que a API pode receber requisições concorrentes.

### Configuração externa

Domínios CORS lidos de `appsettings.json` via `IConfiguration.GetSection("Cors").Get<CorsSettings>()`. Para alterar os domínios permitidos, basta editar o JSON sem recompilar.

---

## Diagrama de camadas

```
Apresentação  │  Controllers + Filtros + Middleware
─────────────────────────────────────────────────
Aplicação     │  Services (IUsuarioService)
─────────────────────────────────────────────────
Domínio       │  Models (Usuario) + Interfaces
─────────────────────────────────────────────────
Infraestrutura│  Repositories + PasswordHasher
```
