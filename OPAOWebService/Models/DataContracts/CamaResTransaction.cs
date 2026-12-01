using System;
using System.Xml.Linq;
using OPAOWebService.Models.Entities;
using OPAOWebService.Models.Entities.Interfaces;

namespace OPAOWebService.Models.DataContracts
{
    /// <summary>
    /// Base class for XML transaction structures containing shared PRC header details.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 1-DEC-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> Transaction.cs</para>
    /// </remarks>
    public class CamaResTransaction : Transaction
    {
        public Appraisal Appraisal { get; set; }
        public Assessment Assessment { get; set; }
        public Note Note { get; set; }
        public Owner Owner { get; set; }

        protected override string TransName => "CAMA_RES";

        public CamaResTransaction(
            string parcelId,
            int taxYear,
            Appraisal appraisal,
            Assessment assessment,
            Note note,
            Owner owner) : base(parcelId, taxYear)
        {
            Appraisal = appraisal;
            Assessment = assessment;
            Note = note;
            Owner = owner;
        }

        protected override XElement BuildPropertyElement()
        {
            return new XElement("PROPERTY",
                Appraisal?.ToXElement(),
                Assessment?.ToXElement(),
                Note?.ToXElement(),
                string.IsNullOrEmpty(Owner?.EmailAddress?.Trim()) ? null : Owner.ToXElement()
            );
        }
    }

}
