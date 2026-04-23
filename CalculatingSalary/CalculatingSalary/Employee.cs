using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatingSalary
{
    public class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }

        public IList<Salary> Salaries { get; set; }
    }
}
