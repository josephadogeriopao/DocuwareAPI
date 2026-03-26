using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using OPAOWebService.Models.Entities;

namespace OPAOWebService.Models.DataContracts
{
    /// <summary>
    /// Handles the formatting and generation of XML transaction structures for property data.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 20-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0</para>
    /// <para><strong>File:</strong> TransactionFormat.cs</para>
    /// </remarks>
    public class TransactionFormat
    {
        /// <summary>Gets or sets the Parcel ID for the transaction.</summary>
        public string Parid { get; set; }

        /// <summary>Gets or sets the Tax Year for the transaction.</summary>
        public int TaxYear { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionFormat"/> class.
        /// </summary>
        /// <param name="parid">The target Parcel ID.</param>
        /// <param name="taxYear">The applicable tax year.</param>
        public TransactionFormat(string parid, int taxYear)
        {
            Parid = parid;
            TaxYear = taxYear;
        }

        /// <summary>
        /// Converts the transaction data into a formatted XML string.
        /// </summary>
        /// <param name="aprval">The approval entity data.</param>
        /// <param name="asmt">The assessment entity data.</param>
        /// <param name="comnt">The comment entity data.</param>
        /// <returns>A string representation of the XML transaction.</returns>
        public string ToXmlString(Aprval aprval, Asmt asmt, Comnt comnt)
        {
            return ToXElement(aprval, asmt, comnt).ToString();
        }

        /// <summary>
        /// Generates an <see cref="XElement"/> containing the full PRC transaction structure.
        /// </summary>
        /// <param name="aprval">The approval node data.</param>
        /// <param name="asmt">The assessment node data.</param>
        /// <param name="comnt">The comment node data.</param>
        /// <returns>An XElement representing the "PRC" root node and its children.</returns>
        public XElement ToXElement(Aprval aprval, Asmt asmt, Comnt comnt)
        {
            return
            new XElement("PRC",
                new XAttribute("version", 1.2),
                // INFO NODE SECTION
                new XElement("INFO",
                    new XElement("TRANS_ID", 0),
                    new XElement("TRANS_NAME", "CAMA_RES"),
                    new XElement("PARAMETERS",
                        new XElement("PARID", Parid),
                        new XElement("JUR", 9),
                        new XElement("TAXYR", TaxYear)
                    )
                ),

                // PROPERTY NODE SECTION
                new XElement("PROPERTY",
                    aprval.ToXElement(),
                    asmt.ToXElement(),
                    comnt.ToXElement()
                )
            );
        }
    }
}
