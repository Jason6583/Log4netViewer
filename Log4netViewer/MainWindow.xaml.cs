using System.Windows;
using Log4netViewer.ViewModels;

namespace Log4netViewer
{
    public partial class MainWindow : Window
    {
        private MainViewModel mainViewModel;
        public MainWindow()
        {
            InitializeComponent();
            this.mainViewModel = new MainViewModel();
            this.DataContext = mainViewModel;
        }
    }
}