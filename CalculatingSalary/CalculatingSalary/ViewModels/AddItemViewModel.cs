using CalculatingSalary.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Navigation;

namespace CalculatingSalary.ViewModels
{
    public class AddItemViewModel
    {
        private string name = "";
        private decimal amount = 0m;

        public AddItemViewModel(ICommand command)
        {
            AddItemCommand = command;
        }

        public ICommand AddItemCommand { get; private set; }

        public string Name { get; set; } = "";
        public string Surname { get; set; } = "";
        public Mounts? SelectedMount { get; set; }

        public string AmountString
        {
            get { return amount.ToString(); }
            set
            {
                if (!decimal.TryParse(value, out amount))
                {
                    MessageBox.Show("amount задан не корректно!");
                    value = "";
                    amount = 0m;
                }
            }
        }

        public Mounts[] Mounts => ((Mounts[])Enum.GetValues(typeof(Mounts))).ToArray();

        public IDictionary<string, string> Params
        {
            get
            {
                var result = new Dictionary<string, string>();
                result["name"] = Name;
                result["surname"] = Surname;
                result["amount"] = AmountString;
                result["mount"] = SelectedMount.ToString();
                return result;
            }
        }
    }
}
