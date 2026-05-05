using CalculatingSalary.Statics;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml;

namespace CalculatingSalary.Commands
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

            string inFileName = FilesSettings.InFileName;
            XmlDocument xmlDoc = new();
            xmlDoc.Load(inFileName);
            XmlElement? pay = xmlDoc.DocumentElement;
            XmlElement itemElement = xmlDoc.CreateElement("item");

            foreach(var key in parameters.Keys)
            {
                Helper.AddAttribute(xmlDoc,key,parameters[key],itemElement);
            }

            pay?.AppendChild(itemElement);
            xmlDoc.Save(inFileName);
        }
    }
}
