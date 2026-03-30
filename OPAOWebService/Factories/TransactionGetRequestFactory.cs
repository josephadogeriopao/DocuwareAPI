using OPAOWebService.IasworldTransactionService;
using OPAOWebService.Factories.Interfaces;
using System;
using System.Web.Configuration;
using System.Diagnostics;

namespace OPAOWebService.Factories
{
    /// <summary>
    /// Factory class responsible for building <see cref="TransactionGetRequest"/> objects.
    /// Maps input parameters and Web.config settings into the iasWorld request structure.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 23-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> TransactionGetRequestFactory.cs</para>
    /// </remarks>
    public class TransactionGetRequestFactory : ITransactionGetRequestFactory
    {
        /// <summary>
        /// Creates and populates a new TransactionGetRequest for a specific parcel and tax year.
        /// </summary>
        /// <param name="parcelId">The Parcel Identification Number to query.</param>
        /// <param name="taxYear">The tax year associated with the request.</param>
        /// <returns>A fully initialized <see cref="TransactionGetRequest"/> object.</returns>
        public TransactionGetRequest Create(string parcelId, int taxYear)
        {
            Debug.WriteLine("values to create new object " +  parcelId + " , " + taxYear);

            TransactionGetRequest req = new TransactionGetRequest
            {
                TaxYear = taxYear,
                Jurisdiction = "9",
                TransactionName = WebConfigurationManager.AppSettings["TRANS_NAME"].ToString(),
                IncludeDeactivatedRecords = true,
                IncludeHistoryRecords = false,
                SubjectId = parcelId
            };

            return req;
        }

    }

}