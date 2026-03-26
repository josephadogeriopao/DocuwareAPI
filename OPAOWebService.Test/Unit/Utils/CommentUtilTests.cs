using NUnit.Framework;
using OPAOWebService.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace OPAOWebService.Test.Unit.Utils
{
    [TestFixture]
    public class CommentUtilTests
    {
        #region Happy Paths 
        [Test]
        [Category("HappyPath")]
        public void GetComntNumbers_SingleValidElement_ReturnsCorrectId()
        {
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "101")) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result, Is.EqualTo(new List<int> { 101 }));
        }

        [Test]
        [Category("HappyPath")]
        public void GetComntNumbers_MultipleValidElements_ReturnsAllIds()
        {
            var elements = new List<XElement>
            {
                new XElement("COMNT", new XElement("COMNTNO", "1")),
                new XElement("COMNT", new XElement("COMNTNO", "2"))
            };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result, Is.EqualTo(new List<int> { 1, 2 }));
        }

        [Test]
        [Category("HappyPath")]
        public void GetComntNumbers_ZeroValue_ReturnsZero()
        {
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "0")) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result, Contains.Item(0));
        }

        [Test]
        [Category("HappyPath")]
        public void GetComntNumbers_NegativeValue_ReturnsNegativeInt()
        {
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "-50")) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result, Is.EqualTo(new List<int> { -50 }));
        }

        #endregion

        #region Edge Cases 

        [Test]
        [Category("EdgeCase")]
        public void GetComntNumbers_EmptyList_ReturnsEmptyList()
        {
            var result = CommentUtil.GetComntNumbers(Enumerable.Empty<XElement>());
            Assert.That(result, Is.Empty);
        }

        [Test]
        [Category("EdgeCase")]
        public void GetComntNumbers_DifferentElementName_IsIgnored()
        {
            var elements = new List<XElement> { new XElement("NOT_A_COMNT", new XElement("COMNTNO", "99")) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result, Is.Empty);
        }

        [Test]
        [Category("EdgeCase")]
        public void GetComntNumbers_MixedElementNames_OnlyReturnsComntIds()
        {
            var elements = new List<XElement>
            {
                new XElement("COMNT", new XElement("COMNTNO", "5")),
                new XElement("OTHER", new XElement("COMNTNO", "10"))
            };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0], Is.EqualTo(5));
        }

        [Test]
        [Category("EdgeCase")]
        public void GetComntNumbers_MaxInt_ReturnsMaxValue()
        {
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", int.MaxValue.ToString())) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result[0], Is.EqualTo(int.MaxValue));
        }

        [Test]
        [Category("EdgeCase")]
        public void GetComntNumbers_WhitespaceInNumber_ParsesCorrectly()
        {
            // int.Parse handles leading/trailing whitespace by default
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "  42  ")) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result[0], Is.EqualTo(42));
        }

        #endregion

        #region Exception Cases 

        [Test]
        [Category("ExceptionCase")]
        public void GetComntNumbers_MissingComntNoElement_ReturnsEmptyList()
        {
            // Element("COMNTNO") will be null, so value will be null, and it will be skipped
            var elements = new List<XElement> { new XElement("COMNT", new XElement("OTHER", "123")) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.IsEmpty(result);
        }

        [Test]
        [Category("ExceptionCase")]
        public void GetComntNumbers_EmptyComntValue_ReturnsEmptyList()
        {
            // Since your code has 'if (!string.IsNullOrEmpty(value))', 
            // it skips empty strings rather than throwing.
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "")) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.IsEmpty(result);
        }

        [Test]
        [Category("ExceptionCase")]
        public void GetComntNumbers_NonNumericValue_ThrowsFormatException()
        {
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "ABC")) };
            Assert.Throws<FormatException>(() => CommentUtil.GetComntNumbers(elements));
        }

        [Test]
        [Category("ExceptionCase")]
        public void GetComntNumbers_DecimalValue_ThrowsFormatException()
        {
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "12.5")) };
            Assert.Throws<FormatException>(() => CommentUtil.GetComntNumbers(elements));
        }

        [Test]
        [Category("ExceptionCase")]
        public void GetComntNumbers_OverflowValue_ThrowsOverflowException()
        {
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "99999999999999")) };
            Assert.Throws<OverflowException>(() => CommentUtil.GetComntNumbers(elements));
        }
        #endregion

    }
}
