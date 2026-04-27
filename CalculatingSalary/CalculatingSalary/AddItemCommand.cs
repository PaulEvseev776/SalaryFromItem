using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml;

namespace CalculatingSalary
{
    public class AddItemCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            Dictionary<string,string> parameters = (Dictionary<string, string>)parameter;

            if (string.IsNullOrEmpty(parameters["name"]))
            {
                MessageBox.Show("Имя не задано!");
                throw new Exception("Имя не задано!");
            }

            if (string.IsNullOrEmpty(parameters["surname"]))
            {
                MessageBox.Show("Фамилия не задана!");
                throw new Exception("Фамилия не задана!");
            }

            if (string.IsNullOrEmpty(parameters["mount"]))
            {
                MessageBox.Show("Месяц не выбран!");
                throw new Exception("Месяц не выбран!");
            }

            XmlDocument xmlDoc = new();
            xmlDoc.Load("Data1.xml");
            XmlElement? pay = xmlDoc.DocumentElement;
            XmlElement itemElement = xmlDoc.CreateElement("item");

            foreach(var key in parameters.Keys)
            {
                XmlAttribute attr = xmlDoc.CreateAttribute(key);
                XmlText value = xmlDoc.CreateTextNode(parameters[key]);
                attr.AppendChild(value);
                itemElement.Attributes.Append(attr);
            }

            pay?.AppendChild(itemElement);
            xmlDoc.Save("Data1.xml");
        }
    }
}
