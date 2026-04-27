using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace CalculatingSalary
{
    public interface INewEmployeeCommand : ICommand
    {
        event EventHandler<NewEmployeeEventArgs> NewEmployee;
        event EventHandler<EventArgs> NewRunning;
    }
}
