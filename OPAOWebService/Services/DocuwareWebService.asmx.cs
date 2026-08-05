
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


namespace OPAOWebService
{
    /// <summary>
    /// ASMX Web Service implementation for DocuWare integration.
    /// Acts as the entry point for external assessment update requests.
    /// </summary>
    /// <remarks>=
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 23-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> DocuwareWebService.cs</para>
    /// </remarks>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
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
        public AssessmentStatusResponse GetAssessmentUpdateStatus(
            string ParcelId, string ReasonCode, int RevisedLand, int RevisedBldg, int RevisedTot, string Notes,  string ManualCode, string EmailAddress)
        {
            try
            {

                string cleanedParcelId = ValidationHelper.ParseRequiredString(ParcelId, "ParcelId");
                string cleanedManualCode = ValidationHelper.ParseRequiredString(ManualCode, "ManualCode");
                string cleanedReasonCode = ValidationHelper.ParseRequiredString(ReasonCode, "ReasonCode");
                string cleanedNotes = ValidationHelper.ParseRequiredString(Notes, "Notes");
                string cleanedEmail = EmailAddress.ToUpper().Trim();
                
                // Log successful request (Goes to general-exceptions and audit)
                Log.Information("Started property update for ParcelId: {ParcelId}", ParcelId);
                var request = new AssessmentStatusRequest
                {
                    ParcelId = cleanedParcelId, ReasonCode = cleanedReasonCode, RevisedLand = RevisedLand,
                    RevisedBldg = RevisedBldg, RevisedTot = RevisedTot, Notes = Notes, ManualCode = cleanedManualCode,
                    EmailAddress = cleanedEmail
                };

                int status = taxService.UpdatePropertyValuation(request);
                Log.Information("Successful property update for ParcelId: {ParcelId}", ParcelId);
                return new AssessmentStatusResponse { StatusCode = 1, Message = "Success" };


            }
            // 1. Add the specific catch for ParcelLockedException
            catch (ParcelLockedException ex)
            {
                Log.Warning("Parcel Locked for {ParcelId}: {FileName}", ParcelId, ex.FileName);

                // Build a custom message using the LockedInformation object if it exists
                string detail = ex.LockedInformation != null ? $" (Locked by: {ex.LockedInformation.Owner})" : "";
                return new AssessmentStatusResponse
                {
                    StatusCode = 0, // Use a unique code for locking if needed
                    Message = $"{ex.Message}{detail}"
                };
            }
            catch (ValidationException ex)
            {
                // 3. Log user errors as Warnings (Goes to general-exceptions)
                Log.Warning("Validation Failed for {ParcelId}: {Message}", ParcelId, ex.Message);
                return new AssessmentStatusResponse { StatusCode = 0, Message = ex.Message };
            }
            catch (Exception ex)
            {
                // 4. Log system crashes as Errors (Goes to general-exceptions)
                Log.Error(ex, "Unexpected error calculating status for {ParcelId}", ParcelId);
                return new AssessmentStatusResponse { StatusCode = 0, Message = ex.Message };
            }
        }

    }

}


