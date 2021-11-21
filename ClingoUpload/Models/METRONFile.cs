using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace ClingoUpload.Models
{
    public class MTRFile
    {
        [XmlRoot("METRONFile")]
        public class METRONFile
        {
            [XmlAttribute("Type")]
            public string Type { get; set; }

            [XmlAttribute("Version")]
            public string Version { get; set; }

            [XmlElement("Application")]
            public Applications Application { get; set; }

            [XmlElement("Setup")]
            public Setup setup { get; set; }

            [XmlElement("Template")]
            public Template Template { get; set; }

            [XmlElement("Record")]
            public Record Record { get; set; }

        }

        public class Applications
        {
            [XmlAttribute("Name")]
            public string Name { get; set; }

            [XmlAttribute("Version")]
            public string Version { get; set; }

            [XmlElement("Kernel")]
            public Kernel kernel { get; set; }

            [XmlElement("Interface")]
            public Interfac interfac { get; set; }

            [XmlElement("PlugIn")]
            public List<PlugIn> PlugIn { get; set; }

            public static string StringIfIsNull(object o)
            {
                return o == null ? "{x:Null}" : o.ToString();
            }

            public override string ToString()
            {
                return String.Format("Application Name: {0}, Version: {1}",
                    Name,
                    Version);
            }
        }

        public class Kernel
        {
            [XmlAttribute("Name")]
            public string Name { get; set; }

            [XmlAttribute("Version")]
            public string Version { get; set; }

            public static string StringIfIsNull(object o)
            {
                return o == null ? "{x:Null}" : o.ToString();
            }

            public override string ToString()
            {
                return String.Format("Kernel Name: {0}, Version: {1}",
                    Name,
                    Version);
            }
        }

        public class Interfac
        {
            [XmlAttribute("Name")]
            public string Name { get; set; }

            [XmlAttribute("Version")]
            public string Version { get; set; }

            public static string StringIfIsNull(object o)
            {
                return o == null ? "{x:Null}" : o.ToString();
            }

            public override string ToString()
            {
                return String.Format("Interface Name: {0}, Version: {1}",
                    Name,
                    Version);
            }
        }

        public class PlugIn
        {
            [XmlAttribute("Name")]
            public string Name { get; set; }

            [XmlAttribute("Version")]
            public string Version { get; set; }

            public static string StringIfIsNull(object o)
            {
                return o == null ? "{x:Null}" : o.ToString();
            }

            public override string ToString()
            {
                return String.Format("PlugIn Name: {0}, Version: {1}",
                    Name,
                    Version);
            }
        }

        public class Setup
        {
            [XmlElement("DUT")]
            public DUT dut { get; set; }

            [XmlElement("TestInstruments")]
            public TestInstruments testinstruments { get; set; }

            public override string ToString()
            {
                return String.Format("Setup");
            }
        }

        public class DUT
        {
            [XmlElement("Item")]
            public List<Item> Item { get; set; }

            public DUT() { Item = new List<Item>(); }

            public override string ToString()
            {
                return String.Format("DUT");
            }
        }

        public class Item
        {
            [XmlAttribute("Name")]
            public string Name { get; set; }

            [XmlAttribute("Ord")]
            public string Ord { get; set; }

            [XmlText]
            public string Text { get; set; }

            public override string ToString()
            {
                return String.Format("Item Name: {0}, Ord: {1}, TEXT: {2}",
                    Name,
                    Ord,
                    Text);
            }
        }

        public class TestInstruments
        {
            [XmlElement("MTIData")]
            public MTIData mtidata { get; set; }

        }

        public class MTIData
        {
            [XmlAttribute("PlugIn")]
            public string PlugIn { get; set; }

            [XmlAttribute("ID")]
            public string ID { get; set; }

            [XmlElement("Type")]
            public string Type { get; set; }

            [XmlElement("SerialNumber")]
            public string SerialNumber { get; set; }

            [XmlElement("Version")]
            public string Version { get; set; }

            [XmlElement("CalibrationDate")]
            public string CalibrationDate { get; set; }
        }

        public class Template
        {
            [XmlAttribute("Name")]
            public string Name { get; set; }

            [XmlElement("TemplateData")]
            public TemplateData TemplateData { get; set; }

            public override string ToString()
            {
                return String.Format("Template Name: {0}", Name);
            }
        }

        public class TemplateData
        {
            [XmlElement("TestElement")]
            public List<TestElement_> TestElement { get; set; }

            //public TemplateData() { TestElement = new List<TestElement>(); }
        }

        public class TestElement_
        {
            [XmlAttribute("ID")]
            public int ID { get; set; }

            [XmlElement("PlugIn")]
            public PlugInTE PlugInTE { get; set; }

            [XmlElement("Info")]
            public Info Info { get; set; }

            [XmlElement("ExpectedResult")]
            public ExpectedResult ExpectedResult { get; set; }

            [XmlElement("TestElement")]
            public List<TestElement_> TestElement { get; set; }
        }

        public class PlugInTE
        {
            [XmlAttribute("Name")]
            public string Name { get; set; }

            [XmlAttribute("TestID")]
            public string TestID { get; set; }
        }

        public class Info
        {
            [XmlElement("Type")]
            public string Type { get; set; }

            [XmlElement("Name")]
            public string Name { get; set; }

            [XmlElement("Parameter")]
            public string Parameter { get; set; }
        }

        public class ExpectedResult
        {
            [XmlElement("Standard")]
            public Standard Standard { get; set; }
        }

        public class Standard
        {
            [XmlElement("Limit")]
            public List<Limit> Limit { get; set; }
        }

        public class Limit
        {
            [XmlAttribute("Key")]
            public string Key { get; set; }

            [XmlElement("Unit")]
            public string Unit { get; set; }

            [XmlElement("Value")]
            public List<Value> Value { get; set; }
        }

        public class Value
        {
            [XmlAttribute("Type")]
            public string Type { get; set; }

            [XmlText]
            public string Text { get; set; }
        }

        public class Record
        {
            [XmlElement("TestData")]
            public TestData TestData { get; set; }

            [XmlElement("ResultData")]
            public ResultData ResultData { get; set; }
        }

        public class TestData
        {
            [XmlElement("Status")]
            public string Status { get; set; }

            [XmlElement("Date")]
            public Date Date { get; set; }

            public static string StringIfIsNull(object o)
            {
                return o == null ? "{x:Null}" : o.ToString();
            }
        }

        public class Date
        {
            [XmlAttribute("Year")]
            public string Year { get; set; }

            [XmlAttribute("Month")]
            public string Month { get; set; }

            [XmlAttribute("Day")]
            public string Day { get; set; }

            [XmlAttribute("Hour")]
            public string Hour { get; set; }

            [XmlAttribute("Min")]
            public string Min { get; set; }

            [XmlAttribute("Sec")]
            public string Sec { get; set; }

            public override string ToString()
            {
                return String.Format("{0}/{1}/{2} {3}:{4}:{5}",
                    Day, Month, Year, Hour, Min, Sec);
            }
        }

        public class ResultData
        {
            [XmlElement("ResultItem")]
            public List<ResultItem_> ResultItem { get; set; }
        }

        public class ResultItem_
        {
            [XmlAttribute("ElementID")]
            public int ElementID { get; set; }

            [XmlElement("Status")]
            public string Status { get; set; }

            [XmlElement("Comment")]
            public string Comment { get; set; }

            [XmlElement("ResultItem")]
            public List<ResultItem_> ResultItem { get; set; }

            [XmlElement("Measurement")]
            public List<Measurement> Measurement { get; set; }
        }

        public class Measurement
        {
            [XmlAttribute("Key")]
            public string Key { get; set; }

            [XmlElement("Description")]
            public string Description { get; set; }

            [XmlElement("Value")]
            public string Value { get; set; }

            [XmlElement("Unit")]
            public string Unit { get; set; }

            [XmlElement("Status")]
            public string Status { get; set; }
        }
    }

    [XmlRoot("Errore")]
    public class Errore
    {
        [XmlElement("Item")]
        public string Item { get; set; }

    }

    public class MTRView
    {
        public class Information
        {
            public string Modello { get; set; }
            public string SerialNumber { get; set; }
            public string Firmware { get; set; }
            public string Calibrazione { get; set; }
            public string Localizzazione { get; set; }
            public string Template { get; set; }
            public string Inventario { get; set; }
            public string Data { get; set; }
            public string Ora { get; set; }
            public int User { get; set; }
            public List<RowObject> Misura { get; set; }
        }

        public class RowObject
        {
            public string Level { get; set; }
            public string ResultID { get; set; }
            public string PlugIn { get; set; }
            public string InfoType { get; set; }
            public string InfoName { get; set; }
            public string InfoParameter { get; set; }
            public string Description { get; set; }
            public string Value { get; set; }
            public string Unit { get; set; }
            public string Min { get; set; }
            public string Max { get; set; }
            public string Passed { get; set; }

        }
    }
}

