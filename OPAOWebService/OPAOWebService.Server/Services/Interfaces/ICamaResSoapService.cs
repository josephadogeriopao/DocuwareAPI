using CoreWCF;
using OPAOWebService.Server.Data.constants;
using OPAOWebService.Server.DTO.Requests;
using OPAOWebService.Server.DTO.Responses;

namespace OPAOWebService.Server.Services.Interfaces
{
    [ServiceContract(Name = ServiceNames.CamaResOperations, Namespace = ServiceNamespaces.CamaRes)]
    public interface ICamaResSoapService
    {
        [OperationContract]
        Task<CamaResTransactionResponse> UpdateRealPropertyValuation(CamaResTransactionRequest request);

        [OperationContract]
        Task<CamaResTransactionResponse> UpdateRealPropertyValuation2(CamaResTransactionRequest request);
    }
}
