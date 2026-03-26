using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace OPAOWebService.Models.DataContracts
{
    /// <summary>
    /// Represents transaction and ownership information for a specific parcel.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 20-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> Info.cs</para>
    /// </remarks>
    public class Info
    {
        /// <summary>Gets or sets the Parcel ID.</summary>
        public string Parid { get; set; }

        /// <summary>Gets or sets the date of the transaction or record.</summary>
        public string Date { get; set; }

        /// <summary>Gets or sets the Transaction ID. A value of "0" typically indicates an unlocked record.</summary>
        public string TransID { get; set; }

        /// <summary>Gets or sets the name of the property owner.</summary>
        public string Owner { get; set; }

        /// <summary>Gets or sets the status or informational message.</summary>
        public string Msg { get; set; }

        /// <summary>Gets or sets the tax year associated with the record.</summary>
        public string Taxyr { get; set; }

        /// <summary>
        /// Initializes a new empty instance of the <see cref="Info"/> class.
        /// </summary>
        public Info() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Info"/> class with specific property values.
        /// Maps parcel, transaction, and ownership data to the object instance.
        /// </summary>
        /// <param name="parid">The Parcel Identification Number.</param>
        /// <param name="date">The timestamp or processing date of the record.</param>
        /// <param name="transID">The unique iasWorld Transaction ID.</param>
        /// <param name="owner">The name of the property owner or the user responsible for the transaction.</param>
        /// <param name="msg">A status message or description related to the record.</param>
        /// <param name="taxyr">The specific tax year associated with the assessment data.</param>
        /// <remarks>
        /// <para><strong>Author:</strong> Joseph Adogeri</para>
        /// <para><strong>Since:</strong> 23-MAR-2026</para>
        /// <para><strong>Version:</strong> 1.0.0</para>
        /// </remarks>
        public Info(string parid, string date, string transID, string owner, string msg, string taxyr)
        {
            Parid = parid;
            Date = date;
            TransID = transID;
            Owner = owner;
            Msg = msg;
            Taxyr = taxyr;
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="Info"/> class by parsing an XML node.
        /// </summary>
        /// <param name="ChildNode">The XElement containing parcel information.</param>
        public Info(XElement ChildNode)
        {
            if (ChildNode == null) throw new ArgumentNullException(nameof(ChildNode), "The child node does not exist in the Info XML structure.");
            this.Parid = ChildNode.Element("PARID")?.Value;
            this.Date = ChildNode.Element("DATE")?.Value;
            this.TransID = ChildNode.Element("TRANS_ID")?.Value;
            this.Owner = ChildNode.Element("OWNER")?.Value;
            this.Msg = ChildNode.Element("MSG")?.Value;
            this.Taxyr = ChildNode.Element("TAXYR")?.Value;
        }

        /// <summary>
        /// Determines if the record is currently locked based on the Transaction ID.
        /// </summary>
        /// <returns>True if the <see cref="TransID"/> is not "0"; otherwise, false.</returns>
        public bool IsLocked()
        {
            return TransID != "0";
        }
    }
}
