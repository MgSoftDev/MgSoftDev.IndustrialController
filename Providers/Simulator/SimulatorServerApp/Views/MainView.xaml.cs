using System.Windows;
using SimulatorServerApp.ViewModels;

namespace MgSoftDev.IndustrialController.SimulatorServerApp.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainView : Window
    {
        public MainView(MainViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }
    }
}
