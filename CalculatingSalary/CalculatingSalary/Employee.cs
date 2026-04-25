using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatingSalary
{
    public class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public decimal Total { get; private set; } = 0.0m;

        public IList<Salary> Salaries { get; set; }

        public void SetTotal()
        {
            decimal total = 0;

            foreach (var salary in Salaries)
            {
                total += salary.Amount;
            }

            Total = total;
        }
    }
}
