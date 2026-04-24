using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace CalculatingSalary
{
    public class MainViewModel
    {
        public ObservableCollection<Employee> Employees { get; set; } = new ObservableCollection<Employee>();
        
        public MainViewModel(INewEmployeeCommand command)
        {
            RunCommand = command;
            RunCommand.NewEmployee += AddEmployee;
        }

        public INewEmployeeCommand RunCommand { get; private set; }

        private void AddEmployee(object Sender, NewEmployeeEventArgs e)
        {
            Employees.Add(e.Employee);
        }
    }
}
