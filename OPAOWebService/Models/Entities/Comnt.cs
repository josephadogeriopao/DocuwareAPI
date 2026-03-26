using OPAOWebService.Models.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;


namespace OPAOWebService.Models.Entities    
{
    /// <summary>
    /// Represents a property comment entity. 
    /// Handles the logic for splitting long text into 80-character chunks required by iasWorld.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 20-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> Comnt.cs</para>
    /// </remarks>
    public class Comnt : IXElement
    {
        /// <summary> Gets or sets the Parcel Identification Number. </summary>
        public string Parid { get; set; }

        /// <summary> Gets or sets the raw comment text. </summary>
        public string Comment { get; set; }

        /// <summary> Gets or sets the starting sequence number for the comment entries. </summary>
        public string ComntNo { get; set; }

        /// <summary> Gets or sets the internal iasWorld unique identifier. </summary>
        public string IASW_id { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Comnt"/> class with default values.
        /// </summary>
        public Comnt() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Comnt"/> class with specific data.
        /// Forces Uppercase on Parid and Comment for database consistency.
        /// </summary>
        /// <param name="parid">The Parcel ID.</param>
        /// <param name="comment">The text to be stored as a comment.</param>
        /// <param name="comntNo">The initial sequence number.</param>
        /// <param name="iasw_id">The iasWorld reference ID.</param>
        public Comnt(string parid, string comment, string comntNo, string iasw_id)
        {
            Parid = parid.ToUpper();
            Comment = comment.ToUpper();
            ComntNo = comntNo;
            IASW_id = iasw_id;
        }

        /// <summary>
        /// Logic to divide the main comment into multiple 'COMNT' nodes based on an 80-character limit.
        /// </summary>
        /// <inheritdoc />
        public XElement ToXElement()
        {

            DateTime currentDateTime = DateTime.Now;
            string formattedDateTime = currentDateTime.ToString("dd-MMM-yyyy HH:mm:ss");
            int CommentNoCounter = Int32.Parse(this.ComntNo);
            int chunkSize = 80;

            XElement comntList = new XElement("COMNTS");

            // Loop through the string, chunking by the specified size
            for (int i = 0; i < this.Comment.Length; i += chunkSize)
            {
                // Calculate the length of the current chunk
                int chunkLength = Math.Min(chunkSize, this.Comment.Length - i);

                // Extract the chunk using Substring
                string chunk = this.Comment.Substring(i, chunkLength);

                // Do something with the chunk (e.g., print it)
                Console.WriteLine(chunk);
                //CommentList = CommentList + chunk;
                CommentNoCounter++;

                comntList.Add(new XElement("COMNT",
                             new XAttribute("MODE", "I"),
                             new XElement("CODE", "DW"),
                             new XElement("COMNT", chunk),
                             new XElement("COMNTNO", CommentNoCounter),
                             new XElement("IASW_ID", this.IASW_id),
                             new XElement("JUR", 9),
                             new XElement("PARID", this.Parid),
                             new XElement("WEN", formattedDateTime.ToString()),
                             new XElement("WHO", "DOCUWARE")
                             )

                 );

            }
            return comntList;
        }

    }
}

