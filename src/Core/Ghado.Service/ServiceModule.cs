using Autofac;
using Ghando.Service.Auth;
using Ghando.Service.Auth.Contracts;
using Ghando.Service.Products.Contracts;

namespace Ghando.Service;

public class ServiceModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<UserService>()
            .As<IUserService>()
            .InstancePerLifetimeScope();

        builder.RegisterType<TokenService>()
            .As<ITokenService>()
            .InstancePerLifetimeScope();

        builder.RegisterType<JwtSetting>()
            .SingleInstance();

        builder.RegisterType<Products.ProductService>()
            .As<IProductService>()
            .InstancePerLifetimeScope();
    }
}
