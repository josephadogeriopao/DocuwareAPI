
using OPAOWebService.Business; 
using OPAOWebService.Business.Interfaces;
using OPAOWebService.Data.Repositories;
using OPAOWebService.Factories;
using OPAOWebService.Infrastructure.Helpers;
using OPAOWebService.Models.DataContracts;
using OPAOWebService.Models.Exceptions;
using OPAOWebService.Services;
using Serilog;
using System;
using System.Diagnostics;
using System.Web.Services;

//using OPAOWebService.Business; // Where your TaxService/Logic lives


namespace OPAOWebService
{
    /// <summary>
    /// ASMX Web Service implementation for DocuWare integration.
    /// Acts as the entry point for external assessment update requests.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 23-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> DocuwareWebService.cs</para>
    /// </remarks>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]

    public class DocuwareWebService : System.Web.Services.WebService, IDocuwareWebService
    {
        private readonly ITaxService taxService;
        // A. For Unit Testing
        public DocuwareWebService(ITaxService taxService)
        {
            this.taxService = taxService;
        }

        // B. For IIS/ASMX Runtime
        public DocuwareWebService() : this(
            new TaxService(
                new TaxRepository(),
                new TransactionClientFactory(),
                new TransactionGetRequestFactory()
            ))
        { }

        /// <inheritdoc />
        [WebMethod]
        public AssessmentStatusResponse GetAssessmentUpdateStatus(string Parid, string ReasCD, int RevLand, int RevBldg, int RevTot, string Note1, string Flag3)
        {
            try
            {

                string cleanedParid = ValidationHelper.ParseRequiredString(Parid, "Parid");
                string cleanedFlag3 = ValidationHelper.ParseRequiredString(Flag3, "Flag3");
                string cleanedReasCD = ValidationHelper.ParseRequiredString(ReasCD, "ReasCD");
                string cleanedNote1 = ValidationHelper.ParseRequiredString(Note1, "Note1");


                // 2. Log successful request (Goes to general-exceptions and audit)
                Log.Information("Processing OpenRollStatus for Parid: {Parid}", Parid);
                int status = taxService.UpdatePropertyValuation(cleanedParid, cleanedReasCD, RevLand, RevBldg, RevTot, cleanedNote1, cleanedFlag3);
                return new AssessmentStatusResponse { StatusCode = 1, Message = "Success" };


            }
            // 1. Add the specific catch for ParcelLockedException
            catch (ParcelLockedException ex)
            {
                Log.Warning("Parcel Locked for {Parid}: {FileName}", Parid, ex.FileName);

                // Build a custom message using the LockedInfo object if it exists
                string detail = ex.LockedInfo != null ? $" (Locked by: {ex.LockedInfo.Owner})" : "";
                return new AssessmentStatusResponse
                {
                    StatusCode = 0, // Use a unique code for locking if needed
                    Message = $"{ex.Message}{detail}"
                };
            }
            catch (ValidationException ex)
            {
                // 3. Log user errors as Warnings (Goes to general-exceptions)
                Log.Warning("Validation Failed for {Parid}: {Message}", Parid, ex.Message);
                return new AssessmentStatusResponse { StatusCode = 0, Message = ex.Message };
            }
            catch (Exception ex)
            {
                // 4. Log system crashes as Errors (Goes to general-exceptions)
                Log.Error(ex, "Unexpected error calculating status for {Parid}", Parid);
                return new AssessmentStatusResponse { StatusCode = 0, Message = ex.Message };
            }
        }

    }

}


