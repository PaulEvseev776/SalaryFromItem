using System;
using System.Collections.Generic;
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
            OnNewRunning();
            XslCompiledTransform xslt = new();
            try
            {
                xslt.Load("DataToEmployee.xslt");

                XmlDocument xmlInDoc = new();
                xmlInDoc.Load("Data1.xml");

                using (XmlWriter writer = XmlWriter.Create("Employees.xml"))
                {
                    xslt.Transform(xmlInDoc, writer);
                }

                XmlDocument xmlOutDoc = new();
                xmlOutDoc.Load("Employees.xml");
                XmlElement? root = xmlOutDoc.DocumentElement;

                Mounts[] mounts = (Mounts[])Enum.GetValues(typeof(Mounts));

                if (root != null)
                {
                    decimal totalSum = 0.0m;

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
                            string amountString = childNode.Attributes.GetNamedItem("amount").Value;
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

                        employee.SetTotal();
                        totalSum += employee.Total;

                        AddAttribute(xmlOutDoc, "total", employee.Total.ToString(), node);
                        OnNewEmployee(employee);
                    }

                    XmlElement pay = xmlInDoc.DocumentElement;
                    AddAttribute(xmlInDoc, "totalSum", totalSum.ToString(), pay);
                    xmlInDoc.Save("Data1.xml");
                    xmlOutDoc.Save("Employees.xml");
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

        private void AddAttribute(XmlDocument document, String attrName, String attrValue, XmlNode node)
        {
            XmlAttribute attr = document.CreateAttribute(attrName);
            XmlText text = document.CreateTextNode(attrValue);
            attr.AppendChild(text);
            node?.Attributes?.Append(attr);
        }
    }
}
