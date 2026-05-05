using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Navigation;
using System.Xml;

namespace CalculatingSalary.Statics
{
    public static class Helper
    {
        public static decimal Sum(IEnumerable<decimal> items)
        {
            return items.Aggregate((x, y) => { return (x + y); });
        }

        public static void AddAttribute(XmlDocument document, String attrName, String attrValue, XmlNode node)
        {
            XmlAttribute attr = document.CreateAttribute(attrName);
            XmlText text = document.CreateTextNode(attrValue);
            attr.AppendChild(text);
            node?.Attributes?.Append(attr);
        }
    }
}
