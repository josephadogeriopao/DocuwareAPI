using OPAOWebService.Server.Business.Interfaces;
using OPAOWebService.Server.DTO.Requests;
using OPAOWebService.Server.DTO.Responses;

namespace OPAOWebService.Server.Business
{
    public class TaxService : ITaxService
    {
        public Task<CamaResTransactionResponse> UpdateRealPropertyValuationAsync(CamaResTransactionRequest request)
        {
            var response = new CamaResTransactionResponse
            {
                StatusCode = 1,
                Message = $"Test valuation processed for parcel {request?.ParcelId ?? "N/A"}"
            };

            return Task.FromResult(response);
        }
    }
}
