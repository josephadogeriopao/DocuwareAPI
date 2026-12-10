using System;
using System.Threading.Tasks;
using OPAOWebService.Server.Business.Interfaces;
using OPAOWebService.Server.DTO.Requests;
using OPAOWebService.Server.DTO.Responses;
using OPAOWebService.Server.Services.Interfaces;

namespace OPAOWebService.Server.Services
{
    /// <summary>
    /// CoreWCF SOAP service entry point for OPAO operations.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 10-DEC-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> OPAOService.cs</para>
    /// </remarks>
    public class OPAOService : ICamaResSoapService
    {
        private readonly ITaxService _taxService;

        public OPAOService(ITaxService taxService)
        {
            _taxService = taxService ?? throw new ArgumentNullException(nameof(taxService));
        }

        public Task<CamaResTransactionResponse> UpdateRealPropertyValuation(CamaResTransactionRequest request)
        {
            return _taxService.UpdateRealPropertyValuationAsync(request);
        }

        public Task<CamaResTransactionResponse> UpdateRealPropertyValuation2(CamaResTransactionRequest request)
        {
            return _taxService.UpdateRealPropertyValuationAsync(request);
        }
    }
}
