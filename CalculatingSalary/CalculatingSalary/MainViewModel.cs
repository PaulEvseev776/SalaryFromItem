using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace CalculatingSalary
{
    public class MainViewModel
    {
        public MainViewModel(ICommand command)
        {
            RunCommand = command;
        }

        public ICommand RunCommand { get; private set; }
    }
}
