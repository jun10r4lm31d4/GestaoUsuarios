namespace GestaoUsuarios.Configuration;

public class CorsSettings
{
    public string[] AllowedOrigins { get; set; } = [];
    public string PolicyName { get; set; } = "DefaultPolicy";
}
