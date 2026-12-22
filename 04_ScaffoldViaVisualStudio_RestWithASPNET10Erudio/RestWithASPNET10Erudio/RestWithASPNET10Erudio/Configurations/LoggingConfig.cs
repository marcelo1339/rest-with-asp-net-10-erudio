using Serilog;

namespace RestWithASPNET10Erudio.Configurations;

public static class LoggingConfig
{
    public static void AddSerilogLogging(this WebApplicationBuilder builder)
    {
        // LoggerConfiguration é responsável por configurar os logs de forma global na aplicação
        // Log.Logger guarda essa configuração global
        Log.Logger = new LoggerConfiguration()
            // Lê as configurações padrão do sistema (appsettings, lauchSettings, ...)
            .ReadFrom.Configuration(builder.Configuration)
            // Habilita a adição de informações adicionais usando o contexto de execução
            .Enrich.FromLogContext()
            // Todos os logs irão para o console da aplicação
            // .WriteTo.Console()
            // Também será possível ver os logs ao depurar
            .WriteTo.Debug()
            // Cria o logger com todas as configurações definidas acima
            .CreateLogger();

        // Serilog integrado ao serviço de logs padrão do aspnet
        builder.Host.UseSerilog();
    }
}
