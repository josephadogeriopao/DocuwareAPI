using Microsoft.Extensions.DependencyInjection;
using OPAOWebService.Server.Business;
using OPAOWebService.Server.Business.Interfaces;
//using OPAOWebService.Server.Data.Providers;
//using OPAOWebService.Server.Data.Providers.Interfaces;
//using OPAOWebService.Server.Data.Repositories;
//using OPAOWebService.Server.Data.Repositories.Interfaces;
//using OPAOWebService.Server.Factories;
//using OPAOWebService.Server.Factories.Interfaces;
//using OPAOWebService.Server.Infrastructure.Security;
//using OPAOWebService.Server.Infrastructure.Security.Interfaces;
using OPAOWebService.Server.Services;

namespace OPAOWebService.Server.Infrastructure.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services)
        {
            // Cookies creation
            services.AddHttpContextAccessor();

            // Data Protection Decryption
            //services.AddSingleton<IConfigProtector, ConfigProtector>();

            // Database Connection
            //services.AddSingleton<IDatabaseConnection, DatabaseConnection>();

            //services.AddScoped<ITransactionClientFactory, TransactionClientFactory>();
            //services.AddScoped<ITransactionGetRequestFactory, TransactionGetRequestFactory>();
            //services.AddScoped<ITransactionBindingProvider, IasWorldBindingProvider>();

            // Business & Data Layers
            services.AddScoped<ITaxService, TaxService>();
            //services.AddScoped<ITaxRepository, TaxRepository>();

            //services.AddScoped<ILogService, LogService>();
            //services.AddScoped<IAuthService, AuthService>();
            //services.AddScoped<IUserService, UserService>();
            //services.AddScoped<IUserRepository, UserRepository>();

            //// SQLite & Auth Services
            //services.AddSingleton<ISqliteDBFactory, SqliteDBFactory>();
            //services.AddScoped<IArgon2Service, Argon2Service>();
            //services.AddSingleton<ITokenService, TokenService>();

            // CoreWCF SOAP Service (Transient is recommended for CoreWCF services with DI)
            services.AddTransient<OPAOService>();

            return services;
        }
    }
}
