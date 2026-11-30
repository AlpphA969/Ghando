    using Autofac;
    using Ghando.Service;
    using Infrastructure;

    namespace Ghando.PersistenceEF;
    public class PersistenceModule :Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            var assembly = typeof(PersistenceModule).Assembly;
            builder.RegisterAssemblyTypes(assembly)
                .Where(type => type.Name.EndsWith("Repository"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();



            builder.RegisterType<EFUnitOfWork>()
                .As<IUnitOfWork>()
                .InstancePerLifetimeScope();

            builder.RegisterType<BaseUrlService>()
                .As<IBaseUrlService>()
                .InstancePerLifetimeScope();



        }
        
    }