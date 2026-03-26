using OPAOWebService.Business.Interfaces;
using System;
using System.Collections.Generic;

namespace OPAOWebService.Business.Validators
{
    /// <summary>
    /// Validates appraised values for land and buildings to ensure they meet business and mathematical rules.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 09-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> AppraisedValidator.cs</para>
    /// </remarks>
    public class AppraisedValidator : BaseValidator, IValidationError
    {
        private readonly int RevLand;
        private readonly int RevBldg;
        private readonly int RevTot;
        /// <inheritdoc />
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppraisedValidator"/> class with specific appraisal values.
        /// </summary>
        /// <param name="RevLand">The revised land value.</param>
        /// <param name="RevBldg">The revised building value.</param>
        /// <param name="RevTot">The total revised value.</param>
        public AppraisedValidator(int RevLand, int RevBldg, int RevTot)
        {
            this.RevLand = RevLand;
            this.RevBldg = RevBldg;
            this.RevTot = RevTot;
        }

        /// <summary>
        /// Validates that all values are non-negative and that the sum of land and building equals the total.
        /// </summary>
        /// <returns>True if all appraisal rules are met; otherwise, false.</returns>
        public override bool IsValid()
        {
            // 1. Map labels to the actual int values
            var data = new Dictionary<string, int>
            {
                { "REVLAND", this.RevLand },
                { "REVBLDG", this.RevBldg },
                { "REVTOT",  this.RevTot }
            };

            // 2. Loop through and check: Is it positive?
            foreach (var entry in data)
            {
                // Since entry.Value is already an int, no TryParse is needed
                if (entry.Value < 0)
                {
                    this.ErrorMessage = $"Error: Invalid Input{Environment.NewLine}" +
                                        $"Description: {entry.Key} cannot be less than 0{Environment.NewLine}" +
                                        $"{entry.Key}: {entry.Value}";
                    return false;
                }
            }

            // 3. Math Check (Business Rule)
            if (this.RevLand + this.RevBldg != this.RevTot)
            {
                this.ErrorMessage = $"Error: Computation Mismatch.{Environment.NewLine}" +
                                    $"Description: Land ({this.RevLand}) + Building ({this.RevBldg}) must equal Total ({this.RevTot}).";
                return false;
            }

            return true;
        }
    }
}