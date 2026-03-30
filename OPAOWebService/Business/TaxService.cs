using OPAOWebService.Business.Interfaces;
using OPAOWebService.Business.Validators;
using OPAOWebService.Data.Repositories;
using OPAOWebService.Data.Repositories.Interfaces;
using OPAOWebService.Factories;
using OPAOWebService.Factories.Interfaces;
using OPAOWebService.IasworldTransactionService;
using OPAOWebService.Infrastructure.Helpers;
using OPAOWebService.Infrastructure.TransactionServiceProxy;
using OPAOWebService.Models.DataContracts;
using OPAOWebService.Models.Entities;
using OPAOWebService.Models.Exceptions;
using OPAOWebService.Utils;
using OpenTelemetry.PersistentStorage.FileSystem;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Configuration;
using System.Xml.Linq;

namespace OPAOWebService.Business
{
    /// <summary>
    /// Implements business logic for property tax valuation updates.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 23-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> TaxService.cs</para>
    /// </remarks>
    public class TaxService : ITaxService
    {
        private readonly ITaxRepository taxRepository;
        private readonly ITransactionClientFactory transactionClientFactory;
        private readonly ITransactionGetRequestFactory transactionGetRequestFactory;
        private readonly ILogger dbLog = Log.ForContext("SourceContext", "Database");

        public TaxService(ITaxRepository taxRepository, ITransactionClientFactory transactionClientFactory, ITransactionGetRequestFactory transactionGetRequestFactory)
        {
            this.taxRepository = taxRepository;
            this.transactionClientFactory = transactionClientFactory;
            this.transactionGetRequestFactory = transactionGetRequestFactory;
        }

        public TaxService() : this( new TaxRepository(), new TransactionClientFactory(), new TransactionGetRequestFactory()) { } // Standard chaining

        /// <inheritdoc />
        /// <remarks>
        /// This implementation updates the Appraisal, Assessment, and Comments tables 
        /// within a single database transaction.
        /// </remarks>
        /// 
        /*
        public int UpdatePropertyValuation(string ParcelId, string ReasCD, int RevisedLand, int RevisedBldg, int RevisedTot, string Note1, string Flag3)
        {
            TransactionSubmitResponse transactionSubmitResponse = null;
            // initializing validators
            int Taxyr = this.taxRepository.GetCurrentTaxYear();

            var validators = new List<IValidator> {
                new TaxYearValidator(Taxyr), new MetaValidator(ParcelId, ReasCD, Note1, Flag3), new AppraisedValidator(RevisedLand, RevisedBldg, RevisedTot)
            };

            ValidationHelper.EnsureValid(validators);

            Boolean isValid = this.taxRepository.IsValidParcelId(ParcelId, Taxyr);

            if (!isValid)
            {
                dbLog.Error($"The parcel ID '{ParcelId}' does not exist in our records for tax year {Taxyr}.");
                Log.Error($"The parcel ID '{ParcelId}' does not exist in our records for tax year {Taxyr}.");

                throw new EntityNotFoundException(
                    message: $"The parcel with ID '{ParcelId}' does not exist in our records.", entityName: "ASMT", entityKey: ParcelId
                 );
            }
            string username = WebConfigurationManager.AppSettings["USERNAME"].ToString();
            string password = WebConfigurationManager.AppSettings["PASSWORD"].ToString();

            var proxy = new TransactionServiceProxy(this.transactionClientFactory, username, password);
           
            TransactionGetRequest transactionGetRequest = this.transactionGetRequestFactory.Create(ParcelId, Taxyr);

            // Get transaction xml response from iasworld in string format
            Log.Information($"transactiongetrequest data ==> {transactionGetRequest.TaxYear}," +
                $" {transactionGetRequest.TransactionName}, {transactionGetRequest.SubjectId}," +
                $" {transactionGetRequest.Jurisdiction}");
            string returnXml = proxy.GetTransactionXml(transactionGetRequest);

            if (string.IsNullOrEmpty(returnXml))
            {
                throw new TransactionNotFoundException($"The requested tax record does not exist in our database for Parcel {ParcelId} in tax year {Taxyr}.", ParcelId, Convert.ToString(Taxyr));
            }
            // check if xml received from iasworld is valid
            XmlValidator xmlValidator = new XmlValidator();
            xmlValidator.SetXmlString(returnXml);
            if (!xmlValidator.IsValid())
            {
                dbLog.Information($"The XML content for Parcel {ParcelId} ( Tax Year {Taxyr}) retrieved from Iasworld server contains malformed or invalid XML data.");
                throw new System.Xml.XmlException($"The XML content for Parcel {ParcelId} ( Tax Year {Taxyr}) retrieved from Iasworld server contains malformed or invalid XML data.");
            }
            XElement xelement = XElement.Parse(returnXml);

            // Note!! Root Node has 2 children
            // (1) INFO
            // (2) PROPERTY
            // Use .Element() to find the first child with that name
            XElement infoNode = xelement.Element("INFO");
            XElement propertyNode = xelement.Element("PROPERTY");

            if (infoNode == null)
            {
                Log.Error("System Error: Mandatory <INFO> node is missing for Parcel {ParcelId}.", ParcelId);
                throw new System.Xml.XmlException($"Mandatory <INFO> node is missing for Parcel {ParcelId}.");
            }

            if (propertyNode == null)
            {
                Log.Error("System Error: Mandatory <PROPERTY> node is missing for Parcel {ParcelId}.", ParcelId);
                throw new System.Xml.XmlException($"Mandatory <PROPERTY> node is missing for Parcel {ParcelId}.");
            }
            Info info = new Info(infoNode);
            Property property = new Property(propertyNode);
            // checks status i.e transation id != 0 means record is locked by another user
            if (info.IsLocked())
            {
                // Log to DB: This is a business event, not a system crash.
                dbLog.Warning("Access Denied: Parcel {ParcelId} is locked by Transaction {TransID}.",
                              info.ParcelId, info.TransID);

                throw new ParcelLockedException(info, "TaxService.cs");
            }
            // if LAND USE CODE == 488, THEN REVREAS = "CMX" // else REVREAS = "Y"
            string RevReas = property.GetLUC() == "488" ? "CMX" : "Y";

            // instatiate Aprval, Asmt and Comnt objects
            Aprval aprval = new Aprval(ParcelId, ReasCD, RevReas, RevisedLand, RevisedBldg, RevisedTot, Taxyr, property.GetAprvalID());

            //int Id = 1;
            Asmt asmt = new Asmt( Flag3, property.GetAsmtID());

            Comnt comnt = new Comnt(ParcelId, Note1, property.GetComntNo(), property.GetComntID());

            TransactionFormat transactionFormat = new TransactionFormat(ParcelId, Taxyr);
            string transactionString = transactionFormat.ToXmlString(aprval, asmt, comnt);

            transactionSubmitResponse = proxy.ValidateTransactionXml(transactionString);
            if(transactionSubmitResponse?.Errors?.Length != 0)
            {
                dbLog.Error(
                    $"Iasworld server returned errors in Transaction Submit Response object while validating xml transaction string. " +
                    $"{Environment.NewLine} Parcel: {ParcelId}, Tax Year: {Taxyr}", transactionSubmitResponse.Errors);
                throw new TransactionFailedException(
                    $"Iasworld server returned errors in Transaction Submit Response object while validating xml transaction string. " +
                    $"{Environment.NewLine} Parcel: {ParcelId}, Tax Year: {Taxyr}", transactionSubmitResponse.Errors);
            }


            //post changes to IAS if both submit mode in web.config match modes in array
            string webConfigSubmitMode = WebConfigurationManager.AppSettings["SUBMIT_MODE"].ToString();
            TransactionSubmitMode transactionSubmitMode = SubmitModeUtil.GetMode(webConfigSubmitMode);
            transactionSubmitResponse = proxy.SubmitTransactionXml(transactionString, transactionSubmitMode);

            if(transactionSubmitResponse?.Errors?.Length != 0)
            {
                dbLog.Error($"Iasworld server returned errors during final submission. " +
                    $"{Environment.NewLine} Parcel: {ParcelId}, Tax Year: {Taxyr}, Submit Mode: {SubmitModeUtil.GetSubmitText(transactionSubmitMode)}");

                throw new TransactionFailedException(
                    $"Iasworld server returned errors during final submission. " +
                    $"{Environment.NewLine} Parcel: {ParcelId}, Tax Year: {Taxyr}, Submit Mode: {SubmitModeUtil.GetSubmitText(transactionSubmitMode)}", transactionSubmitResponse.Errors);
            }
            dbLog.Information($"Success: Updated Parcel {ParcelId} valuation.");
            return 1;
        }

        */

        /// <inheritdoc />
        public int UpdatePropertyValuation(AssessmentStatusRequest request)
        {
            TransactionSubmitResponse transactionSubmitResponse = null;
            // initializing validators
            int TaxYear = this.taxRepository.GetCurrentTaxYear();  
            string ParcelId = request.ParcelId;
            string ReasonCode = request.ReasonCode; 
            string Notes = request.Notes;
            string ManualCode = request.ManualCode;
            int RevisedLand = request.RevisedLand;
            int RevisedBldg = request.RevisedBldg;  
            int RevisedTot = request.RevisedTot;    

            var validators = new List<IValidator> {
                new TaxYearValidator(TaxYear), new MetaValidator(ParcelId, ReasonCode, Notes, ManualCode), new AppraisedValidator(RevisedLand, RevisedBldg, RevisedTot)
            };

            ValidationHelper.EnsureValid(validators);

            Boolean isValid = this.taxRepository.IsValidParcelId(ParcelId, TaxYear);

            if (!isValid)
            {
                dbLog.Error($"The parcel ID '{ParcelId}' does not exist in our records for tax year {TaxYear}.");
                Log.Error($"The parcel ID '{ParcelId}' does not exist in our records for tax year {TaxYear}.");

                throw new EntityNotFoundException(
                    message: $"The parcel with ID '{ParcelId}' does not exist in our records.", entityName: "ASSESSMENT", entityKey: ParcelId
                 );
            }
            string username = WebConfigurationManager.AppSettings["USERNAME"].ToString();
            string password = WebConfigurationManager.AppSettings["PASSWORD"].ToString();

            var proxy = new TransactionServiceProxy(this.transactionClientFactory, username, password);

            TransactionGetRequest transactionGetRequest = this.transactionGetRequestFactory.Create(ParcelId, TaxYear);

            // Get transaction xml response from iasworld in string format
            Log.Information($"transactiongetrequest data ==> {transactionGetRequest.TaxYear}," +
                $" {transactionGetRequest.TransactionName}, {transactionGetRequest.SubjectId}," +
                $" {transactionGetRequest.Jurisdiction}");
            string returnXml = proxy.GetTransactionXml(transactionGetRequest);

            if (string.IsNullOrEmpty(returnXml))
            {
                throw new TransactionNotFoundException($"The requested tax record does not exist in our database for Parcel {ParcelId} in tax year {TaxYear}.", ParcelId, Convert.ToString(TaxYear));
            }
            // check if xml received from iasworld is valid
            XmlValidator xmlValidator = new XmlValidator();
            xmlValidator.SetXmlString(returnXml);
            if (!xmlValidator.IsValid())
            {
                dbLog.Information($"The XML content for Parcel {ParcelId} ( Tax Year {TaxYear}) retrieved from Iasworld server contains malformed or invalid XML data.");
                throw new System.Xml.XmlException($"The XML content for Parcel {ParcelId} ( Tax Year {TaxYear}) retrieved from Iasworld server contains malformed or invalid XML data.");
            }
            XElement xelement = XElement.Parse(returnXml);

            // Note!! Root Node has 2 children
            // Use .Element() to find the first child with that name
            XElement informationNode = xelement.Element("INFO");
            XElement propertyNode = xelement.Element("PROPERTY");

            if (informationNode == null)
            {
                Log.Error("System Error: Mandatory <INFO> node is missing for Parcel {ParcelId}.", ParcelId);
                throw new System.Xml.XmlException($"Mandatory <INFO> node is missing for Parcel {ParcelId}.");
            }

            if (propertyNode == null)
            {
                Log.Error("System Error: Mandatory <PROPERTY> node is missing for Parcel {ParcelId}.", ParcelId);
                throw new System.Xml.XmlException($"Mandatory <PROPERTY> node is missing for Parcel {ParcelId}.");
            }
            Information information = new Information(informationNode);
            Property property = new Property(propertyNode);
            // checks status i.e transation id != 0 means record is locked by another user
            if (information.IsLocked())
            {
                // Log to DB: This is a business event, not a system crash.
                dbLog.Warning("Access Denied: Parcel {ParcelId} is locked by Transaction {TransID}.",
                              information.ParcelId, information.TransactionID);

                throw new ParcelLockedException(information, "TaxService.cs");
            }
            // if LAND USE CODE == 488, THEN REVREAS = "CMX" // else REVREAS = "Y"
            string RevReas = property.LandUseCode == "488" ? "CMX" : "Y";

            // instatiate Appraisal, Assessment and Note objects
            Appraisal appraisal = new Appraisal(ParcelId, ReasonCode, RevReas, RevisedLand, RevisedBldg, RevisedTot, TaxYear, property.AppraisalId);

            //int Id = 1;
            Assessment assessment = new Assessment(ManualCode, property.AssessmentId);

            Note note = new Note(ParcelId, Notes, property.CommentNumber, property.NoteId);

            TransactionFormat transactionFormat = new TransactionFormat(ParcelId, TaxYear);
            string transactionString = transactionFormat.ToXmlString(appraisal, assessment, note);

            transactionSubmitResponse = proxy.ValidateTransactionXml(transactionString);
            if (transactionSubmitResponse?.Errors?.Length != 0)
            {
                dbLog.Error(
                    $"Iasworld server returned errors in Transaction Submit Response object while validating xml transaction string. " +
                    $"{Environment.NewLine} Parcel: {ParcelId}, Tax Year: {TaxYear}", transactionSubmitResponse.Errors);
                throw new TransactionFailedException(
                    $"Iasworld server returned errors in Transaction Submit Response object while validating xml transaction string. " +
                    $"{Environment.NewLine} Parcel: {ParcelId}, Tax Year: {TaxYear}", transactionSubmitResponse.Errors);
            }


            //post changes to IAS if both submit mode in web.config match modes in array
            string webConfigSubmitMode = WebConfigurationManager.AppSettings["SUBMIT_MODE"].ToString();
            TransactionSubmitMode transactionSubmitMode = SubmitModeUtil.GetMode(webConfigSubmitMode);
            transactionSubmitResponse = proxy.SubmitTransactionXml(transactionString, transactionSubmitMode);

            if (transactionSubmitResponse?.Errors?.Length != 0)
            {
                dbLog.Error($"Iasworld server returned errors during final submission. " +
                    $"{Environment.NewLine} Parcel: {ParcelId}, Tax Year: {TaxYear}, Submit Mode: {SubmitModeUtil.GetSubmitText(transactionSubmitMode)}");

                throw new TransactionFailedException(
                    $"Iasworld server returned errors during final submission. " +
                    $"{Environment.NewLine} Parcel: {ParcelId}, Tax Year: {TaxYear}, Submit Mode: {SubmitModeUtil.GetSubmitText(transactionSubmitMode)}", transactionSubmitResponse.Errors);
            }
            dbLog.Information($"Success: Updated Parcel {ParcelId} valuation.");
            return 1;
        }

    }
}

