using NUnit.Framework;
using OPAOWebService.Models.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace OPAOWebService.Test.Unit.Models.DataContracts
{
    [TestFixture]
    internal class PropertyTests
    {
        // Helper to create the complex nested structure the constructor requires
        private XElement CreateValidPropertyXml(string luc = "100", string asmtId = "AS1", string aprvalId = "AP1", params string[] comntNos)
        {
            var comnts = new XElement("COMNTS");
            foreach (var no in comntNos)
            {
                comnts.Add(new XElement("COMNT",
                    new XElement("COMNTNO", no),
                    new XElement("IASW_ID", "ID_" + no)));
            }

            return new XElement("Property",
                new XElement("PARDATS", new XElement("PARDAT", new XElement("LUC", luc))),
                new XElement("ASMTS",
                    new XElement("ASMT",
                        new XElement("CUR", "Y"), // <--- Added this line
                        new XElement("IASW_ID", asmtId))),
                new XElement("APRVALS", new XElement("APRVAL", new XElement("IASW_ID", aprvalId))),
                comnts);
        }


        #region Happy Paths (8 Tests)

        [Test]
        [Category("HappyPath")]
        [TestCase("101", "AS_ID_1", "AP_ID_1")]
        [TestCase("202", "AS_ID_2", "AP_ID_2")]
        [TestCase("303", "AS_ID_3", "AP_ID_3")]
        public void Constructor_ValidXml_MapsCoreIDsCorrectly(string luc, string asmt, string aprval)
        {
            Console.WriteLine("luc: " +  luc + ", asmt: " + asmt + ", aprval: " + aprval);
            var xml = CreateValidPropertyXml(luc, asmt, aprval, "1");
            var prop = new Property(xml);

            Console.WriteLine("luc: " + prop.GetLUC() + ", asmt: " + prop.GetAsmtID() + ", aprval: " + prop.GetAprvalID());

            Assert.Multiple(() => {
                Assert.That(prop.GetLUC(), Is.EqualTo(luc));
                Assert.That(prop.GetAsmtID(), Is.EqualTo(asmt));
                Assert.That(prop.GetAprvalID(), Is.EqualTo(aprval));
            });
        }

        [Test]
        [Category("HappyPath")]
        [TestCase("1", "2", "3", ExpectedResult = 3)]
        [TestCase("10", "50", "25", ExpectedResult = 50)]
        [TestCase("100", "200", "300", ExpectedResult = 300)]
        public int MaxCommentNumber_MultipleComments_ReturnsHighest(params string[] nos)
        {
            var xml = CreateValidPropertyXml("1", "1", "1", nos);
            return new Property(xml).MaxCommentNumber();
        }

        [Test]
        [Category("HappyPath")]
        public void GetComntID_FindsIdAssociatedWithMaxComment()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "5", "12", "3");
            var prop = new Property(xml);
            Assert.That(prop.GetComntID(), Is.EqualTo("ID_12"));
        }

        [Test]
        [Category("HappyPath")]
        public void SetComntID_OverridesCalculatedValue()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "1");
            var prop = new Property(xml);
            prop.SetComntID("MANUAL_OVERRIDE");
            Assert.That(prop.GetComntID(), Is.EqualTo("MANUAL_OVERRIDE"));
        }

        [Test]
        [Category("HappyPath")]
        public void GetComntNo_ReturnsMaxAs_String()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "99");
            var prop = new Property(xml);
            Assert.That(prop.GetComntNo(), Is.EqualTo("99"));
        }

        [Test]
        [Category("HappyPath")]
        public void Constructor_IgnoresNonCommentTagsInComntList()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "1");
            xml.Element("COMNTS").Add(new XElement("OTHER_TAG", "Value"));
            var prop = new Property(xml);
            Assert.DoesNotThrow(() => prop.MaxCommentNumber());
        }

        [Test]
        [Category("HappyPath")]
        public void GetComntID_CalledTwice_UsesCachedValue()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "1");
            var prop = new Property(xml);
            var first = prop.GetComntID();
            var second = prop.GetComntID();
            Assert.That(first, Is.SameAs(second));
        }

        [Test]
        [Category("HappyPath")]
        public void Constructor_HandlesDeepNestingCorrectly()
        {
            var xml = CreateValidPropertyXml();
            Assert.DoesNotThrow(() => new Property(xml));
        }

        #endregion

        #region Edge Cases (8 Tests)

        [Test]
        [Category("EdgeCase")]
        public void MaxCommentNumber_OnlyOneComment_ReturnsThatNumber()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "42");
            var prop = new Property(xml);
            Assert.That(prop.MaxCommentNumber(), Is.EqualTo(42));
        }

        [Test]
        [Category("EdgeCase")]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("Special!@#")]
        public void LUC_WithEmptyOrSpecialStrings_PreservesValue(string value)
        {
            var xml = CreateValidPropertyXml(luc: value);
            var prop = new Property(xml);
            Assert.That(prop.GetLUC(), Is.EqualTo(value));
        }

        [Test]
        [Category("EdgeCase")]
        public void GetComntID_WhenComntIDIsManuallySetToEmpty_Recalculates()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "10");
            var prop = new Property(xml);
            prop.SetComntID(null);
            Assert.That(prop.GetComntID(), Is.EqualTo("ID_10"));
        }

        [Test]
        [Category("EdgeCase")]
        public void ComntList_WithDuplicateMaxNumbers_ReturnsFirstMatch()
        {
            var xml = CreateValidPropertyXml("1", "1", "1");
            xml.Element("COMNTS").Add(new XElement("COMNT", new XElement("COMNTNO", "10"), new XElement("IASW_ID", "FIRST")));
            xml.Element("COMNTS").Add(new XElement("COMNT", new XElement("COMNTNO", "10"), new XElement("IASW_ID", "SECOND")));
            var prop = new Property(xml);
            Assert.That(prop.GetComntID(), Is.EqualTo("FIRST"));
        }

        [Test]
        [Category("EdgeCase")]
        public void ComntList_EmptyElements_DoesNotCrash()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "1");
            xml.Element("COMNTS").Add(new XElement("COMNT")); // Empty comment
            var prop = new Property(xml);
            Assert.That(prop.GetLUC(), Is.EqualTo("1"));
        }

        [Test]
        [Category("EdgeCase")]
        public void LargeCommentNumbers_HandlesIntMax()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", int.MaxValue.ToString());
            var prop = new Property(xml);
            Assert.That(prop.MaxCommentNumber(), Is.EqualTo(int.MaxValue));
        }

        [Test]
        [Category("EdgeCase")]
        public void XML_WithAttributes_IgnoresAttributesMapsValues()
        {
            var xml = CreateValidPropertyXml();
            xml.Element("PARDATS").Element("PARDAT").Element("LUC").Add(new XAttribute("id", "test"));
            var prop = new Property(xml);
            Assert.That(prop.GetLUC(), Is.EqualTo("100"));
        }

        [Test]
        [Category("EdgeCase")]
        public void Property_WithNegativeCommentNumbers_StillFindsMax()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "-5", "-1", "-10");
            var prop = new Property(xml);
            Assert.That(prop.MaxCommentNumber(), Is.EqualTo(-1));
        }

        #endregion

        #region Exception Cases (8 Tests)

        [Test]
        [Category("ExceptionCase")]
        public void Constructor_MissingLUC_ThrowsNullReferenceException()
        {
            var xml = CreateValidPropertyXml();
            xml.Element("PARDATS").Element("PARDAT").Element("LUC").Remove();
            Assert.Throws<NullReferenceException>(() => new Property(xml));
        }

        [Test]
        [Category("ExceptionCase")]
        public void Constructor_MissingAsmtStructure_ThrowsNullReferenceException()
        {
            var xml = CreateValidPropertyXml();
            xml.Element("ASMTS").Remove();
            Assert.Throws<NullReferenceException>(() => new Property(xml));
        }

        [Test]
        [Category("ExceptionCase")]
        public void Constructor_NullInput_ThrowsNullReferenceException()
        {
            Assert.Throws<NullReferenceException>(() => new Property(null));
        }

        [Test]
        [Category("ExceptionCase")]
        public void MaxCommentNumber_NonNumericCommentNo_ThrowsFormatException()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "NotANumber");
            var prop = new Property(xml);
            // Assuming CommentUtil or int.Parse fails on non-numeric
            Assert.Throws<FormatException>(() => prop.MaxCommentNumber());
        }

   

        [Test]
        [Category("ExceptionCase")]
        public void Constructor_WrongCasing_ThrowsNullReferenceException()
        {
            var xml = new XElement("Property", new XElement("pardats", "lowercase"));
            Assert.Throws<NullReferenceException>(() => new Property(xml));
        }

        [Test]
        [Category("ExceptionCase")]
        public void GetComntID_MissingIASWIDInMaxComment_ThrowsNullReferenceException()
        {
            var xml = CreateValidPropertyXml("1", "1", "1", "10");
            xml.Element("COMNTS").Element("COMNT").Element("IASW_ID").Remove();
            var prop = new Property(xml);
            Assert.Throws<NullReferenceException>(() => prop.GetComntID());
        }

        [Test]
        [Category("ExceptionCase")]
        public void Constructor_MalFormedXmlMissingChildLevel_ThrowsNullReferenceException()
        {
            var xml = new XElement("Property", new XElement("PARDATS", "MissingPARDATTag"));
            Assert.Throws<NullReferenceException>(() => new Property(xml));
        }

        #endregion
    }
}
