using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace CalculatingSalary
{
    public class RunCommand : INewEmployeeCommand
    {
        public event EventHandler<NewEmployeeEventArgs> NewEmployee;
        public event EventHandler<EventArgs> NewRunning;
        
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; } 
            remove {  CommandManager.RequerySuggested -= value;}
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            try
            {

                OnNewRunning();

                string xsltFileName = "";
                string inFileName = "";
                string outFileName = "";

                MessageBox.Show("Задайте xslt-файл");
                OpenFileDialog openFileDialog = new();
                openFileDialog.Filter = "xslt-file (*.xslt)|*.xslt";

                if (openFileDialog.ShowDialog() == true)
                { 
                    xsltFileName = openFileDialog.FileName;
                }

                XslCompiledTransform xslt = new();
                xslt.Load(xsltFileName);

                MessageBox.Show("Задайте входной xml-файл");
                openFileDialog.Filter = "входной xml-file (*.xml)|*.xml";

                if (openFileDialog.ShowDialog() == true)
                {
                    inFileName = openFileDialog.FileName;
                }

                MessageBox.Show("Задайте выходной xml-файл");
                SaveFileDialog saveFileDialog = new();
                saveFileDialog.Filter = "выходной xml-file (*.xml)|*.xml";

                if (saveFileDialog.ShowDialog() == true)
                {
                    outFileName = saveFileDialog.FileName;
                }

                XmlDocument xmlInDoc = new();
                xmlInDoc.Load(inFileName);

                using (XmlWriter writer = XmlWriter.Create(outFileName))
                {
                    xslt.Transform(xmlInDoc, writer);
                }

                XmlDocument xmlOutDoc = new();
                xmlOutDoc.Load(outFileName);
                XmlElement? root = xmlOutDoc.DocumentElement;

                Mounts[] mounts = (Mounts[])Enum.GetValues(typeof(Mounts));

                if (root != null)
                {
                    var employees = new List<Employee>();

                    foreach (XmlNode? node in root.ChildNodes)
                    {
                        Employee employee = new()
                        {
                            Name = node.Attributes.GetNamedItem("name").Value,
                            Surname = node.Attributes.GetNamedItem("surname").Value,
                            Salaries = new List<Salary>()
                        };

                        foreach (XmlNode childNode in node.ChildNodes)
                        {
                            string amountString = childNode.Attributes.GetNamedItem("amount").Value.Replace('.', ','); ;
                            decimal amount = Decimal.Parse(amountString);

                            string mountString = childNode.Attributes.GetNamedItem("mount").Value;
                            Mounts mount = mounts.Where(x => x.ToString() == mountString).First();

                            Salary salary = new()
                            {
                                Amount = amount,
                                Mount = mount
                            };

                            employee.Salaries.Add(salary);
                        }

                        employees.Add(employee);
                        Helper.AddAttribute(xmlOutDoc, "total", employee.Total.ToString(), node);
                        OnNewEmployee(employee);
                    }

                    XmlElement pay = xmlInDoc.DocumentElement;
                    if (pay.ChildNodes[0].Name == "item")
                    {
                        Helper.AddAttribute(xmlInDoc, "totalSum", Helper.Sum(employees.Select(x => x.Total)).ToString(), pay);
                        xmlInDoc.Save(inFileName);
                    }
                    xmlOutDoc.Save(outFileName);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        protected void OnNewEmployee(Employee e)
        {
            NewEmployee?.Invoke(this, new NewEmployeeEventArgs(e));
        }

        protected void OnNewRunning()
        { 
            NewRunning?.Invoke(this, EventArgs.Empty);
        }
    }
}
