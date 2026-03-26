using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace OPAOWebService.Utils
{
    /// <summary>
    /// Utility class providing helper methods for processing iasWorld comment XML data.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 23-MAR-2026</para>
    /// </remarks>
    public static class CommentUtil
    {
        /// <summary>
        /// Extracts all "COMNTNO" sequence numbers from a collection of XML comment elements.
        /// </summary>
        /// <param name="comntList">An enumerable collection of <see cref="XElement"/> representing comments.</param>
        /// <returns>A list of integers representing the comment sequence numbers found.</returns>
        /// <exception cref="FormatException">Thrown if a COMNTNO value is not a valid integer.</exception>
        /// <exception cref="NullReferenceException">Thrown if the COMNTNO element or its value is missing.</exception>
        public static List<int> GetComntNumbers(IEnumerable<XElement> comntList)
        {
            List<int> list = new List<int>();
            foreach (var comntElement in comntList)
            {
                if (comntElement.Name == "COMNT")
                {
                    // Extracts the text value of the COMNTNO child element and parses it to an int
                    string value = comntElement.Element("COMNTNO")?.Value;
                    if (!string.IsNullOrEmpty(value))
                    {
                        list.Add(int.Parse(value));
                    }
                }
            }

            return list;

        }

    }

}