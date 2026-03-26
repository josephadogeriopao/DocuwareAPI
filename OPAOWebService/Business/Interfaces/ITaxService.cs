using System;

namespace OPAOWebService.Business.Interfaces
{
    /// <summary>
    /// Defines business logic operations for processing tax-related property data.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 23-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.1.0</para>
    /// <para><strong>File:</strong> ITaxService.cs</para>
    /// </remarks>
    public interface ITaxService
    {
        /// <summary>
        /// Updates the Appraisal and Assessment tables and adds a transaction comment for the specified parcel.
        /// </summary>
        /// <param name="Parid">The unique identifier for the parcel.</param>
        /// <param name="ReasCD">The reason code for the revision.</param>
        /// <param name="RevLand">The revised land value.</param>
        /// <param name="RevBldg">The revised building value.</param>
        /// <param name="RevTot">The total revised value (land plus building).</param>
        /// <param name="Note1">The comment text to be added to the record.</param>
        /// <param name="Flag3">A status flag used for conditional logic.</param>
        /// <returns>1 if the update was successful across all tables; otherwise, 0.</returns>
        int UpdatePropertyValuation(string Parid, string ReasCD, int RevLand, int RevBldg, int RevTot, string Note1, string Flag3);
    }
}