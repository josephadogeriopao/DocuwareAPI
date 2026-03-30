using OPAOWebService.Models.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace OPAOWebService.Models.Entities
{
    /// <summary>
    /// Represents the Assessment (ASMT) entity used to update status flags and date stamps.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 20-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> Asssessment.cs</para>
    /// </remarks>
    public class Asmt : IXElement
    {

        /// <summary> Gets or sets the custom flag 3 status (e.g., Appraisal status). </summary>
        public string Flag3 { get; set; }

        /// <summary> Gets or sets the internal iasWorld unique identifier for the assessment. </summary>
        public string IASW_ID { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Asmt"/> class with default values.
        /// </summary>
        public Asmt() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Asmt"/> class with a specific flag and ID.
        /// </summary>
        /// <param name="flag3">The status flag value.</param>
        /// <param name="iasw_id">The unique system identifier.</param>
        public Asmt(string flag3, string iasw_id)
        {
            Flag3 = flag3;
            IASW_ID = iasw_id;
        }

        /// <inheritdoc />
        public XElement ToXElement()
        {
            DateTime currentDateTime = DateTime.Now;
            string formattedDate = currentDateTime.ToString("dd-MMM-yyyy");
            XElement asmtXElement = new XElement("ASMTS",
                        new XElement("ASMT",
                        new XElement("CUR", "Y"),
                        new XElement("FLAG3", this.Flag3),
                        new XElement("IASW_ID", this.IASW_ID),
                        new XElement("UDATE1", formattedDate)
                        ));
            return asmtXElement;
        }
    }

}