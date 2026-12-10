using OPAOWebService.Server.DTO.Responses;
using OPAOWebService.Server.DTO.Requests;
using System.Threading.Tasks;

namespace OPAOWebService.Server.Business.Interfaces
{
    public interface ITaxService
    {
        Task<CamaResTransactionResponse> UpdateRealPropertyValuationAsync(CamaResTransactionRequest request);

        Dictionary<string, string> ShowEnvironmentDataFields();

    }
}
