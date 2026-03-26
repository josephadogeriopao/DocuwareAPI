using OPAOWebService.Models.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace OPAOWebService.Models.Entities
{
    /// <summary>
    /// Represents the Appraisal data entity.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 20-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> Aprval.cs</para>
    /// </remarks>
    public class Aprval : IXElement
    {
 
        /// <summary> Gets or sets the Parcel Identification Number. </summary>
        public string Parid { get; set; }
        /// <summary> Gets or sets the Reason Code for the appraisal change. </summary>
        public string ReasCD { get; set; }
        /// <summary> Gets or sets the Revision Reason description. </summary>
        public string RevReas { get; set; }
        /// <summary> Gets or sets the Revised Land value. </summary>
        public int RevLand { get; set; }
        /// <summary> Gets or sets the Revised Building value. </summary>
        public int RevBldg { get; set; }
        /// <summary> Gets or sets the Revised Total value. </summary>
        public int RevTot { get; set; }
        /// <summary> Gets or sets the target Tax Year. </summary>
        public int TaxYear { get; set; }
        /// <summary> Gets or sets the internal iasWorld unique identifier. </summary>
        public string IASW_ID { get; set; }

        /// <summary>
        /// Default constructor for the <see cref="Aprval"/> class.
        /// </summary>
        public Aprval() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Aprval"/> class with assessment details.
        /// </summary>
        /// <param name="parid">The Parcel Identification Number.</param>
        /// <param name="reasCD">Reason Code for the appraisal change.</param>
        /// <param name="revReas">Revision Reason text.</param>
        /// <param name="revLand">Revised Land value.</param>
        /// <param name="revBldg">Revised Building value.</param>
        /// <param name="revTot">Revised Total value.</param>
        /// <param name="taxYear">The target Tax Year.</param>
        /// <param name="iasw_id">The internal iasWorld identifier.</param>
        public Aprval(string parid, string reasCD, string revReas, int revLand, int revBldg, int revTot, int taxYear, string iasw_id)
        {
            Parid = parid;
            ReasCD = reasCD;
            RevReas = revReas;
            RevLand = revLand;
            RevBldg = revBldg;
            RevTot = revTot;
            TaxYear = taxYear;
            IASW_ID = iasw_id;

        }

        /// <summary>
        /// Maps the object properties to the specific XML structure required for iasWorld transactions.
        /// </summary>
        /// <inheritdoc />
        public XElement ToXElement()
        {
            XElement aprvalXElement = new XElement("APRVALS",
                        new XElement("APRVAL",
                        new XAttribute("id", 1),
                        new XElement("JUR", 9),
                        new XElement("IASW_ID", this.IASW_ID),
                        new XElement("PARID", this.Parid),
                        new XElement("CUR", "Y"),
                        new XElement("REVBLDG", this.RevBldg),
                        new XElement("REVCODE", 3),
                        new XElement("REVDT", DateTime.Now.ToString("dd-MMM-yyyy").ToString().ToUpper()),
                        new XElement("REVLAND", this.RevLand),
                        new XElement("REVREAS", this.RevReas),
                        new XElement("REVTOT", this.RevTot),
                        new XElement("REASCD", this.ReasCD),
                        new XElement("TAXYR", this.TaxYear)
                        ));
            return aprvalXElement;
        }
    }
}


 