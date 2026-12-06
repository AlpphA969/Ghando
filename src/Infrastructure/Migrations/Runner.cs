using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using DotNetEnv;
namespace Migrations;

public class Runner
{
    
    static void Main(string[] args)
    {
        if (File.Exists(".env")) Env.Load();
        var connectionString =
            Environment.GetEnvironmentVariable("CONNECTION_STRING");

        using var serviceProvider = new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddPostgres15_0()
                .WithGlobalCommandTimeout(TimeSpan.FromSeconds(300))
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(Runner).Assembly).For.Migrations())
            .AddLogging(lb => lb.AddFluentMigratorConsole())
            .BuildServiceProvider(false);

        using var scope = serviceProvider.CreateScope();
        scope.ServiceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();
    }
    
}