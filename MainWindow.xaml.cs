using System.Windows;
using TaskManager_WPF.ViewModels;

namespace TaskManager_WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}