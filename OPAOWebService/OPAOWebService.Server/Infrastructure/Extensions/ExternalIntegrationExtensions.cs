using IasworldTransactionService;
using Microsoft.Extensions.Options;
using OPAOWebService.Server.Data.Constants;

namespace OPAOWebService.Server.Infrastructure.Extensions
{
    public static class ExternalIntegrationExtensions
    {
        public static IServiceCollection AddExternalIntegrations(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var submitMode = ParseSubmitMode(configuration[EnvironmentVariables.IAS_SUBMIT_MODE]);

            services.AddOptions<IasSettings>()
                .Configure(options =>
                {
                    options.EndpointAddress = GetRequiredValue(configuration, EnvironmentVariables.IAS_ENDPOINT_ADDRESS);
                    options.GisEndpointAddress = GetRequiredValue(configuration, EnvironmentVariables.IAS_GIS_ENDPOINT_ADDRESS);
                    options.Username = GetRequiredValue(configuration, EnvironmentVariables.IAS_USERNAME);
                    options.Password = GetRequiredValue(configuration, EnvironmentVariables.IAS_PASSWORD);
                    //options.TransName = GetRequiredValue(configuration, EnvironmentVariables.IAS_TRANS_NAME);
                    options.Jur = GetRequiredValue(configuration, EnvironmentVariables.IAS_JUR);
                    options.SubmitMode = submitMode;
                });

            // Register factory that creates either the standard or /gis client from config
            services.AddScoped<IIasClientFactory, IasClientFactory>();

            var oracleConnectionString = BuildOracleConnectionString(configuration);
            services.AddSingleton(new OracleConnectionSettings(oracleConnectionString));

            return services;
        }

        private static TransactionSubmitMode ParseSubmitMode(string? rawMode)
        {
            if (string.IsNullOrWhiteSpace(rawMode))
            {
                throw new InvalidOperationException(
                    "IAS_SUBMIT_MODE is missing. Allowed values are: Save, Commit, Validate, Force_Commit.");
            }

            var normalized = rawMode.Trim().Replace("_", "", StringComparison.OrdinalIgnoreCase);

            if (!Enum.TryParse<TransactionSubmitMode>(normalized, ignoreCase: true, out var mode) ||
                !Enum.IsDefined(typeof(TransactionSubmitMode), mode))
            {
                throw new InvalidOperationException(
                    $"Invalid IAS_SUBMIT_MODE '{rawMode}'. Allowed values are: Save, Commit, Validate, Force_Commit.");
            }

            return mode;
        }

        private static string BuildOracleConnectionString(IConfiguration configuration)
        {
            var template = GetRequiredValue(configuration, EnvironmentVariables.ORACLE_CONNECTION_STRING);
            var host = GetRequiredValue(configuration, EnvironmentVariables.ORACLE_HOST);
            var port = configuration[EnvironmentVariables.ORACLE_PORT] ?? "1521";
            var sid = GetRequiredValue(configuration, EnvironmentVariables.ORACLE_SID);
            var user = GetRequiredValue(configuration, EnvironmentVariables.ORACLE_USERNAME);
            var password = GetRequiredValue(configuration, EnvironmentVariables.ORACLE_PASSWORD);

            return string.Format(template, host, port, sid, user, password);
        }

        private static string GetRequiredValue(IConfiguration configuration, string key)
        {
            var value = configuration[key];
            if (string.IsNullOrWhiteSpace(value) || value == "placeholder")
            {
                throw new InvalidOperationException(
                    $"Configuration key '{key}' is missing or still set to 'placeholder'. " +
                    "Set it in .NET User Secrets (Development) or IIS App Pool Environment Variables (Server).");
            }
            return value;
        }
    }

    public interface IIasClientFactory
    {
        TransactionClient CreateTransactionClient();
        TransactionClient CreateGisClient();
    }

    public class IasClientFactory : IIasClientFactory
    {
        private readonly IasSettings _settings;

        public IasClientFactory(IOptions<IasSettings> options)
        {
            _settings = options.Value;
        }

        public TransactionClient CreateTransactionClient() =>
            BuildClient(TransactionClient.EndpointConfiguration.WSHttpBinding_ITransaction, _settings.EndpointAddress);

        public TransactionClient CreateGisClient() =>
            BuildClient(TransactionClient.EndpointConfiguration.WSHttpBinding_ITransaction1, _settings.GisEndpointAddress);

        private TransactionClient BuildClient(TransactionClient.EndpointConfiguration config, string url)
        {
            var client = new TransactionClient(config, url);
            client.ClientCredentials.UserName.UserName = _settings.Username;
            client.ClientCredentials.UserName.Password = _settings.Password;
            return client;
        }
    }

    public class IasSettings
    {
        public string EndpointAddress { get; set; } = string.Empty;
        public string GisEndpointAddress { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string TransName { get; set; } = string.Empty;
        public string Jur { get; set; } = string.Empty;
        public TransactionSubmitMode SubmitMode { get; set; } = TransactionSubmitMode.Save;
    }

    public record OracleConnectionSettings(string ConnectionString);
}
