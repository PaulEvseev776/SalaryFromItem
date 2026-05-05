using CalculatingSalary.Statics;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatingSalary.Models
{
    public class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        
        public decimal Total 
        { 
            get 
            { 
                return Helper.Sum(Salaries.Select(x => x.Amount)); 
            } 
        }

        public IList<Salary> Salaries { get; set; }
    }
}
