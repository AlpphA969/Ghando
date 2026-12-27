using Autofac;
using Infrastructure.identity;
using Microsoft.Extensions.Configuration;

namespace Infrastructure;

public class InfrastructureModule : Module
{
    
    private readonly IConfiguration _configuration;

    public InfrastructureModule(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    protected override void Load(ContainerBuilder builder)
    {
        var assembly = typeof(InfrastructureModule).Assembly;
        builder.RegisterAssemblyTypes(assembly)
            .Where(type => type.Name.EndsWith("Service"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
        
        var jwtSettings = _configuration
                              .GetSection("Jwt")
                              .Get<JwtSettings>()
                          ?? throw new InvalidOperationException("JwtSettings section is missing.");
        
        builder.RegisterInstance(jwtSettings)
            .AsSelf()
            .SingleInstance();
    }
}