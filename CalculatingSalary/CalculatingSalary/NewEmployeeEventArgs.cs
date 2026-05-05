using CalculatingSalary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatingSalary
{
    public class NewEmployeeEventArgs : EventArgs
    {
        private readonly Employee employee;

        public NewEmployeeEventArgs(Employee employee)
        {
            this.employee = employee;
        }

        public Employee Employee { get { return employee; } }
    }
}
