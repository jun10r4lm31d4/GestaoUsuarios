using System.Text.Json;
using System.Text.Json.Serialization;
using GestaoUsuarios.Configuration;
using GestaoUsuarios.Filters;
using GestaoUsuarios.Interfaces;
using GestaoUsuarios.Middleware;
using GestaoUsuarios.Repositories;
using GestaoUsuarios.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// ── Configuração externa ───────────────────────────────────────────────────────
var corsSettings = builder.Configuration
    .GetSection("Cors")
    .Get<CorsSettings>() ?? new CorsSettings();

// ── CORS ──────────────────────────────────────────────────────────────────────
// Política restrita: apenas o frontend oficial (brunotrbr.github.io)
// pode realizar requisições cross-origin. Isso evita que origens não
// autorizadas consumam a API diretamente a partir do navegador.
builder.Services.AddCors(options =>
{
    options.AddPolicy(corsSettings.PolicyName, policy =>
    {
        policy
            .WithOrigins(corsSettings.AllowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ── Serialização / deserialização JSON ────────────────────────────────────────
// snake_case via JsonNamingPolicy, datas formatadas no service, nulos ignorados
builder.Services.AddControllers(options =>
    {
        // Desabilita o filtro automático de ModelState para usarmos o nosso próprio
        options.Filters.Clear();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Desabilita o comportamento padrão de 400 automático do [ApiController]
// para que nosso filtro ValidacaoModelFilter seja chamado
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

// ── Filtros registrados como ServiceFilter (permite DI) ──────────────────────
builder.Services.AddScoped<RespostaEnvelopeFilter>();
builder.Services.AddScoped<ValidacaoModelFilter>();

// ── DI — Interfaces e implementações ─────────────────────────────────────────
builder.Services.AddSingleton<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasherService>();

// Adiciona o Identity PasswordHasher que é usado internamente pelo PasswordHasherService
builder.Services.AddScoped<Microsoft.AspNetCore.Identity.PasswordHasher<object>>();

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// ── Pipeline de middlewares ───────────────────────────────────────────────────
app.UseCors(corsSettings.PolicyName);

// Middleware customizado: log de requisições + tempo de resposta
app.UseMiddleware<LogRequisicaoMiddleware>();

// Tratamento global de exceções — resposta padronizada para qualquer exceção
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionFeature = context.Features
            .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();

        var ex = exceptionFeature?.Error;

        var (status, mensagem) = ex switch
        {
            KeyNotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Ocorreu um erro interno no servidor.")
        };

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";

        var resposta = new { mensagem };
        await context.Response.WriteAsJsonAsync(resposta);
    });
});

app.UseAuthorization();
app.MapControllers();

app.Run();
