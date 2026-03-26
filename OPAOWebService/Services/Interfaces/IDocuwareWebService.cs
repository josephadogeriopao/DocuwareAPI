using System.ServiceModel;
using OPAOWebService.Models.DataContracts;

namespace OPAOWebService.Services
{
    /// <summary>
    /// Service contract for Docuware integration and Tax status processing.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 20-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> IDocuwareWebService.cs</para>
    /// </remarks>
    [ServiceContract]
    public interface IDocuwareWebService
    {
        /// <summary>
        /// Processes the tax status for a given parcel and returns the operational result.
        /// </summary>
        /// <param name="Parid">The unique identifier of the parcel.</param>
        /// <param name="ReasCD">The reason code for the change (e.g., reassessment code).</param>
        /// <param name="RevLand">The revised land value assessment.</param>
        /// <param name="RevBldg">The revised building/improvement value assessment.</param>
        /// <param name="RevTot">The total revised valuation (Land + Building).</param>
        /// <param name="Note1">Additional remarks or notes regarding the tax status change.</param>
        /// <param name="Flag3">A specific status flag or category identifier.</param>
        /// <returns>An <see cref="OpenRollStatusResponse"/> object containing the result code and message.</returns>
        [OperationContract]
        AssessmentStatusResponse GetAssessmentUpdateStatus(
            string Parid,
            string ReasCD,
            int RevLand,
            int RevBldg,
            int RevTot,
            string Note1,
            string Flag3);
    }
}
