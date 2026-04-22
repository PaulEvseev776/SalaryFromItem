using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Xml;
using System.Xml.Xsl;

namespace CalculatingSalary
{
    public class RunCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            XslCompiledTransform xslt = new();
            try
            {
                xslt.Load("DataToEmployee.xslt");
                MessageBox.Show("xslt Loaded");

                XmlDocument xmlDoc = new();
                xmlDoc.Load("Data1.xml");
                MessageBox.Show("xml Loaded");

                using(XmlWriter writer = XmlWriter.Create("Employees.xml"))
                {
                    xslt.Transform(xmlDoc,writer);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}
