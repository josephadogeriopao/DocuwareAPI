using OPAOWebService.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace OPAOWebService.Models.DataContracts
{
    /// <summary>
    /// Represents a property record parsed from an XML data source.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 20-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> Property.cs</para>
    /// </remarks>
    public class Property
    {
        /// <summary>Gets or sets the Land Use Code (LUC).</summary>
        public string LUC { get; set; }
        /// <summary>Gets or sets the Assessment IASW ID.</summary>
        public string AsmtID { get; set; }
        /// <summary>Gets or sets the Approval IASW ID.</summary>
        public string AprvalID { get; set; }
        /// <summary>Gets or sets the Comment IASW ID.</summary>
        public string ComntID { get; set; }
        /// <summary>Internal list of comment XML elements for processing.</summary>
        IEnumerable<XElement> ComntList { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Property"/> class by parsing an XML node.
        /// </summary>
        /// <param name="ChildNode">The XElement containing property and comment data.</param>
        public Property(XElement ChildNode)
        {
            // retrieve luc value 
            this.LUC = ChildNode.Element("PARDATS").Element("PARDAT").Element("LUC").Value;
            // retrieve asmt iasw id
            this.AsmtID = ChildNode.Element("ASMTS")
                                    .Elements("ASMT")
                                    .FirstOrDefault(x => (string)x.Element("CUR") == "Y")
                                    ?.Element("IASW_ID")?.Value;
            // retrieve aprval iasw id
            this.AprvalID = ChildNode.Element("APRVALS").Element("APRVAL").Element("IASW_ID").Value;
            // assign all comnt tags to a list
            this.ComntList = ChildNode.Element("COMNTS").Elements();
        }

        /// <summary>Returns the current Land Use Code.</summary>
        public string GetLUC() { return this.LUC; }
        /// <summary>Returns the current Assessment ID.</summary>
        public string GetAsmtID() { return this.AsmtID; }
        /// <summary>Returns the current Approval ID.</summary>
        public string GetAprvalID() { return this.AprvalID; }

        /// <summary>
        /// Retrieves the Comment ID based on the highest comment number in the XML list.
        /// </summary>
        /// <returns>The IASW ID of the most recent comment.</returns>
        public string GetComntID()
        {
            // Fix: Only calculate from XML if ComntID is currently null or empty
            if (string.IsNullOrEmpty(this.ComntID))
            {
                foreach (var ComntElement in ComntList)
                {
                    if (ComntElement.Name == "COMNT")
                    {
                        if (int.Parse(ComntElement.Element("COMNTNO").Value) == MaxCommentNumber())
                        {
                            this.ComntID = ComntElement.Element("IASW_ID").Value;
                            break;
                        }
                    }
                }
            }
            return this.ComntID;
        }

        /// <summary>Sets the Comment ID manually.</summary>
        /// <param name="ComntID">The ID of the comment to assign.</param>
        public void SetComntID(string ComntID)
        {
            this.ComntID = ComntID;
        }

        /// <summary>
        /// Calculates the highest comment number from the internal comment list.
        /// </summary>
        /// <returns>The maximum integer value found in the COMNTNO field.</returns>
        public int MaxCommentNumber()
        {
            List<int> commentNumbers = CommentUtil.GetComntNumbers(ComntList);
            return commentNumbers.Any() ? commentNumbers.Max() : 0;
        }

        /// <summary>Returns the highest comment number as a string.</summary>
        public string GetComntNo()
        {
            return Convert.ToString(MaxCommentNumber());
        }
    }
}