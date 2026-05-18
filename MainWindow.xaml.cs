using System.Windows;
using JobApplicationTracker.ViewModels;

namespace JobApplicationTracker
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