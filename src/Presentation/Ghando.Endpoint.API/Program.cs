using Autofac;
using Autofac.Extensions.DependencyInjection;
using Ghando.PersistenceEF;
using Ghando.Service;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using DotNetEnv;

namespace Ghando.Endpoint.API;

public class Program
{
    public static void Main(string[] args)
    {
        
        if(File.Exists(".env")) Env.Load(".env");
        
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
        builder.Services.AddAuthorization();
        builder.Services.AddHttpContextAccessor();

        builder.Host.UseServiceProviderFactory(
            new AutofacServiceProviderFactory());
        builder.Host.ConfigureContainer<ContainerBuilder>(container =>
        {
            container.RegisterModule<ServiceModule>();
            container.RegisterModule<PersistenceModule>();
        });
        builder.Services.AddDbContext<EFDataContext>(option =>
            option.UseNpgsql(connectionString));
        
        builder.Services.AddOpenApi();
        
        builder.Services.AddControllers();
        
        
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("Frontend", policy =>
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });

        var app = builder.Build();
        app.UseCors("Frontend");
        app.UseStaticFiles();
        
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }
        

        app.UseHttpsRedirection();
        app.MapControllers();
        app.UseAuthentication();
        app.UseAuthorization();
        app.Run();
    }
}