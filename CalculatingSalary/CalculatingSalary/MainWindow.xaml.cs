using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CalculatingSalary
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel viewModel = new MainViewModel(new RunCommand());
        public MainWindow()
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            AddItemWindow addItemWindow = new AddItemWindow();
            if (addItemWindow.ShowDialog().Value)
            {
                viewModel.Employees.Clear();
                viewModel.RunCommand.Execute(null);
            }
        }
    }
}