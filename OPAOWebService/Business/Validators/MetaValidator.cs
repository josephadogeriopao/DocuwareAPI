using OPAOWebService.Business.Interfaces;
using System;


namespace OPAOWebService.Business.Validators
{
    /// <summary>
    /// Validates metadata fields for property transactions to ensure required strings are present and non-empty.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 23-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> MetaValidator.cs</para>
    /// </remarks>
    public class MetaValidator : BaseValidator, IValidationError
    {

        private readonly string Parid;
        private readonly string ReasCD;
        private readonly string Note1;
        private readonly string Flag3;
        /// <inheritdoc />
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetaValidator"/> class with parcel metadata.
        /// </summary>
        /// <param name="Parid">The unique identifier for the parcel.</param>
        /// <param name="ReasCD">The reason code for the transaction.</param>
        /// <param name="Note1">Primary comment or note text.</param>
        /// <param name="Flag3">Status or categorization flag of manual codes.</param>
        public MetaValidator(string Parid, string ReasCD, string Note1, string Flag3)
        {
            this.Parid = Parid;
            this.ReasCD = ReasCD;
            this.Note1 = Note1;
            this.Flag3 = Flag3;

        }

        /// <summary>
        /// Validates that all metadata fields are provided and contain at least one character.
        /// </summary>
        /// <returns>True if all strings are valid; otherwise, false.</returns>
        public override bool IsValid()
        {

            if (Parid == null || Parid.Length == 0)
            {
                ErrorMessage = $"Error: Invalid Input {Environment.NewLine}" +
                               $"Description: Parcel ID '{Parid}' is null or less than zero characters {Environment.NewLine}" +
                               $"ParcelID: {Parid} {Environment.NewLine}";
                return false;
            }
            if (ReasCD == null || ReasCD.Length == 0)
            {
                ErrorMessage = $"Error: Invalid Input {Environment.NewLine}" +
                               $"Description: ReasCD '{ReasCD}' is null or less than zero characters {Environment.NewLine}" +
                               $"ReasCD: {ReasCD} {Environment.NewLine}";
                return false;
            }
            if (Note1 == null || Note1.Length == 0)
            {
                ErrorMessage = $"Error: Invalid Input {Environment.NewLine}" +
                               $"Description: Note1 '{Note1}' is null or less than zero characters {Environment.NewLine}" +
                               $"Note1: {Note1} {Environment.NewLine}";
                return false;
            }
            if (Flag3 == null || Flag3.Length == 0)
            {
                ErrorMessage = $"Error: Invalid Input {Environment.NewLine}" +
                               $"Description: Flag3 '{Flag3}' is null or less than zero characters {Environment.NewLine}" +
                               $"Flag3: {Flag3} {Environment.NewLine}";
                return false;
            }

            return true;
        }

    }

}