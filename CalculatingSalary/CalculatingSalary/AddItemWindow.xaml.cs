using CalculatingSalary.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CalculatingSalary
{
    /// <summary>
    /// Логика взаимодействия для AddItemWindow.xaml
    /// </summary>
    public partial class AddItemWindow : Window
    {
        private AddItemViewModel viewModel = new AddItemViewModel(new AddItemCommand());
        public AddItemWindow()
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                viewModel.AddItemCommand.Execute(viewModel.Params);
            }
            catch 
            {
                return;
            }
            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
