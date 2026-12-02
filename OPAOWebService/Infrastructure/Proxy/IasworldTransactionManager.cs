using System;
using System.Web.Configuration;
using System.Xml;
using System.Xml.Linq;
using OPAOWebService.Business.Validators;
using OPAOWebService.Factories.Interfaces;
using OPAOWebService.IasworldTransactionService;
using OPAOWebService.Models.DataContracts;
using OPAOWebService.Models.Exceptions;
using OPAOWebService.Utils;
using Serilog;

namespace OPAOWebService.Infrastructure.TransactionServiceProxy
{
    /// <summary>
    /// Coordinates retrieval, XML validation, lock verification, and submission of iasWorld property transactions.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 01-DEC-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> IasWorldTransactionManager.cs</para>
    /// </remarks>
    public class IasWorldTransactionManager
    {
        private readonly ITransactionClientFactory _clientFactory;
        private readonly ITransactionGetRequestFactory _getRequestFactory;
        private readonly ILogger _dbLog = Log.ForContext("SourceContext", "Database");

        /// <summary>
        /// Initializes a new instance of the <see cref="IasWorldTransactionManager"/> class.
        /// </summary>
        /// <param name="clientFactory">The factory used to instantiate iasWorld transaction service clients.</param>
        /// <param name="getRequestFactory">The factory used to build transaction retrieval requests.</param>
        public IasWorldTransactionManager(
            ITransactionClientFactory clientFactory,
            ITransactionGetRequestFactory getRequestFactory)
        {
            _clientFactory = clientFactory;
            _getRequestFactory = getRequestFactory;
        }

        /// <summary>
        /// Creates a configured <see cref="TransactionServiceProxy"/> using credentials from application settings.
        /// </summary>
        /// <returns>An initialized <see cref="TransactionServiceProxy"/> instance.</returns>
        private TransactionServiceProxy CreateProxy()
        {
            string username = WebConfigurationManager.AppSettings["USERNAME"];
            string password = WebConfigurationManager.AppSettings["PASSWORD"];
            return new TransactionServiceProxy(_clientFactory, username, password);
        }

        /// <summary>
        /// Retrieves an existing transaction record from iasWorld, validates its XML structure, and verifies that the parcel is not locked.
        /// </summary>
        /// <param name="parcelId">The target Parcel ID to retrieve.</param>
        /// <param name="taxYear">The applicable tax year.</param>
        /// <param name="transactionName">The transaction name.</param>
        /// <returns>A tuple containing the parsed <see cref="Information"/> metadata and the <c>&lt;PROPERTY&gt;</c> <see cref="XElement"/> node.</returns>
        /// <exception cref="TransactionNotFoundException">Thrown when iasWorld returns an empty response for the given parcel and tax year.</exception>
        /// <exception cref="XmlException">Thrown when the returned XML is malformed or missing mandatory <c>&lt;INFO&gt;</c> or <c>&lt;PROPERTY&gt;</c> nodes.</exception>
        /// <exception cref="ParcelLockedException">Thrown when the target parcel is currently locked by another active transaction.</exception>
        public (Information Info, XElement PropertyNode) FetchAndVerifyUnlocked(string parcelId, int taxYear, string transactionName)
        {
            var proxy = CreateProxy();
            var getRequest = _getRequestFactory.Create(parcelId, taxYear, transactionName);
            string returnXml = proxy.GetTransactionXml(getRequest);

            if (string.IsNullOrEmpty(returnXml))
                throw new TransactionNotFoundException(
                    $"The requested tax record does not exist in our database for Parcel {parcelId} in tax year {taxYear}.",
                    parcelId, taxYear.ToString());

            var xmlValidator = new XmlValidator();
            xmlValidator.SetXmlString(returnXml);
            if (!xmlValidator.IsValid())
                throw new XmlException(
                    $"The XML content for Parcel {parcelId} (Tax Year {taxYear}) retrieved from Iasworld server contains malformed or invalid XML data.");

            XElement root = XElement.Parse(returnXml);
            XElement infoNode = root.Element("INFO") ?? throw new XmlException($"Mandatory <INFO> node is missing for Parcel {parcelId}.");
            XElement propNode = root.Element("PROPERTY") ?? throw new XmlException($"Mandatory <PROPERTY> node is missing for Parcel {parcelId}.");

            var information = new Information(infoNode);
            if (information.IsLocked())
            {
                _dbLog.Warning("Access Denied: Parcel {ParcelId} is locked by Transaction {TransID}.", information.ParcelId, information.TransactionId);
                throw new ParcelLockedException(information, nameof(IasWorldTransactionManager));
            }

            return (information, propNode);
        }

        /// <summary>
        /// Formats a <see cref="Transaction"/> into XML, validates it against the iasWorld service, and submits it using the configured submit mode.
        /// </summary>
        /// <param name="transaction">The transaction instance to validate and submit.</param>
        /// <exception cref="TransactionFailedException">Thrown when iasWorld returns errors during XML validation or final submission.</exception>
        public void ValidateAndSubmit(Transaction transaction)
        {
            var proxy = CreateProxy();
            string transactionString = new TransactionFormat(transaction).ToXmlString();

            var validateResponse = proxy.ValidateTransactionXml(transactionString);
            if (validateResponse?.Errors != null && validateResponse.Errors.Length > 0)
            {
                _dbLog.Error("Iasworld validation failed. Parcel: {ParcelId}, Tax Year: {TaxYear}", transaction.ParcelId, transaction.TaxYear);
                throw new TransactionFailedException(
                    $"Iasworld server returned errors while validating xml transaction string. Parcel: {transaction.ParcelId}, Tax Year: {transaction.TaxYear}",
                    validateResponse.Errors);
            }

            string webConfigSubmitMode = WebConfigurationManager.AppSettings["SUBMIT_MODE"];
            TransactionSubmitMode submitMode = SubmitModeUtil.GetMode(webConfigSubmitMode);
            var submitResponse = proxy.SubmitTransactionXml(transactionString, submitMode);

            if (submitResponse?.Errors != null && submitResponse.Errors.Length > 0)
            {
                _dbLog.Error("Iasworld final submission failed. Parcel: {ParcelId}, Tax Year: {TaxYear}, Mode: {Mode}",
                    transaction.ParcelId, transaction.TaxYear, SubmitModeUtil.GetSubmitText(submitMode));
                throw new TransactionFailedException(
                    $"Iasworld server returned errors during final submission. Parcel: {transaction.ParcelId}, Tax Year: {transaction.TaxYear}",
                    submitResponse.Errors);
            }
        }
    }
}
