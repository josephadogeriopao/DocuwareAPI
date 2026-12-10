using Microsoft.Extensions.Options;
using OPAOWebService.Server.Business.Interfaces;
using OPAOWebService.Server.DTO.Requests;
using OPAOWebService.Server.DTO.Responses;
using OPAOWebService.Server.Infrastructure.Extensions;

namespace OPAOWebService.Server.Business
{
    public class TaxService : ITaxService
    {
        private readonly IasSettings _iasSettings;
        private readonly OracleConnectionSettings _oracleSettings;

        public TaxService(
            IOptions<IasSettings> iasOptions,
            OracleConnectionSettings oracleSettings)
        {
            _iasSettings = iasOptions.Value;
            _oracleSettings = oracleSettings;
        }

        public Dictionary<string, string> ShowEnvironmentDataFields()
        {
            return new Dictionary<string, string>
            {
                ["IAS_ENDPOINT_ADDRESS"] = _iasSettings.EndpointAddress,
                ["IAS_GIS_ENDPOINT_ADDRESS"] = _iasSettings.GisEndpointAddress,
                ["IAS_USERNAME"] = _iasSettings.Username,
                ["IAS_PASSWORD"] = MaskSecret(_iasSettings.Password),
                ["IAS_TRANS_NAME"] = _iasSettings.TransName,
                ["IAS_JUR"] = _iasSettings.Jur,
                ["IAS_SUBMIT_MODE"] = _iasSettings.SubmitMode.ToString(),
                ["OracleDbConnection"] = MaskConnectionStringPassword(_oracleSettings.ConnectionString)
            };
        }

        public Task<CamaResTransactionResponse> UpdateRealPropertyValuationAsync(CamaResTransactionRequest request)
        {
            var envFields = ShowEnvironmentDataFields();
            var summary = string.Join(" | ", envFields.Select(kv => $"{kv.Key}={kv.Value}"));

            var response = new CamaResTransactionResponse
            {
                StatusCode = 1,
                Message = $"Test valuation processed for parcel {request?.ParcelId ?? "N/A"} [{summary}]"
            };

            return Task.FromResult(response);
        }

        private static string MaskSecret(string? secret) =>
            string.IsNullOrEmpty(secret) ? "(empty)" : "********";

        private static string MaskConnectionStringPassword(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                return "(empty)";

            const string token = "Password=";
            var start = connectionString.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (start < 0)
                return connectionString;

            var valueStart = start + token.Length;
            var end = connectionString.IndexOf(';', valueStart);
            return end < 0
                ? string.Concat(connectionString.AsSpan(0, valueStart), "********")
                : string.Concat(connectionString.AsSpan(0, valueStart), "********", connectionString.AsSpan(end));
        }
    }
}
